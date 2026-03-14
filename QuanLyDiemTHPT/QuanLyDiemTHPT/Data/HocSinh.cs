using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace QuanLyDiemTHPT.Data
{
    public class HocSinh
    {
        [Key]
        public int ID { get; set; }
        public string MaHocSinh { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public bool GioiTinh { get; set; }
        public string DiaChi { get; set; }

        // Học sinh thuộc lớp nào
        public int LopHocID { get; set; }
        [ForeignKey("LopHocID")]
        public virtual LopHoc LopHoc { get; set; }

        // Thông tin phụ huynh (1-1)
        public virtual PhuHuynh PhuHuynh { get; set; }

        // Danh sách điểm số của HS này
        public virtual ICollection<Diem> Diems { get; set; }
    }
}