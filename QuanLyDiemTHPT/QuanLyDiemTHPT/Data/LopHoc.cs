using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace QuanLyDiemTHPT.Data
{
    public class LopHoc
    {
        [Key]
        public int ID { get; set; }
        public string TenLop { get; set; }

        // Thuộc khối nào?
        public int KhoiLopID { get; set; }
        [ForeignKey("KhoiLopID")]
        public virtual KhoiLop KhoiLop { get; set; }

        // Thuộc năm học nào?
        public int NamHocID { get; set; }
        [ForeignKey("NamHocID")]
        public virtual NamHoc NamHoc { get; set; }

        // Ai chủ nhiệm?
        public int? GiaoVienCN_ID { get; set; }
        [ForeignKey("GiaoVienCN_ID")]
        public virtual GiaoVien GiaoVienCN { get; set; }

        // Danh sách học sinh của lớp
        public virtual ICollection<HocSinh> HocSinhs { get; set; }
    }
}