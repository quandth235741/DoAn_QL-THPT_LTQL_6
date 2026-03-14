using System.ComponentModel.DataAnnotations;

namespace QuanLyDiemTHPT.Data
{
    public class TaiKhoan
    {
        [Key]
        public int ID { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string LoaiTaiKhoan { get; set; } // Admin, GiaoVien
        public int? OwnerID { get; set; } // ID của GiaoVien sở hữu
    }
}