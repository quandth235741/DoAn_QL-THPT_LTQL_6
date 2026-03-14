using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace QuanLyDiemTHPT.Data
{
    public class NamHoc
    {
        [Key]
        public int ID { get; set; }
        public string TenNamHoc { get; set; }
        public virtual ICollection<LopHoc> LopHocs { get; set; }
    }

    public class HocKy
    {
        [Key]
        public int ID { get; set; }
        public string TenHocKy { get; set; }
        public int HeSo { get; set; }
    }

    public class KhoiLop
    {
        [Key]
        public int ID { get; set; }
        public string TenKhoi { get; set; }
        public virtual ICollection<LopHoc> LopHocs { get; set; }
    }

    public class MonHoc
    {
        [Key]
        public int ID { get; set; }
        public string TenMon { get; set; }
        public int SoTiet { get; set; }
        public int HeSo { get; set; }
    }

    public class LoaiDiem
    {
        [Key]
        public int ID { get; set; }
        public string TenLoai { get; set; }
        public int HeSo { get; set; }
    }
}