using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyDiemTHPT.Migrations
{
    /// <inheritdoc />
    public partial class TaoCSDL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GiaoViens",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaGiaoVien = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SDT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChuyenMon = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaoViens", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "HocKys",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenHocKy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HeSo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocKys", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "KhoiLops",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhoi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhoiLops", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "LoaiDiems",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HeSo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiDiems", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MonHocs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenMon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoTiet = table.Column<int>(type: "int", nullable: false),
                    HeSo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonHocs", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "NamHocs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNamHoc = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NamHocs", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoans",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDangNhap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MatKhau = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoaiTaiKhoan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoans", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "LopHocs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLop = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KhoiLopID = table.Column<int>(type: "int", nullable: false),
                    NamHocID = table.Column<int>(type: "int", nullable: false),
                    GiaoVienCN_ID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LopHocs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_LopHocs_GiaoViens_GiaoVienCN_ID",
                        column: x => x.GiaoVienCN_ID,
                        principalTable: "GiaoViens",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_LopHocs_KhoiLops_KhoiLopID",
                        column: x => x.KhoiLopID,
                        principalTable: "KhoiLops",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LopHocs_NamHocs_NamHocID",
                        column: x => x.NamHocID,
                        principalTable: "NamHocs",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LichSuHoatDongs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaiKhoanID = table.Column<int>(type: "int", nullable: false),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HanhDong = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoiTuong = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiDungChiTiet = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuHoatDongs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_LichSuHoatDongs_TaiKhoans_TaiKhoanID",
                        column: x => x.TaiKhoanID,
                        principalTable: "TaiKhoans",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HocSinhs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHocSinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GioiTinh = table.Column<bool>(type: "bit", nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LopHocID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocSinhs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_HocSinhs_LopHocs_LopHocID",
                        column: x => x.LopHocID,
                        principalTable: "LopHocs",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhanCongs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NamHocID = table.Column<int>(type: "int", nullable: false),
                    HocKyID = table.Column<int>(type: "int", nullable: false),
                    LopHocID = table.Column<int>(type: "int", nullable: false),
                    MonHocID = table.Column<int>(type: "int", nullable: false),
                    GiaoVienID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanCongs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PhanCongs_GiaoViens_GiaoVienID",
                        column: x => x.GiaoVienID,
                        principalTable: "GiaoViens",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PhanCongs_LopHocs_LopHocID",
                        column: x => x.LopHocID,
                        principalTable: "LopHocs",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PhanCongs_MonHocs_MonHocID",
                        column: x => x.MonHocID,
                        principalTable: "MonHocs",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ThoiKhoaBieus",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Thu = table.Column<int>(type: "int", nullable: false),
                    Tiet = table.Column<int>(type: "int", nullable: false),
                    NamHocID = table.Column<int>(type: "int", nullable: false),
                    HocKyID = table.Column<int>(type: "int", nullable: false),
                    LopHocID = table.Column<int>(type: "int", nullable: false),
                    MonHocID = table.Column<int>(type: "int", nullable: false),
                    GiaoVienID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThoiKhoaBieus", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ThoiKhoaBieus_GiaoViens_GiaoVienID",
                        column: x => x.GiaoVienID,
                        principalTable: "GiaoViens",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ThoiKhoaBieus_LopHocs_LopHocID",
                        column: x => x.LopHocID,
                        principalTable: "LopHocs",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ThoiKhoaBieus_MonHocs_MonHocID",
                        column: x => x.MonHocID,
                        principalTable: "MonHocs",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Diems",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GiaTri = table.Column<double>(type: "float", nullable: false),
                    HocSinhID = table.Column<int>(type: "int", nullable: false),
                    MonHocID = table.Column<int>(type: "int", nullable: false),
                    LoaiDiemID = table.Column<int>(type: "int", nullable: false),
                    HocKyID = table.Column<int>(type: "int", nullable: false),
                    NamHocID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diems", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Diems_HocSinhs_HocSinhID",
                        column: x => x.HocSinhID,
                        principalTable: "HocSinhs",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Diems_LoaiDiems_LoaiDiemID",
                        column: x => x.LoaiDiemID,
                        principalTable: "LoaiDiems",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Diems_MonHocs_MonHocID",
                        column: x => x.MonHocID,
                        principalTable: "MonHocs",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhuHuynhs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTenCha = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SDTCha = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HoTenMe = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SDTMe = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HocSinhID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhuHuynhs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PhuHuynhs_HocSinhs_HocSinhID",
                        column: x => x.HocSinhID,
                        principalTable: "HocSinhs",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Diems_HocSinhID",
                table: "Diems",
                column: "HocSinhID");

            migrationBuilder.CreateIndex(
                name: "IX_Diems_LoaiDiemID",
                table: "Diems",
                column: "LoaiDiemID");

            migrationBuilder.CreateIndex(
                name: "IX_Diems_MonHocID",
                table: "Diems",
                column: "MonHocID");

            migrationBuilder.CreateIndex(
                name: "IX_HocSinhs_LopHocID",
                table: "HocSinhs",
                column: "LopHocID");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuHoatDongs_TaiKhoanID",
                table: "LichSuHoatDongs",
                column: "TaiKhoanID");

            migrationBuilder.CreateIndex(
                name: "IX_LopHocs_GiaoVienCN_ID",
                table: "LopHocs",
                column: "GiaoVienCN_ID");

            migrationBuilder.CreateIndex(
                name: "IX_LopHocs_KhoiLopID",
                table: "LopHocs",
                column: "KhoiLopID");

            migrationBuilder.CreateIndex(
                name: "IX_LopHocs_NamHocID",
                table: "LopHocs",
                column: "NamHocID");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongs_GiaoVienID",
                table: "PhanCongs",
                column: "GiaoVienID");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongs_LopHocID",
                table: "PhanCongs",
                column: "LopHocID");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongs_MonHocID",
                table: "PhanCongs",
                column: "MonHocID");

            migrationBuilder.CreateIndex(
                name: "IX_PhuHuynhs_HocSinhID",
                table: "PhuHuynhs",
                column: "HocSinhID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThoiKhoaBieus_GiaoVienID",
                table: "ThoiKhoaBieus",
                column: "GiaoVienID");

            migrationBuilder.CreateIndex(
                name: "IX_ThoiKhoaBieus_LopHocID",
                table: "ThoiKhoaBieus",
                column: "LopHocID");

            migrationBuilder.CreateIndex(
                name: "IX_ThoiKhoaBieus_MonHocID",
                table: "ThoiKhoaBieus",
                column: "MonHocID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Diems");

            migrationBuilder.DropTable(
                name: "HocKys");

            migrationBuilder.DropTable(
                name: "LichSuHoatDongs");

            migrationBuilder.DropTable(
                name: "PhanCongs");

            migrationBuilder.DropTable(
                name: "PhuHuynhs");

            migrationBuilder.DropTable(
                name: "ThoiKhoaBieus");

            migrationBuilder.DropTable(
                name: "LoaiDiems");

            migrationBuilder.DropTable(
                name: "TaiKhoans");

            migrationBuilder.DropTable(
                name: "HocSinhs");

            migrationBuilder.DropTable(
                name: "MonHocs");

            migrationBuilder.DropTable(
                name: "LopHocs");

            migrationBuilder.DropTable(
                name: "GiaoViens");

            migrationBuilder.DropTable(
                name: "KhoiLops");

            migrationBuilder.DropTable(
                name: "NamHocs");
        }
    }
}
