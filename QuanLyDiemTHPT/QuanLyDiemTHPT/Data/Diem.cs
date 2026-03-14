using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDiemTHPT.Data
{
    public class Diem
    {
        [Key]
        public int ID { get; set; }
        public double GiaTri { get; set; } // Điểm số (8.5)

        // Điểm của ai?
        public int HocSinhID { get; set; }
        [ForeignKey("HocSinhID")]
        public virtual HocSinh HocSinh { get; set; }

        // Môn gì?
        public int MonHocID { get; set; }
        [ForeignKey("MonHocID")]
        public virtual MonHoc MonHoc { get; set; }

        // Loại điểm gì (15p, 1 tiết)?
        public int LoaiDiemID { get; set; }
        [ForeignKey("LoaiDiemID")]
        public virtual LoaiDiem LoaiDiem { get; set; }

        // Thời gian nào
        public int HocKyID { get; set; }
        public int NamHocID { get; set; }
    }
}