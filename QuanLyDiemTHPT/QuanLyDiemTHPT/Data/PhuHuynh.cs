using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDiemTHPT.Data
{
    public class PhuHuynh
    {
        [Key]
        public int ID { get; set; }
        public string HoTenCha { get; set; }
        public string SDTCha { get; set; }
        public string HoTenMe { get; set; }
        public string SDTMe { get; set; }
        public string NgheNghiepCha { get; set; }
        public string NgheNghiepMe { get; set; }

        // Của học sinh nào?
        public int HocSinhID { get; set; }
        [ForeignKey("HocSinhID")]
        public virtual HocSinh HocSinh { get; set; }
    }
}