using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDiemTHPT.Data
{
    [Table("vw_DiemTrungBinhMon")]
    public class vw_DiemTrungBinhMon
    {
        public int HocSinhID { get; set; }
        public int MonHocID { get; set; }
        public int HocKyID { get; set; }
        public int NamHocID { get; set; }

        public string MaHocSinh { get; set; }
        public string TenHocSinh { get; set; }
        public string TenMon { get; set; }
        public string TenHocKy { get; set; }
        public string TenNamHoc { get; set; }
        public double DiemTrungBinh { get; set; }
    }
}