using QuanLyDiemTHPT.Data;
using System;

namespace QuanLyDiemTHPT
{
    public static class Session
    {
        // Lưu thông tin người đang đăng nhập
        public static TaiKhoan TaiKhoanHienTai { get; set; }

        // Kiểm tra quyền Admin
        public static bool IsAdmin()
        {
            return TaiKhoanHienTai != null && TaiKhoanHienTai.LoaiTaiKhoan == "Admin";
        }

        // Hàm ghi log dùng chung
        public static void LuuLichSu(QLDiemContext db, string hanhDong, string doiTuong, string chiTiet = "")
        {
            if (TaiKhoanHienTai == null) return;

            var log = new LichSuHoatDong
            {
                TaiKhoanID = TaiKhoanHienTai.ID,
                ThoiGian = DateTime.Now,
                HanhDong = hanhDong,
                DoiTuong = doiTuong,
                NoiDungChiTiet = chiTiet
            };

            db.LichSuHoatDong.Add(log);
            // Lưu ý: Hàm này chỉ Add vào Context, người gọi cần db.SaveChanges() để chốt xuống DB
            // Hoặc nếu muốn lưu ngay lập tức:
            db.SaveChanges();
        }
    }
}