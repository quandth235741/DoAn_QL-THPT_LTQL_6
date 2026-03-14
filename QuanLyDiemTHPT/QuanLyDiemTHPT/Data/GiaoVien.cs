using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTHPT.Data
{
    [Table("GiaoVien")]
    public class GiaoVien
    {
        [Key]
        public int ID { get; set; }
        public string MaGiaoVien { get; set; }
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string ChuyenMon { get; set; }

        // Danh sách các lớp mà GV này chủ nhiệm
        public virtual ICollection<LopHoc> LopHocChuNhiems { get; set; }
    }
}