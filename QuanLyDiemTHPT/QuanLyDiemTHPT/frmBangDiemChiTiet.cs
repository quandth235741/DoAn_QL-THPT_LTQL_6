using DocumentFormat.OpenXml.Spreadsheet;
using QuanLyDiemTHPT.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyDiemTHPT
{
    public partial class frmBangDiemChiTiet : Form
    {
        // 1. KHAI BÁO BIẾN DÙNG CHUNG
        QLDiemContext db = new QLDiemContext();
        bool isEditing = false;

        // Thay vì lưu ID của 1 con điểm, ta lưu Môn học đang chọn (vì 1 môn có nhiều con điểm)
        int idMonHocDangChon = 0;

        public int idHocSinhHienTai; // Chờ nhận từ form danh sách học sinh truyền qua

        public frmBangDiemChiTiet()
        {
            InitializeComponent();
           
        }

        private void frmBangDiemChiTiet_Load(object sender, EventArgs e)
        {
            // Cấu hình DataGridView
            dgvBangDiem.AutoGenerateColumns = false;
            dgvBangDiem.AllowUserToAddRows = false;
            dgvBangDiem.ReadOnly = true;
            dgvBangDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            LoadComboBox();
            SetControlState(false);
            txtHoTen.ReadOnly = true;
        }

        // --- 2. QUẢN LÝ TRẠNG THÁI GIAO DIỆN ---
        private void SetControlState(bool editing)
        {
            isEditing = editing;

            // Nút bấm
            btnLuu.Enabled = editing;
            btnHuy.Enabled = editing;
            btnThem.Enabled = !editing;
            btnSua.Enabled = !editing;
            btnXoa.Enabled = !editing;

            // Ô nhập liệu
            cboMonHoc.Enabled = editing;
            txtDiemMieng.ReadOnly = !editing;
            txtKT15p.ReadOnly = !editing;
            txtKT45p.ReadOnly = !editing;
            txtCuoiKy.ReadOnly = !editing;
            txtTBC.ReadOnly = true; // Luôn khóa

            // Đổi màu nền
            System.Drawing.Color backColor = editing ? System.Drawing.Color.White : System.Drawing.Color.FromArgb(245, 245, 245);
            txtDiemMieng.BackColor = txtKT15p.BackColor = txtKT45p.BackColor = txtCuoiKy.BackColor = backColor;
        }

        private void XoaTrang()
        {
            idMonHocDangChon = 0;
            cboMonHoc.SelectedIndex = -1;
            txtDiemMieng.Clear();
            txtKT15p.Clear();
            txtKT45p.Clear();
            txtCuoiKy.Clear();
            txtTBC.Clear();
        }

        // --- 3. XỬ LÝ DỮ LIỆU (EF CORE) ---
        private void LoadComboBox()
        {
            try
            {
                using (var context = new QLDiemContext())
                {
                    // Lớp
                    var dsLop = context.LopHoc.ToList();
                    cboDSLop.DataSource = dsLop;
                    cboDSLop.DisplayMember = "TenLop";
                    cboDSLop.ValueMember = "ID";

                    // Học kỳ
                    var dsHocKy = context.HocKy.ToList();
                    cboHocKy.DataSource = dsHocKy;
                    cboHocKy.DisplayMember = "TenHocKy";
                    cboHocKy.ValueMember = "ID";

                    // Môn học
                    var dsMonHoc = context.MonHoc.ToList();
                    cboMonHoc.DataSource = dsMonHoc;
                    cboMonHoc.DisplayMember = "TenMon";
                    cboMonHoc.ValueMember = "ID";
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi nạp danh mục: " + ex.Message); }
        }

        private void LoadDuLieu()
        {
            if (cboDSLop.SelectedValue == null || cboHocKy.SelectedValue == null || idHocSinhHienTai == 0) return;

            db = new QLDiemContext();
            int idHocKy = (int)cboHocKy.SelectedValue;

            // BƯỚC 1: Lấy điểm thô (dạng dọc) từ database
            var rawData = db.Diem
                .Where(d => d.HocSinhID == idHocSinhHienTai && d.HocKyID == idHocKy)
                .Select(d => new { d.MonHocID, d.MonHoc.TenMon, d.LoaiDiemID, d.GiaTri })
                .ToList();

            // BƯỚC 2: Gom nhóm (Pivot) thành hàng ngang cho DataGridView
            var result = rawData.GroupBy(d => new { d.MonHocID, d.TenMon }).Select(g =>
            {
                // Lấy từng con điểm
                double? m = g.FirstOrDefault(x => x.LoaiDiemID == 1)?.GiaTri;
                double? p15 = g.FirstOrDefault(x => x.LoaiDiemID == 2)?.GiaTri;
                double? p45 = g.FirstOrDefault(x => x.LoaiDiemID == 3)?.GiaTri;
                double? ck = g.FirstOrDefault(x => x.LoaiDiemID == 4)?.GiaTri;

                // Tính TBC tạm thời để hiển thị trên lưới
                double diemTBC = 0;
                if (m.HasValue && p15.HasValue && p45.HasValue && ck.HasValue)
                {
                    diemTBC = (m.Value + p15.Value + (p45.Value * 2) + (ck.Value * 3)) / 7;
                }

                return new
                {
                    MonHocID = g.Key.MonHocID,
                    TenMon = g.Key.TenMon,
                    DiemMieng = m?.ToString() ?? "",
                    Diem15p = p15?.ToString() ?? "",
                    Diem45p = p45?.ToString() ?? "",
                    DiemCuoiKy = ck?.ToString() ?? "",
                    DiemTBC = diemTBC > 0 ? Math.Round(diemTBC, 1).ToString() : ""
                };
            }).ToList();

            dgvBangDiem.DataSource = result;
        }

        // --- 4. SỰ KIỆN NÚT BẤM ---
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (idHocSinhHienTai == 0)
            {
                MessageBox.Show("Chưa xác định được Học sinh để nhập điểm!", "Thông báo");
                return;
            }
            XoaTrang();
            SetControlState(true);
            cboMonHoc.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idMonHocDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng môn học trên lưới để sửa!", "Thông báo");
                return;
            }
            SetControlState(true);
            cboMonHoc.Enabled = false; // Đang sửa thì không cho đổi môn học
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                int monHocId = (int)cboMonHoc.SelectedValue;
                int hocKyId = (int)cboHocKy.SelectedValue;
                int namHocId = 1; // Giả sử Năm học ID = 1 (vì form chưa có chọn Năm học)

                // HÀM LƯU TỪNG CON ĐIỂM VÀO DATABASE DẠNG DỌC
                void LuuConDiem(int loaiDiemId, string giaTriStr)
                {
                    if (double.TryParse(giaTriStr, out double val))
                    {
                        var d = db.Diem.FirstOrDefault(x =>
                            x.HocSinhID == idHocSinhHienTai && x.MonHocID == monHocId &&
                            x.HocKyID == hocKyId && x.LoaiDiemID == loaiDiemId);

                        if (d == null) // Thêm mới
                        {
                            db.Diem.Add(new Diem
                            {
                                HocSinhID = idHocSinhHienTai,
                                MonHocID = monHocId,
                                HocKyID = hocKyId,
                                NamHocID = namHocId,
                                LoaiDiemID = loaiDiemId,
                                GiaTri = val
                            });
                        }
                        else // Cập nhật
                        {
                            d.GiaTri = val;
                        }
                    }
                }

                // Lưu lần lượt 4 loại điểm
                LuuConDiem(1, txtDiemMieng.Text);
                LuuConDiem(2, txtKT15p.Text);
                LuuConDiem(3, txtKT45p.Text);
                LuuConDiem(4, txtCuoiKy.Text);

                db.SaveChanges(); // Lệnh này mới thực sự đẩy dữ liệu lên SQL Server

                MessageBox.Show("Lưu điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDuLieu();
                SetControlState(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idMonHocDangChon == 0) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ điểm của môn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int hocKyId = (int)cboHocKy.SelectedValue;

                // Lấy ra tất cả các con điểm của môn học này để xóa
                var dsDiemXoa = db.Diem.Where(d =>
                    d.HocSinhID == idHocSinhHienTai &&
                    d.HocKyID == hocKyId &&
                    d.MonHocID == idMonHocDangChon).ToList();

                db.Diem.RemoveRange(dsDiemXoa);
                db.SaveChanges();

                XoaTrang();
                LoadDuLieu();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            SetControlState(false);
            LoadDuLieu();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadDuLieu();
        }

        private void dgvBangDiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !isEditing)
            {
                DataGridViewRow row = dgvBangDiem.Rows[e.RowIndex];

                if (row.Cells["MonHocID"].Value != null)
                {
                    idMonHocDangChon = Convert.ToInt32(row.Cells["MonHocID"].Value);
                    cboMonHoc.SelectedValue = idMonHocDangChon;
                }

                txtDiemMieng.Text = row.Cells["DiemMieng"].Value?.ToString();
                txtKT15p.Text = row.Cells["Diem15p"].Value?.ToString();
                txtKT45p.Text = row.Cells["Diem45p"].Value?.ToString();
                txtCuoiKy.Text = row.Cells["DiemCuoiKy"].Value?.ToString();
                txtTBC.Text = row.Cells["DiemTBC"].Value?.ToString();
            }
        }

        private void cboDSLop_SelectedIndexChanged(object sender, EventArgs e) => LoadDuLieu();
        private void cboHocKy_SelectedIndexChanged(object sender, EventArgs e) => LoadDuLieu();
    }
}