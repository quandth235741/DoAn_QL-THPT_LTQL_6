using ClosedXML.Excel; 
using QuanLyDiemTHPT.Data; 
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
namespace QuanLyDiemTHPT
{
    public partial class frmQuanLyGiaoVien : Form
    {
        // 1. KHAI BÁO BIẾN DÙNG CHUNG
        QLDiemContext db = new QLDiemContext();
        int idGiaoVienDangChon = 0; // ID thực tế trong Database
        bool isEditing = false;     // Trạng thái đang thêm/sửa hay đang xem

        public frmQuanLyGiaoVien()
        {
            InitializeComponent();
        }

        private void frmQuanLyGiaoVien_Load(object sender, EventArgs e)
        {
            // Cấu hình hiển thị DataGridView
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            LoadComboBox();         // Nạp danh sách Môn học, Lớp học vào các ComboBox
            LoadDuLieu();           // Tải danh sách giáo viên lên lưới
            SetControlState(false); // Mặc định: Khóa các ô, chỉ cho xem và chọn dòng
        }

        // --- 2. QUẢN LÝ TRẠNG THÁI GIAO DIỆN ---

        // Hàm này điều khiển việc cho phép người dùng nhập liệu hay không
        private void SetControlState(bool editing)
        {
            isEditing = editing;

            // Điều khiển các nút bấm
            btnLuu.Enabled = editing;
            btnHuy.Enabled = editing;
            btnThem.Enabled = !editing;
            btnSua.Enabled = !editing;
            btnXoa.Enabled = !editing;

            // Khóa/Mở các ô nhập liệu (Dùng ReadOnly cho TextBox, Enabled cho ComboBox)
            txtMAGV.ReadOnly = !editing;
            txtTenGV.ReadOnly = !editing;
            txtSDT.ReadOnly = !editing;
            cboMonHoc.Enabled = editing;
            cboLopCN.Enabled = editing;
            txtEmail.ReadOnly = !editing;

            // Đổi màu nền để người dùng dễ nhận biết (Xám: Khóa, Trắng: Mở)
            Color backColor = editing ? Color.White : Color.FromArgb(245, 245, 245);
            txtMAGV.BackColor = txtTenGV.BackColor =txtEmail.BackColor= txtSDT.BackColor = backColor;
            cboMonHoc.BackColor = cboLopCN.BackColor = backColor;
        }

        private void XoaTrang()
        {
            idGiaoVienDangChon = 0;
            txtMAGV.Clear();
            txtTenGV.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            cboMonHoc.SelectedIndex = -1;
            cboLopCN.SelectedIndex = -1;
        }

        // --- 3. XỬ LÝ DỮ LIỆU (EF CORE) ---

        // --- NẠP DỮ LIỆU CHO CÁC COMBOBOX
        private void LoadComboBox()
        {
            try
            {
                using (var context = new QLDiemContext())
                {
                    // 1. Nạp Chuyên môn
                    var dsMon = context.MonHoc.ToList();
                    cboChuyenMon.Items.Clear();
                    cboChuyenMon.Items.Add("--- Tất cả ---");
                    foreach (var m in dsMon) cboChuyenMon.Items.Add(m.TenMon);
                    cboChuyenMon.SelectedIndex = 0;

                    cboMonHoc.DataSource = dsMon;
                    cboMonHoc.DisplayMember = "TenMon";
                    cboMonHoc.ValueMember = "TenMon";

                    // 2. NẠP LỚP CHỦ NHIỆM (Đây là phần bạn đang thiếu)
                    var dsLop = context.LopHoc.ToList();
                    cboLopCN.DataSource = dsLop;
                    cboLopCN.DisplayMember = "TenLop"; // Hiển thị tên lớp (10A1, 11A2...)
                    cboLopCN.ValueMember = "TenLop";
                    cboLopCN.SelectedIndex = -1; // Để trống mặc định
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi nạp danh mục: " + ex.Message); }
        }

        private void LoadDuLieu(string tuKhoa = "")
        {
            db = new QLDiemContext();
            var query = db.GiaoVien.AsQueryable();

            // 1. Lọc theo chuyên môn (Giữ nguyên code cũ của bạn)
            if (cboChuyenMon.SelectedIndex > 0)
            {
                string cm = cboChuyenMon.SelectedItem.ToString();
                query = query.Where(g => g.ChuyenMon == cm);
            }

            // 2. Thêm phần lọc theo từ khóa (Họ tên HOẶC Lớp chủ nhiệm)
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                query = query.Where(g =>
                    g.HoTen.Contains(tuKhoa) ||
                    g.LopHocChuNhiems.Any(l => l.TenLop.Contains(tuKhoa))
                );
            }

            // 3. Lấy dữ liệu và ánh xạ sang ViewGiaoVien
            var result = query.Select(g => new ViewGiaoVien
            {
                ID = g.ID,
                MaGiaoVien = g.MaGiaoVien,
                HoTen = g.HoTen,
                SDT = g.SDT,
                ChuyenMon = g.ChuyenMon,
                Email = g.Email,
                // Chuỗi ghép này chỉ dùng để hiển thị lên lưới sau khi đã lọc xong
                LopChuNhiem = string.Join(", ", g.LopHocChuNhiems.Select(l => l.TenLop))
            }).ToList();

            dataGridView1.DataSource = result;
        }


        // --- 4. SỰ KIỆN TRÊN GRID VÀ NÚT BẤM ---

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Chỉ thực hiện khi click vào dòng dữ liệu và KHÔNG ở chế độ đang sửa
            if (e.RowIndex >= 0 && !isEditing)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                idGiaoVienDangChon = Convert.ToInt32(row.Cells["ID"].Value);

                // Đổ dữ liệu từ Grid xuống các ô nhập liệu
                txtMAGV.Text = row.Cells["MaGiaoVien"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value ?.ToString();
                txtTenGV.Text = row.Cells["HoTen"].Value?.ToString();
                txtSDT.Text = row.Cells["SDT"].Value?.ToString();
                cboMonHoc.Text = row.Cells["ChuyenMon"].Value?.ToString();
                cboLopCN.Text = row.Cells["LopChuNhiem"].Value?.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            XoaTrang();
            SetControlState(true); // Mở khóa để nhập mới
            txtMAGV.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idGiaoVienDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn một giáo viên từ danh sách!", "Thông báo");
                return;
            }
            SetControlState(true); // Mở khóa để tiến hành sửa dòng đang chọn
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra dữ liệu rỗng cơ bản
                if (string.IsNullOrWhiteSpace(txtMAGV.Text) || string.IsNullOrWhiteSpace(txtTenGV.Text))
                {
                    MessageBox.Show("Vui lòng nhập đủ Mã và Tên giáo viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                GiaoVien gv;
                bool isAddNew = (idGiaoVienDangChon == 0); // Biến cờ xác định đang Thêm hay Sửa

                if (isAddNew)
                {
                    // --- LOGIC THÊM MỚI ---
                    // Kiểm tra trùng mã giáo viên trước khi thêm
                    string maGVMoi = txtMAGV.Text.Trim();
                    if (db.GiaoVien.Any(x => x.MaGiaoVien == maGVMoi))
                    {
                        MessageBox.Show("Mã giáo viên này đã tồn tại trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    gv = new GiaoVien();
                    db.GiaoVien.Add(gv); // Thêm vào dbset
                }
                else
                {
                    // --- LOGIC SỬA ---
                    gv = db.GiaoVien.Find(idGiaoVienDangChon);
                    if (gv == null) return;
                }

                // Cập nhật thông tin (Dùng chung cho cả Thêm và Sửa)
                gv.MaGiaoVien = txtMAGV.Text.Trim();
                gv.HoTen = txtTenGV.Text.Trim();
                gv.SDT = txtSDT.Text.Trim();
                gv.ChuyenMon = cboMonHoc.Text;
                gv.Email = txtEmail.Text.Trim();

                // XỬ LÝ LỚP CHỦ NHIỆM
                string tenLopMoi = cboLopCN.Text;
                if (!string.IsNullOrEmpty(tenLopMoi))
                {
                    var lopMoi = db.LopHoc.FirstOrDefault(l => l.TenLop == tenLopMoi);
                    if (lopMoi != null)
                    {
                        // Kiểm tra xem lớp đó đã có GVCN chưa (và không phải là GV đang chỉnh sửa)
                        if (lopMoi.GiaoVienCN_ID != null && lopMoi.GiaoVienCN_ID != gv.ID)
                        {
                            MessageBox.Show($"Lớp {tenLopMoi} đã có giáo viên khác chủ nhiệm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Gỡ GV này khỏi các lớp cũ (nếu có)
                        var dsLopCu = db.LopHoc.Where(l => l.GiaoVienCN_ID == gv.ID).ToList();
                        foreach (var lop in dsLopCu) lop.GiaoVienCN_ID = null;

                        // Gán vào lớp mới
                        lopMoi.GiaoVienCN_ID = gv.ID;
                    }
                }
                else
                {
                    // Nếu bỏ trống lớp CN -> Gỡ chức chủ nhiệm
                    var dsLopCu = db.LopHoc.Where(l => l.GiaoVienCN_ID == gv.ID).ToList();
                    foreach (var lop in dsLopCu) lop.GiaoVienCN_ID = null;
                }

                // Lưu xuống SQL
                db.SaveChanges();

                MessageBox.Show(isAddNew ? "Thêm giáo viên thành công!" : "Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDuLieu();
                SetControlState(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idGiaoVienDangChon == 0) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa giáo viên này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var gv = db.GiaoVien.Find(idGiaoVienDangChon);
                    if (gv != null)
                    {
                        db.GiaoVien.Remove(gv);
                        db.SaveChanges();
                        XoaTrang();
                        LoadDuLieu();
                    }
                }
                catch { MessageBox.Show("Không thể xóa vì giáo viên này có dữ liệu liên quan (lớp học, điểm...)"); }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            SetControlState(false);
            XoaTrang(); // Thêm dòng này để reset các textbox
            LoadDuLieu();
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadDuLieu();
            XoaTrang(); // Thêm dòng này để reset các textbox
            SetControlState(false); // Đảm bảo giao diện quay về trạng thái bị khóa
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDuLieu(txtTimKiem.Text);
        }

        private void cboChuyenMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDuLieu(); // Tự động lọc khi chọn môn học ở ComboBox phía trên
        }

        // Định nghĩa cấu trúc dữ liệu để hiển thị lên bảng giáo viên
        public class ViewGiaoVien
        {
            public int ID { get; set; }
            public string MaGiaoVien { get; set; }
            public string HoTen { get; set; }
            public string SDT { get; set; }
            public string Email { get; set; }
            public string ChuyenMon { get; set; }
            public string LopChuNhiem { get; set; }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Workbook|*.xlsx", FileName = "DanhSachGiaoVien.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Tạo DataTable để chứa dữ liệu xuất
                        DataTable table = new DataTable();
                        table.Columns.Add("Mã GV");
                        table.Columns.Add("Họ Tên");
                        table.Columns.Add("Số điện thoại");
                        table.Columns.Add("Email");
                        table.Columns.Add("Chuyên môn");
                        table.Columns.Add("Lớp chủ nhiệm");

                        // Đổ dữ liệu từ DataGridView vào table
                        var data = (List<ViewGiaoVien>)dataGridView1.DataSource;
                        foreach (var item in data)
                        {
                            table.Rows.Add(item.MaGiaoVien, item.HoTen, item.SDT, item.Email, item.ChuyenMon, item.LopChuNhiem);
                        }

                        // Sử dụng ClosedXML để tạo file
                        using (XLWorkbook wb = new XLWorkbook())
                        {
                            var sheet = wb.Worksheets.Add(table, "GiaoVien");
                            sheet.Columns().AdjustToContents(); // Tự động căn chỉnh độ rộng cột
                            wb.SaveAs(sfd.FileName);
                            MessageBox.Show("Xuất dữ liệu ra Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xuất: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnNhapExcel_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Nhập dữ liệu từ tập tin Excel",
                Filter = "Tập tin Excel *.xlsx|*.xlsx"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                int thanhCong = 0;
                int thatBai = 0;
                StringBuilder nhatKyLoi = new StringBuilder();

                try
                {
                    using (XLWorkbook workbook = new XLWorkbook(ofd.FileName))
                    {
                        var sheet = workbook.Worksheet(1);
                        var rows = sheet.RowsUsed().Skip(1);

                        foreach (var row in rows)
                        {
                            try
                            {
                                using (var context = new QLDiemContext())
                                {
                                    // Đọc dữ liệu từ các cột Excel
                                    string ma = row.Cell(1).Value.ToString().Trim();
                                    string sdt = row.Cell(3).Value.ToString().Trim();
                                    string email = row.Cell(4).Value.ToString().Trim();
                                    string tenLop = row.Cell(6).Value.ToString().Trim();

                                    // 1. KIỂM TRA DUY NHẤT
                                    if (string.IsNullOrEmpty(ma)) throw new Exception("Mã giáo viên bị trống.");

                                    // Kiểm tra trùng Mã GV
                                    if (context.GiaoVien.Any(x => x.MaGiaoVien == ma))
                                        throw new Exception($"Mã GV '{ma}' đã tồn tại.");

                                    // Kiểm tra trùng Số điện thoại
                                    if (context.GiaoVien.Any(x => x.SDT == sdt))
                                        throw new Exception($"Số điện thoại '{sdt}' đã được giáo viên khác sử dụng.");

                                    // Kiểm tra trùng Email
                                    if (context.GiaoVien.Any(x => x.Email == email))
                                        throw new Exception($"Email '{email}' đã được giáo viên khác sử dụng.");

                                    // Kiểm tra trùng Lớp chủ nhiệm
                                    LopHoc lopHocObj = null;
                                    if (!string.IsNullOrEmpty(tenLop))
                                    {
                                        lopHocObj = context.LopHoc.FirstOrDefault(l => l.TenLop == tenLop);
                                        if (lopHocObj == null)
                                            throw new Exception($"Lớp '{tenLop}' không tồn tại trong hệ thống.");

                                        if (lopHocObj.GiaoVienCN_ID != null)
                                            throw new Exception($"Lớp '{tenLop}' đã có giáo viên khác chủ nhiệm.");
                                    }

                                    // 2. THÊM GIÁO VIÊN MỚI
                                    GiaoVien gv = new GiaoVien
                                    {
                                        MaGiaoVien = ma,
                                        HoTen = row.Cell(2).Value.ToString().Trim(),
                                        SDT = sdt,
                                        Email = email,
                                        ChuyenMon = row.Cell(5).Value.ToString().Trim()
                                    };

                                    context.GiaoVien.Add(gv);
                                    context.SaveChanges(); // Lưu để lấy ID giáo viên cho bảng LopHoc

                                    // 3. CẬP NHẬT CHỦ NHIỆM LỚP (Nếu có)
                                    if (lopHocObj != null)
                                    {
                                        lopHocObj.GiaoVienCN_ID = gv.ID;
                                        context.SaveChanges();
                                    }

                                    thanhCong++;
                                }
                            }
                            catch (Exception ex)
                            {
                                thatBai++;
                                nhatKyLoi.AppendLine($"- Dòng {row.RowNumber()}: {ex.Message}");
                            }
                        }
                    }

                    string ketQua = $"Đã xử lý xong!\n- Thành công: {thanhCong} dòng\n- Thất bại: {thatBai} dòng";
                    if (thatBai > 0)
                    {
                        ketQua += "\n\nChi tiết các lỗi:\n" + nhatKyLoi.ToString();
                        MessageBox.Show(ketQua, "Kết quả nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show(ketQua, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadDuLieu();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi file: " + ex.Message, "Lỗi nghiêm trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}