using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyDiemTHPT.Migrations
{
    /// <inheritdoc />
    public partial class AddNgheNghiepPhuHuynh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Diems_HocSinhs_HocSinhID",
                table: "Diems");

            migrationBuilder.DropForeignKey(
                name: "FK_Diems_LoaiDiems_LoaiDiemID",
                table: "Diems");

            migrationBuilder.DropForeignKey(
                name: "FK_Diems_MonHocs_MonHocID",
                table: "Diems");

            migrationBuilder.DropForeignKey(
                name: "FK_HocSinhs_LopHocs_LopHocID",
                table: "HocSinhs");

            migrationBuilder.DropForeignKey(
                name: "FK_LichSuHoatDongs_TaiKhoans_TaiKhoanID",
                table: "LichSuHoatDongs");

            migrationBuilder.DropForeignKey(
                name: "FK_LopHocs_GiaoViens_GiaoVienCN_ID",
                table: "LopHocs");

            migrationBuilder.DropForeignKey(
                name: "FK_LopHocs_KhoiLops_KhoiLopID",
                table: "LopHocs");

            migrationBuilder.DropForeignKey(
                name: "FK_LopHocs_NamHocs_NamHocID",
                table: "LopHocs");

            migrationBuilder.DropForeignKey(
                name: "FK_PhanCongs_GiaoViens_GiaoVienID",
                table: "PhanCongs");

            migrationBuilder.DropForeignKey(
                name: "FK_PhanCongs_LopHocs_LopHocID",
                table: "PhanCongs");

            migrationBuilder.DropForeignKey(
                name: "FK_PhanCongs_MonHocs_MonHocID",
                table: "PhanCongs");

            migrationBuilder.DropForeignKey(
                name: "FK_PhuHuynhs_HocSinhs_HocSinhID",
                table: "PhuHuynhs");

            migrationBuilder.DropForeignKey(
                name: "FK_ThoiKhoaBieus_GiaoViens_GiaoVienID",
                table: "ThoiKhoaBieus");

            migrationBuilder.DropForeignKey(
                name: "FK_ThoiKhoaBieus_LopHocs_LopHocID",
                table: "ThoiKhoaBieus");

            migrationBuilder.DropForeignKey(
                name: "FK_ThoiKhoaBieus_MonHocs_MonHocID",
                table: "ThoiKhoaBieus");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ThoiKhoaBieus",
                table: "ThoiKhoaBieus");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TaiKhoans",
                table: "TaiKhoans");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PhuHuynhs",
                table: "PhuHuynhs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PhanCongs",
                table: "PhanCongs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NamHocs",
                table: "NamHocs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MonHocs",
                table: "MonHocs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LopHocs",
                table: "LopHocs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LoaiDiems",
                table: "LoaiDiems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LichSuHoatDongs",
                table: "LichSuHoatDongs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_KhoiLops",
                table: "KhoiLops");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HocSinhs",
                table: "HocSinhs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HocKys",
                table: "HocKys");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GiaoViens",
                table: "GiaoViens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Diems",
                table: "Diems");

            migrationBuilder.RenameTable(
                name: "ThoiKhoaBieus",
                newName: "ThoiKhoaBieu");

            migrationBuilder.RenameTable(
                name: "TaiKhoans",
                newName: "TaiKhoan");

            migrationBuilder.RenameTable(
                name: "PhuHuynhs",
                newName: "PhuHuynh");

            migrationBuilder.RenameTable(
                name: "PhanCongs",
                newName: "PhanCong");

            migrationBuilder.RenameTable(
                name: "NamHocs",
                newName: "NamHoc");

            migrationBuilder.RenameTable(
                name: "MonHocs",
                newName: "MonHoc");

            migrationBuilder.RenameTable(
                name: "LopHocs",
                newName: "LopHoc");

            migrationBuilder.RenameTable(
                name: "LoaiDiems",
                newName: "LoaiDiem");

            migrationBuilder.RenameTable(
                name: "LichSuHoatDongs",
                newName: "LichSuHoatDong");

            migrationBuilder.RenameTable(
                name: "KhoiLops",
                newName: "KhoiLop");

            migrationBuilder.RenameTable(
                name: "HocSinhs",
                newName: "HocSinh");

            migrationBuilder.RenameTable(
                name: "HocKys",
                newName: "HocKy");

            migrationBuilder.RenameTable(
                name: "GiaoViens",
                newName: "GiaoVien");

            migrationBuilder.RenameTable(
                name: "Diems",
                newName: "Diem");

            migrationBuilder.RenameIndex(
                name: "IX_ThoiKhoaBieus_MonHocID",
                table: "ThoiKhoaBieu",
                newName: "IX_ThoiKhoaBieu_MonHocID");

            migrationBuilder.RenameIndex(
                name: "IX_ThoiKhoaBieus_LopHocID",
                table: "ThoiKhoaBieu",
                newName: "IX_ThoiKhoaBieu_LopHocID");

            migrationBuilder.RenameIndex(
                name: "IX_ThoiKhoaBieus_GiaoVienID",
                table: "ThoiKhoaBieu",
                newName: "IX_ThoiKhoaBieu_GiaoVienID");

            migrationBuilder.RenameIndex(
                name: "IX_PhuHuynhs_HocSinhID",
                table: "PhuHuynh",
                newName: "IX_PhuHuynh_HocSinhID");

            migrationBuilder.RenameIndex(
                name: "IX_PhanCongs_MonHocID",
                table: "PhanCong",
                newName: "IX_PhanCong_MonHocID");

            migrationBuilder.RenameIndex(
                name: "IX_PhanCongs_LopHocID",
                table: "PhanCong",
                newName: "IX_PhanCong_LopHocID");

            migrationBuilder.RenameIndex(
                name: "IX_PhanCongs_GiaoVienID",
                table: "PhanCong",
                newName: "IX_PhanCong_GiaoVienID");

            migrationBuilder.RenameIndex(
                name: "IX_LopHocs_NamHocID",
                table: "LopHoc",
                newName: "IX_LopHoc_NamHocID");

            migrationBuilder.RenameIndex(
                name: "IX_LopHocs_KhoiLopID",
                table: "LopHoc",
                newName: "IX_LopHoc_KhoiLopID");

            migrationBuilder.RenameIndex(
                name: "IX_LopHocs_GiaoVienCN_ID",
                table: "LopHoc",
                newName: "IX_LopHoc_GiaoVienCN_ID");

            migrationBuilder.RenameIndex(
                name: "IX_LichSuHoatDongs_TaiKhoanID",
                table: "LichSuHoatDong",
                newName: "IX_LichSuHoatDong_TaiKhoanID");

            migrationBuilder.RenameIndex(
                name: "IX_HocSinhs_LopHocID",
                table: "HocSinh",
                newName: "IX_HocSinh_LopHocID");

            migrationBuilder.RenameIndex(
                name: "IX_Diems_MonHocID",
                table: "Diem",
                newName: "IX_Diem_MonHocID");

            migrationBuilder.RenameIndex(
                name: "IX_Diems_LoaiDiemID",
                table: "Diem",
                newName: "IX_Diem_LoaiDiemID");

            migrationBuilder.RenameIndex(
                name: "IX_Diems_HocSinhID",
                table: "Diem",
                newName: "IX_Diem_HocSinhID");

            migrationBuilder.AddColumn<string>(
                name: "NgheNghiepCha",
                table: "PhuHuynh",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NgheNghiepMe",
                table: "PhuHuynh",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ThoiKhoaBieu",
                table: "ThoiKhoaBieu",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TaiKhoan",
                table: "TaiKhoan",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PhuHuynh",
                table: "PhuHuynh",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PhanCong",
                table: "PhanCong",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NamHoc",
                table: "NamHoc",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MonHoc",
                table: "MonHoc",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LopHoc",
                table: "LopHoc",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LoaiDiem",
                table: "LoaiDiem",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LichSuHoatDong",
                table: "LichSuHoatDong",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_KhoiLop",
                table: "KhoiLop",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HocSinh",
                table: "HocSinh",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HocKy",
                table: "HocKy",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GiaoVien",
                table: "GiaoVien",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Diem",
                table: "Diem",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Diem_HocSinh_HocSinhID",
                table: "Diem",
                column: "HocSinhID",
                principalTable: "HocSinh",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Diem_LoaiDiem_LoaiDiemID",
                table: "Diem",
                column: "LoaiDiemID",
                principalTable: "LoaiDiem",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Diem_MonHoc_MonHocID",
                table: "Diem",
                column: "MonHocID",
                principalTable: "MonHoc",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_HocSinh_LopHoc_LopHocID",
                table: "HocSinh",
                column: "LopHocID",
                principalTable: "LopHoc",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuHoatDong_TaiKhoan_TaiKhoanID",
                table: "LichSuHoatDong",
                column: "TaiKhoanID",
                principalTable: "TaiKhoan",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LopHoc_GiaoVien_GiaoVienCN_ID",
                table: "LopHoc",
                column: "GiaoVienCN_ID",
                principalTable: "GiaoVien",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_LopHoc_KhoiLop_KhoiLopID",
                table: "LopHoc",
                column: "KhoiLopID",
                principalTable: "KhoiLop",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LopHoc_NamHoc_NamHocID",
                table: "LopHoc",
                column: "NamHocID",
                principalTable: "NamHoc",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCong_GiaoVien_GiaoVienID",
                table: "PhanCong",
                column: "GiaoVienID",
                principalTable: "GiaoVien",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCong_LopHoc_LopHocID",
                table: "PhanCong",
                column: "LopHocID",
                principalTable: "LopHoc",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCong_MonHoc_MonHocID",
                table: "PhanCong",
                column: "MonHocID",
                principalTable: "MonHoc",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhuHuynh_HocSinh_HocSinhID",
                table: "PhuHuynh",
                column: "HocSinhID",
                principalTable: "HocSinh",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ThoiKhoaBieu_GiaoVien_GiaoVienID",
                table: "ThoiKhoaBieu",
                column: "GiaoVienID",
                principalTable: "GiaoVien",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ThoiKhoaBieu_LopHoc_LopHocID",
                table: "ThoiKhoaBieu",
                column: "LopHocID",
                principalTable: "LopHoc",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ThoiKhoaBieu_MonHoc_MonHocID",
                table: "ThoiKhoaBieu",
                column: "MonHocID",
                principalTable: "MonHoc",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Diem_HocSinh_HocSinhID",
                table: "Diem");

            migrationBuilder.DropForeignKey(
                name: "FK_Diem_LoaiDiem_LoaiDiemID",
                table: "Diem");

            migrationBuilder.DropForeignKey(
                name: "FK_Diem_MonHoc_MonHocID",
                table: "Diem");

            migrationBuilder.DropForeignKey(
                name: "FK_HocSinh_LopHoc_LopHocID",
                table: "HocSinh");

            migrationBuilder.DropForeignKey(
                name: "FK_LichSuHoatDong_TaiKhoan_TaiKhoanID",
                table: "LichSuHoatDong");

            migrationBuilder.DropForeignKey(
                name: "FK_LopHoc_GiaoVien_GiaoVienCN_ID",
                table: "LopHoc");

            migrationBuilder.DropForeignKey(
                name: "FK_LopHoc_KhoiLop_KhoiLopID",
                table: "LopHoc");

            migrationBuilder.DropForeignKey(
                name: "FK_LopHoc_NamHoc_NamHocID",
                table: "LopHoc");

            migrationBuilder.DropForeignKey(
                name: "FK_PhanCong_GiaoVien_GiaoVienID",
                table: "PhanCong");

            migrationBuilder.DropForeignKey(
                name: "FK_PhanCong_LopHoc_LopHocID",
                table: "PhanCong");

            migrationBuilder.DropForeignKey(
                name: "FK_PhanCong_MonHoc_MonHocID",
                table: "PhanCong");

            migrationBuilder.DropForeignKey(
                name: "FK_PhuHuynh_HocSinh_HocSinhID",
                table: "PhuHuynh");

            migrationBuilder.DropForeignKey(
                name: "FK_ThoiKhoaBieu_GiaoVien_GiaoVienID",
                table: "ThoiKhoaBieu");

            migrationBuilder.DropForeignKey(
                name: "FK_ThoiKhoaBieu_LopHoc_LopHocID",
                table: "ThoiKhoaBieu");

            migrationBuilder.DropForeignKey(
                name: "FK_ThoiKhoaBieu_MonHoc_MonHocID",
                table: "ThoiKhoaBieu");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ThoiKhoaBieu",
                table: "ThoiKhoaBieu");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TaiKhoan",
                table: "TaiKhoan");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PhuHuynh",
                table: "PhuHuynh");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PhanCong",
                table: "PhanCong");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NamHoc",
                table: "NamHoc");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MonHoc",
                table: "MonHoc");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LopHoc",
                table: "LopHoc");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LoaiDiem",
                table: "LoaiDiem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LichSuHoatDong",
                table: "LichSuHoatDong");

            migrationBuilder.DropPrimaryKey(
                name: "PK_KhoiLop",
                table: "KhoiLop");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HocSinh",
                table: "HocSinh");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HocKy",
                table: "HocKy");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GiaoVien",
                table: "GiaoVien");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Diem",
                table: "Diem");

            migrationBuilder.DropColumn(
                name: "NgheNghiepCha",
                table: "PhuHuynh");

            migrationBuilder.DropColumn(
                name: "NgheNghiepMe",
                table: "PhuHuynh");

            migrationBuilder.RenameTable(
                name: "ThoiKhoaBieu",
                newName: "ThoiKhoaBieus");

            migrationBuilder.RenameTable(
                name: "TaiKhoan",
                newName: "TaiKhoans");

            migrationBuilder.RenameTable(
                name: "PhuHuynh",
                newName: "PhuHuynhs");

            migrationBuilder.RenameTable(
                name: "PhanCong",
                newName: "PhanCongs");

            migrationBuilder.RenameTable(
                name: "NamHoc",
                newName: "NamHocs");

            migrationBuilder.RenameTable(
                name: "MonHoc",
                newName: "MonHocs");

            migrationBuilder.RenameTable(
                name: "LopHoc",
                newName: "LopHocs");

            migrationBuilder.RenameTable(
                name: "LoaiDiem",
                newName: "LoaiDiems");

            migrationBuilder.RenameTable(
                name: "LichSuHoatDong",
                newName: "LichSuHoatDongs");

            migrationBuilder.RenameTable(
                name: "KhoiLop",
                newName: "KhoiLops");

            migrationBuilder.RenameTable(
                name: "HocSinh",
                newName: "HocSinhs");

            migrationBuilder.RenameTable(
                name: "HocKy",
                newName: "HocKys");

            migrationBuilder.RenameTable(
                name: "GiaoVien",
                newName: "GiaoViens");

            migrationBuilder.RenameTable(
                name: "Diem",
                newName: "Diems");

            migrationBuilder.RenameIndex(
                name: "IX_ThoiKhoaBieu_MonHocID",
                table: "ThoiKhoaBieus",
                newName: "IX_ThoiKhoaBieus_MonHocID");

            migrationBuilder.RenameIndex(
                name: "IX_ThoiKhoaBieu_LopHocID",
                table: "ThoiKhoaBieus",
                newName: "IX_ThoiKhoaBieus_LopHocID");

            migrationBuilder.RenameIndex(
                name: "IX_ThoiKhoaBieu_GiaoVienID",
                table: "ThoiKhoaBieus",
                newName: "IX_ThoiKhoaBieus_GiaoVienID");

            migrationBuilder.RenameIndex(
                name: "IX_PhuHuynh_HocSinhID",
                table: "PhuHuynhs",
                newName: "IX_PhuHuynhs_HocSinhID");

            migrationBuilder.RenameIndex(
                name: "IX_PhanCong_MonHocID",
                table: "PhanCongs",
                newName: "IX_PhanCongs_MonHocID");

            migrationBuilder.RenameIndex(
                name: "IX_PhanCong_LopHocID",
                table: "PhanCongs",
                newName: "IX_PhanCongs_LopHocID");

            migrationBuilder.RenameIndex(
                name: "IX_PhanCong_GiaoVienID",
                table: "PhanCongs",
                newName: "IX_PhanCongs_GiaoVienID");

            migrationBuilder.RenameIndex(
                name: "IX_LopHoc_NamHocID",
                table: "LopHocs",
                newName: "IX_LopHocs_NamHocID");

            migrationBuilder.RenameIndex(
                name: "IX_LopHoc_KhoiLopID",
                table: "LopHocs",
                newName: "IX_LopHocs_KhoiLopID");

            migrationBuilder.RenameIndex(
                name: "IX_LopHoc_GiaoVienCN_ID",
                table: "LopHocs",
                newName: "IX_LopHocs_GiaoVienCN_ID");

            migrationBuilder.RenameIndex(
                name: "IX_LichSuHoatDong_TaiKhoanID",
                table: "LichSuHoatDongs",
                newName: "IX_LichSuHoatDongs_TaiKhoanID");

            migrationBuilder.RenameIndex(
                name: "IX_HocSinh_LopHocID",
                table: "HocSinhs",
                newName: "IX_HocSinhs_LopHocID");

            migrationBuilder.RenameIndex(
                name: "IX_Diem_MonHocID",
                table: "Diems",
                newName: "IX_Diems_MonHocID");

            migrationBuilder.RenameIndex(
                name: "IX_Diem_LoaiDiemID",
                table: "Diems",
                newName: "IX_Diems_LoaiDiemID");

            migrationBuilder.RenameIndex(
                name: "IX_Diem_HocSinhID",
                table: "Diems",
                newName: "IX_Diems_HocSinhID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ThoiKhoaBieus",
                table: "ThoiKhoaBieus",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TaiKhoans",
                table: "TaiKhoans",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PhuHuynhs",
                table: "PhuHuynhs",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PhanCongs",
                table: "PhanCongs",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NamHocs",
                table: "NamHocs",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MonHocs",
                table: "MonHocs",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LopHocs",
                table: "LopHocs",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LoaiDiems",
                table: "LoaiDiems",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LichSuHoatDongs",
                table: "LichSuHoatDongs",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_KhoiLops",
                table: "KhoiLops",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HocSinhs",
                table: "HocSinhs",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HocKys",
                table: "HocKys",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GiaoViens",
                table: "GiaoViens",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Diems",
                table: "Diems",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Diems_HocSinhs_HocSinhID",
                table: "Diems",
                column: "HocSinhID",
                principalTable: "HocSinhs",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Diems_LoaiDiems_LoaiDiemID",
                table: "Diems",
                column: "LoaiDiemID",
                principalTable: "LoaiDiems",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Diems_MonHocs_MonHocID",
                table: "Diems",
                column: "MonHocID",
                principalTable: "MonHocs",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_HocSinhs_LopHocs_LopHocID",
                table: "HocSinhs",
                column: "LopHocID",
                principalTable: "LopHocs",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuHoatDongs_TaiKhoans_TaiKhoanID",
                table: "LichSuHoatDongs",
                column: "TaiKhoanID",
                principalTable: "TaiKhoans",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LopHocs_GiaoViens_GiaoVienCN_ID",
                table: "LopHocs",
                column: "GiaoVienCN_ID",
                principalTable: "GiaoViens",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_LopHocs_KhoiLops_KhoiLopID",
                table: "LopHocs",
                column: "KhoiLopID",
                principalTable: "KhoiLops",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LopHocs_NamHocs_NamHocID",
                table: "LopHocs",
                column: "NamHocID",
                principalTable: "NamHocs",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCongs_GiaoViens_GiaoVienID",
                table: "PhanCongs",
                column: "GiaoVienID",
                principalTable: "GiaoViens",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCongs_LopHocs_LopHocID",
                table: "PhanCongs",
                column: "LopHocID",
                principalTable: "LopHocs",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCongs_MonHocs_MonHocID",
                table: "PhanCongs",
                column: "MonHocID",
                principalTable: "MonHocs",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhuHuynhs_HocSinhs_HocSinhID",
                table: "PhuHuynhs",
                column: "HocSinhID",
                principalTable: "HocSinhs",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ThoiKhoaBieus_GiaoViens_GiaoVienID",
                table: "ThoiKhoaBieus",
                column: "GiaoVienID",
                principalTable: "GiaoViens",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ThoiKhoaBieus_LopHocs_LopHocID",
                table: "ThoiKhoaBieus",
                column: "LopHocID",
                principalTable: "LopHocs",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ThoiKhoaBieus_MonHocs_MonHocID",
                table: "ThoiKhoaBieus",
                column: "MonHocID",
                principalTable: "MonHocs",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
