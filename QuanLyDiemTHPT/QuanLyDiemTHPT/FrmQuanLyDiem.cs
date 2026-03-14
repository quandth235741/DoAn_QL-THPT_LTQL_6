using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyDiemTHPT.Data;

namespace QuanLyDiemTHPT
{
    public partial class FrmQuanLyDiem : Form
    {
        private bool isFormLoaded = false;

        public FrmQuanLyDiem()
        {
            InitializeComponent();
        }

        // Đã thêm cột DiemTBChung vào class
        public class BangDiemTongHop
        {
            public string HoTen { get; set; }
            public string TenLop { get; set; }
            public double? Toan { get; set; }
            public double? VatLy { get; set; }
            public double? Hoa { get; set; }
            public double? SinhHoc { get; set; }
            public double? LichSu { get; set; }
            public double? DiaLy { get; set; }
            public double? TiengAnh { get; set; }
            public double? GDCD { get; set; }
            public double? TinHoc { get; set; }
            public double? NguVan { get; set; }
            public double? DiemTBChung { get; set; } // <--- Cột mới thêm
        }

        private void FrmQuanLyDiem_Load(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.AutoGenerateColumns = false;

                using (var db = new QLDiemContext())
                {
                    // 1. Nạp danh sách Lớp và thêm "Tất cả"
                    var dsLop = db.LopHoc.ToList();
                    dsLop.Insert(0, new LopHoc { ID = 0, TenLop = "Tất cả" });
                    cboDSLop.DataSource = dsLop;
                    cboDSLop.DisplayMember = "TenLop";
                    cboDSLop.ValueMember = "ID";

                    // 2. Nạp danh sách Học kỳ và thêm "Cả năm"
                    var dsHocKy = db.HocKy.ToList();
                    dsHocKy.Insert(0, new HocKy { ID = 0, TenHocKy = "Cả năm" });
                    cboHocKy.DataSource = dsHocKy;
                    cboHocKy.DisplayMember = "TenHocKy";
                    cboHocKy.ValueMember = "ID";
                }

                txtTimKiem.Text = "";
                isFormLoaded = true;

                LoadDuLieuDiem();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu ban đầu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDuLieuDiem()
        {
            if (!isFormLoaded || cboDSLop.SelectedValue == null || cboHocKy.SelectedValue == null)
                return;

            int idLopChon = (int)cboDSLop.SelectedValue;
            int idHocKyChon = (int)cboHocKy.SelectedValue;
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();

            try
            {
                using (var db = new QLDiemContext())
                {
                    // 1. Lấy danh sách học sinh
                    var queryHocSinh = from hs in db.HocSinh
                                       join lop in db.LopHoc on hs.LopHocID equals lop.ID
                                       select new { hs.ID, hs.HoTen, lop.TenLop, hs.LopHocID };

                    if (idLopChon != 0)
                    {
                        queryHocSinh = queryHocSinh.Where(x => x.LopHocID == idLopChon);
                    }

                    if (!string.IsNullOrEmpty(tuKhoa))
                    {
                        queryHocSinh = queryHocSinh.Where(x => x.HoTen.ToLower().Contains(tuKhoa));
                    }
                    var danhSachHocSinh = queryHocSinh.ToList();

                    // 2. Lấy dữ liệu điểm từ VIEW thay vì tính toán thủ công
                    var queryDiem = db.vw_DiemTrungBinhMons.AsQueryable();

                    if (idHocKyChon != 0)
                    {
                        queryDiem = queryDiem.Where(d => d.HocKyID == idHocKyChon);
                    }
                    var tatCaDiem = queryDiem.ToList();

                    // 3. Xoay dữ liệu và tính Điểm Trung Bình Chung
                    var duLieuHienThi = danhSachHocSinh.Select(hs =>
                    {
                        var diemCuaHs = tatCaDiem.Where(d => d.HocSinhID == hs.ID).ToList();

                        // Hàm phụ lấy điểm trực tiếp từ dữ liệu của View
                        double? LayDiemMon(string tenMon)
                        {
                            var mon = diemCuaHs.FirstOrDefault(d => d.TenMon == tenMon);
                            return mon?.DiemTrungBinh; // Trả về null nếu không có điểm
                        }

                        // Lấy điểm từng môn
                        double? toan = LayDiemMon("Toán học");
                        double? vatly = LayDiemMon("Vật lý");
                        double? hoa = LayDiemMon("Hóa học");
                        double? sinhhoc = LayDiemMon("Sinh học");
                        double? lichsu = LayDiemMon("Lịch sử");
                        double? dialy = LayDiemMon("Địa lý");
                        double? tienganh = LayDiemMon("Tiếng Anh");
                        double? gdcd = LayDiemMon("GDCD");
                        double? tinhoc = LayDiemMon("Tin học");
                        double? nguvan = LayDiemMon("Ngữ văn");

                        // Tính điểm trung bình chung (chỉ tính những môn có điểm)
                        var danhSachDiem = new List<double?> { toan, vatly, hoa, sinhhoc, lichsu, dialy, tienganh, gdcd, tinhoc, nguvan };
                        var cacMonCoDiem = danhSachDiem.Where(d => d.HasValue).Select(d => d.Value).ToList();

                        double? diemTBChung = null;
                        if (cacMonCoDiem.Any())
                        {
                            // Cộng tổng điểm các môn chia cho số môn có điểm, làm tròn 1 chữ số
                            diemTBChung = Math.Round(cacMonCoDiem.Average(), 1);
                        }

                        return new BangDiemTongHop
                        {
                            HoTen = hs.HoTen,
                            TenLop = hs.TenLop,
                            Toan = toan,
                            VatLy = vatly,
                            Hoa = hoa,
                            SinhHoc = sinhhoc,
                            LichSu = lichsu,
                            DiaLy = dialy,
                            TiengAnh = tienganh,
                            GDCD = gdcd,
                            TinHoc = tinhoc,
                            NguVan = nguvan,
                            DiemTBChung = diemTBChung // Gán kết quả vào đây
                        };
                    }).ToList();

                    // 4. Gán vào DataGridView
                    dataGridView1.DataSource = duLieuHienThi;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải bảng điểm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboDSLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDuLieuDiem();
        }

        private void cboHocKy_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDuLieuDiem();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LoadDuLieuDiem();
        }
    }
}