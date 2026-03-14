using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDiemTHPT.Data
{
    public class LichSuHoatDong
    {
        [Key]
        public int ID { get; set; }

        // Liên kết với bảng Tài Khoản để biết ai làm
        public int TaiKhoanID { get; set; }
        [ForeignKey("TaiKhoanID")]
        public virtual TaiKhoan TaiKhoan { get; set; }

        public DateTime ThoiGian { get; set; } // Thời gian thực hiện
        public string HanhDong { get; set; }   // VD: Đăng nhập, Sửa điểm, Xóa HS
        public string DoiTuong { get; set; }   // VD: HS Nguyễn Văn A, Lớp 10A1
        public string NoiDungChiTiet { get; set; } // VD: Sửa điểm Toán từ 5 -> 8
    }
}