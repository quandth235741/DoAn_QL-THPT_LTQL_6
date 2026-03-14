using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDiemTHPT.Data
{
    public class ThoiKhoaBieu
    {
        [Key]
        public int ID { get; set; }
        public int Thu { get; set; }
        public int Tiet { get; set; }
        public int NamHocID { get; set; }
        public int HocKyID { get; set; }

        public int LopHocID { get; set; }
        [ForeignKey("LopHocID")]
        public virtual LopHoc LopHoc { get; set; }

        public int MonHocID { get; set; }
        [ForeignKey("MonHocID")]
        public virtual MonHoc MonHoc { get; set; }

        public int GiaoVienID { get; set; }
        [ForeignKey("GiaoVienID")]
        public virtual GiaoVien GiaoVien { get; set; }
    }
}