using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDiemTHPT.Data
{
    public class PhanCong
    {
        [Key]
        public int ID { get; set; }

        public int NamHocID { get; set; }
        public int HocKyID { get; set; }

        // Lớp nào?
        public int LopHocID { get; set; }
        [ForeignKey("LopHocID")]
        public virtual LopHoc LopHoc { get; set; }

        // Môn gì?
        public int MonHocID { get; set; }
        [ForeignKey("MonHocID")]
        public virtual MonHoc MonHoc { get; set; }

        // Giáo viên nào dạy?
        public int GiaoVienID { get; set; }
        [ForeignKey("GiaoVienID")]
        public virtual GiaoVien GiaoVien { get; set; }
    }
}