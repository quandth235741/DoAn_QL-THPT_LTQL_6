using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace QuanLyDiemTHPT.Data
{
    public class QLDiemContext : DbContext
    {
        public DbSet<NamHoc> NamHoc { get; set; }
        public DbSet<HocKy> HocKy { get; set; }
        public DbSet<KhoiLop> KhoiLop { get; set; }
        public DbSet<MonHoc> MonHoc { get; set; }
        public DbSet<LoaiDiem> LoaiDiem { get; set; }

        public DbSet<GiaoVien> GiaoVien { get; set; }
        public DbSet<LopHoc> LopHoc { get; set; }
        public DbSet<HocSinh> HocSinh { get; set; }
        public DbSet<PhuHuynh> PhuHuynh { get; set; }

        public DbSet<PhanCong> PhanCong { get; set; }
        public DbSet<Diem> Diem { get; set; }
        public DbSet<ThoiKhoaBieu> ThoiKhoaBieu { get; set; }
        public DbSet<TaiKhoan> TaiKhoan { get; set; }
        public DbSet<LichSuHoatDong> LichSuHoatDong { get; set; }

        // DbSet gọi View từ SQL
        public DbSet<vw_DiemTrungBinhMon> vw_DiemTrungBinhMons { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string strConn = ConfigurationManager.ConnectionStrings["ChuoiKetNoiChinh"].ConnectionString;
                optionsBuilder.UseSqlServer(strConn);
            }
        }

        // ====================================================================
        // ĐÂY LÀ ĐOẠN CODE MỚI THÊM VÀO ĐỂ SỬA LỖI KEY CỦA VIEW
        // ====================================================================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình Khóa chính gộp (Composite Key) để EF Core không báo lỗi
            modelBuilder.Entity<vw_DiemTrungBinhMon>()
                .HasKey(v => new { v.HocSinhID, v.MonHocID, v.HocKyID, v.NamHocID });

            // Báo cho EF Core biết đây là View, không phải Bảng (Table) thông thường
            modelBuilder.Entity<vw_DiemTrungBinhMon>()
                .ToView("vw_DiemTrungBinhMon");
        }
    }
}