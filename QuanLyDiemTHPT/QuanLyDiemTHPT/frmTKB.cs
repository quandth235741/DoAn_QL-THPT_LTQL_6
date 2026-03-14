using ClosedXML.Excel;
using QuanLyDiemTHPT.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLyDiemTHPT
{
    public partial class frmTKB : Form
    {
        // Khởi tạo DB Context
        QLDiemContext db = new QLDiemContext();

        // Biến cờ để xác định đang ở chế độ Thêm hay Sửa
        bool isThemMoi = false;

        public frmTKB()
        {
            InitializeComponent();
            // Đăng ký sự kiện Click vào dòng trên lưới
            dataGridView1.CellClick += dataGridView1_CellClick;

            // Đăng ký sự kiện thay đổi lựa chọn cho ComboBox
            cboDSLop.SelectedIndexChanged += cboDSLop_SelectedIndexChanged;
            cboMonHoc.SelectedIndexChanged += cboMonHoc_SelectedIndexChanged;
        }

        private void frmTKB_Load(object sender, EventArgs e)
        {
            LoadComboBoxData();
            LoadDuLieu();
            SetControlState(false); // Khóa các ô nhập liệu lúc mới lên
        }

        // --- CÁC HÀM HỖ TRỢ ---

        private void LoadComboBoxData()
        {
            try
            {
                var dsLop = db.LopHoc.ToList();

                // 1. Load danh sách Lớp cho ComboBox LỌC (phía trên)
                cboDSLop.DataSource = dsLop;
                cboDSLop.DisplayMember = "TenLop";
                cboDSLop.ValueMember = "ID";
                cboDSLop.SelectedIndex = -1;

                // 2. Load danh sách Lớp cho ComboBox NHẬP LIỆU (phía dưới)
                cboLop.DataSource = dsLop.ToList();
                cboLop.DisplayMember = "TenLop";
                cboLop.ValueMember = "ID";
                cboLop.SelectedIndex = -1;

                // 3. Load danh sách Môn học
                cboMonHoc.DataSource = db.MonHoc.ToList();
                cboMonHoc.DisplayMember = "TenMon";
                cboMonHoc.ValueMember = "ID";
                cboMonHoc.SelectedIndex = -1;

                // 4. Mặc định để trống Giáo viên
                cboGiaoVien.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục: " + ex.Message);
            }
        }

        private void LoadDuLieu()
        {
            db = new QLDiemContext();
            var query = db.ThoiKhoaBieu.AsQueryable();

            // Lọc theo lớp nếu có chọn ở ComboBox Lọc phía trên
            if (cboDSLop.SelectedValue != null && int.TryParse(cboDSLop.SelectedValue.ToString(), out int lopId))
            {
                query = query.Where(t => t.LopHocID == lopId);
            }

            // HIỂN THỊ VÀ SẮP XẾP: Lớp trước -> Thứ sau
            var result = query.Select(t => new
            {
                t.ID,
                ThuSo = t.Thu, // Dùng để sắp xếp số Thứ (2, 3, 4...)
                Lop = t.LopHoc.TenLop,
                Thu = "Thứ " + t.Thu,
                MonHoc = t.MonHoc.TenMon,
                GiaoVien = t.GiaoVien.HoTen,
                t.Tiet
            })
            .OrderBy(t => t.Lop)    // Ưu tiên 1: Xếp theo Tên Lớp (A, B, C...)
            .ThenBy(t => t.ThuSo)   // Ưu tiên 2: Xếp theo Thứ (Thứ 2 -> Thứ 7)
            .ToList();

            dataGridView1.DataSource = result;

            // Ẩn ID và các cột phụ
            if (dataGridView1.Columns["ID"] != null) dataGridView1.Columns["ID"].Visible = false;
            if (dataGridView1.Columns["ThuSo"] != null) dataGridView1.Columns["ThuSo"].Visible = false;
            if (dataGridView1.Columns["MonHoc"] != null) dataGridView1.Columns["MonHoc"].HeaderText = "Môn học";
        }

        private void SetControlState(bool editing)
        {
            // cboDSLop (ComboBox lọc phía trên) LUÔN LUÔN MỞ
            cboDSLop.Enabled = true;

            // Các ô nhập liệu phía dưới chỉ mở khi nhấn Thêm/Sửa
            cboLop.Enabled = editing;
            txtThu.Enabled = editing;
            txtTiet.Enabled = editing;
            cboMonHoc.Enabled = editing;
            cboGiaoVien.Enabled = editing;

            // Bật/tắt các nút chức năng
            btnThem.Enabled = !editing;
            btnSua.Enabled = !editing;
            btnXoa.Enabled = !editing;
            btnLuu.Enabled = editing;
            btnHuy.Enabled = editing;
        }

        // --- SỰ KIỆN CLICK BẢNG TRUYỀN DỮ LIỆU ---
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Truyền dữ liệu xuống nhưng không cho sửa (trừ khi nhấn Thêm/Sửa)
            if (e.RowIndex >= 0 && !btnLuu.Enabled)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtThu.Text = row.Cells["Thu"].Value.ToString().Replace("Thứ ", "");
                cboLop.Text = row.Cells["Lop"].Value.ToString();
                cboMonHoc.Text = row.Cells["MonHoc"].Value.ToString();
                txtTiet.Text = row.Cells["Tiet"].Value.ToString();
                cboGiaoVien.Text = row.Cells["GiaoVien"].Value.ToString();
            }
        }

        // --- XỬ LÝ LỌC VÀ ĐIỀU KIỆN ---

        private void cboDSLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isThemMoi && !btnLuu.Enabled)
            {
                LoadDuLieu();
            }
        }

        private void cboMonHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lọc giáo viên đúng chuyên môn
            if (cboMonHoc.SelectedValue != null && int.TryParse(cboMonHoc.SelectedValue.ToString(), out int monId))
            {
                var monChon = db.MonHoc.Find(monId);
                if (monChon != null)
                {
                    var dsGiaoVien = db.GiaoVien
                                       .Where(g => g.ChuyenMon == monChon.TenMon)
                                       .ToList();

                    cboGiaoVien.DataSource = dsGiaoVien;
                    cboGiaoVien.DisplayMember = "HoTen";
                    cboGiaoVien.ValueMember = "ID";
                    cboGiaoVien.SelectedIndex = -1;
                }
            }
        }

        // --- CÁC NÚT CHỨC NĂNG ---

        private void btnThem_Click(object sender, EventArgs e)
        {
            isThemMoi = true;
            ClearInputs();
            SetControlState(true);
            txtThu.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                isThemMoi = false;
                SetControlState(true);
            }
            else MessageBox.Show("Vui lòng chọn lịch học cần sửa!");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboLop.SelectedValue == null || cboMonHoc.SelectedValue == null || string.IsNullOrEmpty(txtThu.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                if (isThemMoi)
                {
                    var tkbMoi = new ThoiKhoaBieu
                    {
                        LopHocID = (int)cboLop.SelectedValue,
                        MonHocID = (int)cboMonHoc.SelectedValue,
                        GiaoVienID = (int)cboGiaoVien.SelectedValue,
                        Thu = int.Parse(txtThu.Text),
                        Tiet = int.Parse(txtTiet.Text),
                        NamHocID = 1,
                        HocKyID = 1
                    };
                    db.ThoiKhoaBieu.Add(tkbMoi);
                }
                else
                {
                    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
                    var tkbSua = db.ThoiKhoaBieu.Find(id);
                    if (tkbSua != null)
                    {
                        tkbSua.LopHocID = (int)cboLop.SelectedValue;
                        tkbSua.MonHocID = (int)cboMonHoc.SelectedValue;
                        tkbSua.GiaoVienID = (int)cboGiaoVien.SelectedValue;
                        tkbSua.Thu = int.Parse(txtThu.Text);
                        tkbSua.Tiet = int.Parse(txtTiet.Text);
                    }
                }
                db.SaveChanges();
                MessageBox.Show("Lưu thành công!");
                LoadDuLieu();
                SetControlState(false);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message); }
        }

        // --- NHẬP/XUẤT EXCEL (Chuẩn ClosedXML) ---

        private void btnXuatExcel_Click_1(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Workbook|*.xlsx", FileName = "TKB_Xuat.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("Lớp"); table.Columns.Add("Thứ");
                    table.Columns.Add("Tiết"); table.Columns.Add("Môn học"); table.Columns.Add("Giáo viên");

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow)
                            table.Rows.Add(row.Cells["Lop"].Value, row.Cells["Thu"].Value,
                                           row.Cells["Tiet"].Value, row.Cells["MonHoc"].Value,
                                           row.Cells["GiaoVien"].Value);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        wb.Worksheets.Add(table, "TKB").Columns().AdjustToContents();
                        wb.SaveAs(sfd.FileName);
                        MessageBox.Show("Xuất Excel thành công!");
                    }
                }
            }
        }

        private void btnNhapExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Excel Workbook|*.xlsx" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook workbook = new XLWorkbook(ofd.FileName))
                    {
                        var sheet = workbook.Worksheet(1);
                        var rows = sheet.RowsUsed().Skip(1);
                        int count = 0;
                        using (var context = new QLDiemContext())
                        {
                            foreach (var row in rows)
                            {
                                int thu = int.Parse(row.Cell(1).Value.ToString());
                                int tiet = int.Parse(row.Cell(2).Value.ToString());
                                string tenLop = row.Cell(3).Value.ToString().Trim();
                                string tenMon = row.Cell(4).Value.ToString().Trim();
                                string tenGV = row.Cell(5).Value.ToString().Trim();

                                var lop = context.LopHoc.FirstOrDefault(l => l.TenLop == tenLop);
                                var mon = context.MonHoc.FirstOrDefault(m => m.TenMon == tenMon);
                                var gv = context.GiaoVien.FirstOrDefault(g => g.HoTen == tenGV);

                                if (lop != null && mon != null && gv != null)
                                {
                                    if (!context.ThoiKhoaBieu.Any(t => t.Thu == thu && t.Tiet == tiet && t.LopHocID == lop.ID))
                                    {
                                        context.ThoiKhoaBieu.Add(new ThoiKhoaBieu { Thu = thu, Tiet = tiet, LopHocID = lop.ID, MonHocID = mon.ID, GiaoVienID = gv.ID, NamHocID = 1, HocKyID = 1 });
                                        count++;
                                    }
                                }
                            }
                            context.SaveChanges();
                        }
                        MessageBox.Show($"Đã nhập {count} dòng thành công!");
                        LoadDuLieu();
                    }
                }
                catch (Exception ex) { MessageBox.Show("Lỗi nhập Excel: " + ex.Message); }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e) => SetControlState(false);
        private void btnTaiLai_Click(object sender, EventArgs e) => LoadDuLieu();
        private void btnThoat_Click_1(object sender, EventArgs e) => this.Close();

        private void ClearInputs()
        {
            txtThu.Clear(); txtTiet.Clear();
            cboLop.SelectedIndex = -1; cboMonHoc.SelectedIndex = -1; cboGiaoVien.SelectedIndex = -1;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem người dùng đã chọn dòng nào trên lưới chưa
            if (dataGridView1.CurrentRow != null)
            {
                // 2. Hiện hộp thoại xác nhận để tránh người dùng bấm nhầm
                DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa lịch học này không?", "Xác nhận xóa",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (dr == DialogResult.Yes)
                {
                    try
                    {
                        // 3. Lấy ID từ dòng đang chọn (Dù cột ID bị ẩn bạn vẫn lấy được giá trị này)
                        int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

                        // 4. Tìm bản ghi trong Database thông qua ID
                        var itemXoa = db.ThoiKhoaBieu.Find(id);

                        if (itemXoa != null)
                        {
                            // 5. Xóa và lưu thay đổi vào CSDL
                            db.ThoiKhoaBieu.Remove(itemXoa);
                            db.SaveChanges();

                            MessageBox.Show("Xóa thời khóa biểu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 6. Gọi hàm LoadDuLieu để cập nhật lại danh sách trên DataGridView
                            LoadDuLieu();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Có lỗi xảy ra khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một lịch học trên danh sách để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}