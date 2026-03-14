using QuanLyDiemTHPT.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyDiemTHPT
{
    public partial class frmLSHD : Form
    {
        QLDiemContext db = new QLDiemContext();

        public frmLSHD()
        {
            InitializeComponent();
        }

        private void frmLSHD_Load(object sender, EventArgs e)
        {
            // 1. Cấu hình DataGridView
            dataGridView1.AutoGenerateColumns = false;

            // 2. Load danh sách tài khoản vào ComboBox "Đối tượng" (Người thực hiện)
            var dsTaiKhoan = db.TaiKhoan.ToList();
            dsTaiKhoan.Insert(0, new TaiKhoan { ID = 0, TenDangNhap = "--- Tất cả ---" });
            cboDoiTuong.DataSource = dsTaiKhoan;
            cboDoiTuong.DisplayMember = "TenDangNhap";
            cboDoiTuong.ValueMember = "ID";

            // 3. Tải dữ liệu mặc định (hôm nay)
            LoadDuLieu();
        }

        private void LoadDuLieu()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1); // Lấy đến hết ngày

            // Truy vấn dữ liệu kết hợp bảng TaiKhoan
            var query = from ls in db.LichSuHoatDong
                        join tk in db.TaiKhoan on ls.TaiKhoanID equals tk.ID
                        where ls.ThoiGian >= tuNgay && ls.ThoiGian < denNgay
                        select new ViewLichSu
                        {
                            ThoiGian = ls.ThoiGian,
                            TenTaiKhoan = tk.TenDangNhap,
                            HanhDong = ls.HanhDong,
                            DoiTuong = ls.DoiTuong,
                            NoiDungChiTiet = ls.NoiDungChiTiet
                        };

            // Lọc theo ComboBox Tài khoản nếu có chọn
            if (cboDoiTuong.SelectedIndex > 0)
            {
                int tkId = (int)cboDoiTuong.SelectedValue;
                query = query.Where(x => db.LichSuHoatDong.Any(ls => ls.TaiKhoanID == tkId));
            }

            // Lọc theo từ khóa tìm kiếm
            string tuKhoa = txtTimKiem.Text.ToLower();
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(x => x.HanhDong.ToLower().Contains(tuKhoa) ||
                                         x.DoiTuong.ToLower().Contains(tuKhoa) ||
                                         x.NoiDungChiTiet.ToLower().Contains(tuKhoa));
            }

            dataGridView1.DataSource = query.OrderByDescending(x => x.ThoiGian).ToList();
        }
        public class ViewLichSu
        {
            public DateTime ThoiGian { get; set; }
            public string TenTaiKhoan { get; set; } // Lấy từ bảng TaiKhoan
            public string HanhDong { get; set; }
            public string DoiTuong { get; set; }
            public string NoiDungChiTiet { get; set; }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDuLieu();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}