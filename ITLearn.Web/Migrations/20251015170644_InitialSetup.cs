using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITLearn.Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KhoaHocs",
                columns: table => new
                {
                    MaKhoaHoc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhoaHoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThoiGianBatDau = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThoiGianKetThuc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhoaHocs", x => x.MaKhoaHoc);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoans",
                columns: table => new
                {
                    MaTaiKhoan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDangNhap = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoans", x => x.MaTaiKhoan);
                });

            migrationBuilder.CreateTable(
                name: "GiangViens",
                columns: table => new
                {
                    MaGiangVien = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChuyenMon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaTaiKhoan = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiangViens", x => x.MaGiangVien);
                    table.ForeignKey(
                        name: "FK_GiangViens_TaiKhoans_MaTaiKhoan",
                        column: x => x.MaTaiKhoan,
                        principalTable: "TaiKhoans",
                        principalColumn: "MaTaiKhoan",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HocViens",
                columns: table => new
                {
                    MaHocVien = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaTaiKhoan = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocViens", x => x.MaHocVien);
                    table.ForeignKey(
                        name: "FK_HocViens_TaiKhoans_MaTaiKhoan",
                        column: x => x.MaTaiKhoan,
                        principalTable: "TaiKhoans",
                        principalColumn: "MaTaiKhoan",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LopHocs",
                columns: table => new
                {
                    MaLopHoc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLopHoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaKhoaHoc = table.Column<int>(type: "int", nullable: false),
                    MaGiangVien = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LopHocs", x => x.MaLopHoc);
                    table.ForeignKey(
                        name: "FK_LopHocs_GiangViens_MaGiangVien",
                        column: x => x.MaGiangVien,
                        principalTable: "GiangViens",
                        principalColumn: "MaGiangVien",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LopHocs_KhoaHocs_MaKhoaHoc",
                        column: x => x.MaKhoaHoc,
                        principalTable: "KhoaHocs",
                        principalColumn: "MaKhoaHoc",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Chuongs",
                columns: table => new
                {
                    MaChuong = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenChuong = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaLopHoc = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chuongs", x => x.MaChuong);
                    table.ForeignKey(
                        name: "FK_Chuongs_LopHocs_MaLopHoc",
                        column: x => x.MaLopHoc,
                        principalTable: "LopHocs",
                        principalColumn: "MaLopHoc",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HocVien_LopHocs",
                columns: table => new
                {
                    MaHocVien = table.Column<int>(type: "int", nullable: false),
                    MaLopHoc = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocVien_LopHocs", x => new { x.MaHocVien, x.MaLopHoc });
                    table.ForeignKey(
                        name: "FK_HocVien_LopHocs_HocViens_MaHocVien",
                        column: x => x.MaHocVien,
                        principalTable: "HocViens",
                        principalColumn: "MaHocVien",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HocVien_LopHocs_LopHocs_MaLopHoc",
                        column: x => x.MaLopHoc,
                        principalTable: "LopHocs",
                        principalColumn: "MaLopHoc",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KyThis",
                columns: table => new
                {
                    MaKyThi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKyThi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThoiGianBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianKetThuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianLamBai = table.Column<int>(type: "int", nullable: false),
                    MaLopHoc = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KyThis", x => x.MaKyThi);
                    table.ForeignKey(
                        name: "FK_KyThis_LopHocs_MaLopHoc",
                        column: x => x.MaLopHoc,
                        principalTable: "LopHocs",
                        principalColumn: "MaLopHoc",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BaiGiangs",
                columns: table => new
                {
                    MaBaiGiang = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenBaiGiang = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaChuong = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaiGiangs", x => x.MaBaiGiang);
                    table.ForeignKey(
                        name: "FK_BaiGiangs_Chuongs_MaChuong",
                        column: x => x.MaChuong,
                        principalTable: "Chuongs",
                        principalColumn: "MaChuong",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CauHois",
                columns: table => new
                {
                    MaCauHoi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoiDungCauHoi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DapAnA = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DapAnB = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DapAnC = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DapAnD = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DapAnDung = table.Column<string>(type: "nvarchar(1)", nullable: false),
                    DoKho = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaChuong = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CauHois", x => x.MaCauHoi);
                    table.ForeignKey(
                        name: "FK_CauHois_Chuongs_MaChuong",
                        column: x => x.MaChuong,
                        principalTable: "Chuongs",
                        principalColumn: "MaChuong",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DanhSachThis",
                columns: table => new
                {
                    MaKyThi = table.Column<int>(type: "int", nullable: false),
                    MaHocVien = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhSachThis", x => new { x.MaKyThi, x.MaHocVien });
                    table.ForeignKey(
                        name: "FK_DanhSachThis_HocViens_MaHocVien",
                        column: x => x.MaHocVien,
                        principalTable: "HocViens",
                        principalColumn: "MaHocVien",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhSachThis_KyThis_MaKyThi",
                        column: x => x.MaKyThi,
                        principalTable: "KyThis",
                        principalColumn: "MaKyThi",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeThis",
                columns: table => new
                {
                    MaDeThi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoCauHoi = table.Column<int>(type: "int", nullable: false),
                    DoKho = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaKyThi = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeThis", x => x.MaDeThi);
                    table.ForeignKey(
                        name: "FK_DeThis_KyThis_MaKyThi",
                        column: x => x.MaKyThi,
                        principalTable: "KyThis",
                        principalColumn: "MaKyThi",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BaiTaps",
                columns: table => new
                {
                    MaBaiTap = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenBaiTap = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileDinhKem = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HanNop = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MaBaiGiang = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaiTaps", x => x.MaBaiTap);
                    table.ForeignKey(
                        name: "FK_BaiTaps_BaiGiangs_MaBaiGiang",
                        column: x => x.MaBaiGiang,
                        principalTable: "BaiGiangs",
                        principalColumn: "MaBaiGiang",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MucCons",
                columns: table => new
                {
                    MaMuc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenMuc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaBaiGiang = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MucCons", x => x.MaMuc);
                    table.ForeignKey(
                        name: "FK_MucCons_BaiGiangs_MaBaiGiang",
                        column: x => x.MaBaiGiang,
                        principalTable: "BaiGiangs",
                        principalColumn: "MaBaiGiang",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BaiLams",
                columns: table => new
                {
                    MaBaiLam = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoCauDung = table.Column<int>(type: "int", nullable: false),
                    Diem = table.Column<decimal>(type: "decimal(4,2)", nullable: false),
                    ThoiGianBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianKetThuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaHocVien = table.Column<int>(type: "int", nullable: false),
                    MaDeThi = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaiLams", x => x.MaBaiLam);
                    table.ForeignKey(
                        name: "FK_BaiLams_DeThis_MaDeThi",
                        column: x => x.MaDeThi,
                        principalTable: "DeThis",
                        principalColumn: "MaDeThi",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BaiLams_HocViens_MaHocVien",
                        column: x => x.MaHocVien,
                        principalTable: "HocViens",
                        principalColumn: "MaHocVien",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CauHoi_DeThis",
                columns: table => new
                {
                    MaDeThi = table.Column<int>(type: "int", nullable: false),
                    MaCauHoi = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CauHoi_DeThis", x => new { x.MaDeThi, x.MaCauHoi });
                    table.ForeignKey(
                        name: "FK_CauHoi_DeThis_CauHois_MaCauHoi",
                        column: x => x.MaCauHoi,
                        principalTable: "CauHois",
                        principalColumn: "MaCauHoi",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CauHoi_DeThis_DeThis_MaDeThi",
                        column: x => x.MaDeThi,
                        principalTable: "DeThis",
                        principalColumn: "MaDeThi",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BaiTapNops",
                columns: table => new
                {
                    MaBaiTapNop = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileNop = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayNop = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LanNop = table.Column<int>(type: "int", nullable: false),
                    Diem = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    NhanXet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayCham = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaBaiTap = table.Column<int>(type: "int", nullable: false),
                    MaHocVien = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaiTapNops", x => x.MaBaiTapNop);
                    table.ForeignKey(
                        name: "FK_BaiTapNops_BaiTaps_MaBaiTap",
                        column: x => x.MaBaiTap,
                        principalTable: "BaiTaps",
                        principalColumn: "MaBaiTap",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BaiTapNops_HocViens_MaHocVien",
                        column: x => x.MaHocVien,
                        principalTable: "HocViens",
                        principalColumn: "MaHocVien",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaiLieus",
                columns: table => new
                {
                    MaTaiLieu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileTaiLieu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaMucCon = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiLieus", x => x.MaTaiLieu);
                    table.ForeignKey(
                        name: "FK_TaiLieus_MucCons_MaMucCon",
                        column: x => x.MaMucCon,
                        principalTable: "MucCons",
                        principalColumn: "MaMuc",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CauHoi_BaiLams",
                columns: table => new
                {
                    MaBaiLam = table.Column<int>(type: "int", nullable: false),
                    MaCauHoi = table.Column<int>(type: "int", nullable: false),
                    DapAnHVChon = table.Column<string>(type: "nvarchar(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CauHoi_BaiLams", x => new { x.MaBaiLam, x.MaCauHoi });
                    table.ForeignKey(
                        name: "FK_CauHoi_BaiLams_BaiLams_MaBaiLam",
                        column: x => x.MaBaiLam,
                        principalTable: "BaiLams",
                        principalColumn: "MaBaiLam",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CauHoi_BaiLams_CauHois_MaCauHoi",
                        column: x => x.MaCauHoi,
                        principalTable: "CauHois",
                        principalColumn: "MaCauHoi",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BaiGiangs_MaChuong",
                table: "BaiGiangs",
                column: "MaChuong");

            migrationBuilder.CreateIndex(
                name: "IX_BaiLams_MaDeThi",
                table: "BaiLams",
                column: "MaDeThi");

            migrationBuilder.CreateIndex(
                name: "IX_BaiLams_MaHocVien",
                table: "BaiLams",
                column: "MaHocVien");

            migrationBuilder.CreateIndex(
                name: "IX_BaiTapNops_MaBaiTap",
                table: "BaiTapNops",
                column: "MaBaiTap");

            migrationBuilder.CreateIndex(
                name: "IX_BaiTapNops_MaHocVien",
                table: "BaiTapNops",
                column: "MaHocVien");

            migrationBuilder.CreateIndex(
                name: "IX_BaiTaps_MaBaiGiang",
                table: "BaiTaps",
                column: "MaBaiGiang");

            migrationBuilder.CreateIndex(
                name: "IX_CauHoi_BaiLams_MaCauHoi",
                table: "CauHoi_BaiLams",
                column: "MaCauHoi");

            migrationBuilder.CreateIndex(
                name: "IX_CauHoi_DeThis_MaCauHoi",
                table: "CauHoi_DeThis",
                column: "MaCauHoi");

            migrationBuilder.CreateIndex(
                name: "IX_CauHois_MaChuong",
                table: "CauHois",
                column: "MaChuong");

            migrationBuilder.CreateIndex(
                name: "IX_Chuongs_MaLopHoc",
                table: "Chuongs",
                column: "MaLopHoc");

            migrationBuilder.CreateIndex(
                name: "IX_DanhSachThis_MaHocVien",
                table: "DanhSachThis",
                column: "MaHocVien");

            migrationBuilder.CreateIndex(
                name: "IX_DeThis_MaKyThi",
                table: "DeThis",
                column: "MaKyThi");

            migrationBuilder.CreateIndex(
                name: "IX_GiangViens_MaTaiKhoan",
                table: "GiangViens",
                column: "MaTaiKhoan");

            migrationBuilder.CreateIndex(
                name: "IX_HocVien_LopHocs_MaLopHoc",
                table: "HocVien_LopHocs",
                column: "MaLopHoc");

            migrationBuilder.CreateIndex(
                name: "IX_HocViens_MaTaiKhoan",
                table: "HocViens",
                column: "MaTaiKhoan");

            migrationBuilder.CreateIndex(
                name: "IX_KyThis_MaLopHoc",
                table: "KyThis",
                column: "MaLopHoc");

            migrationBuilder.CreateIndex(
                name: "IX_LopHocs_MaGiangVien",
                table: "LopHocs",
                column: "MaGiangVien");

            migrationBuilder.CreateIndex(
                name: "IX_LopHocs_MaKhoaHoc",
                table: "LopHocs",
                column: "MaKhoaHoc");

            migrationBuilder.CreateIndex(
                name: "IX_MucCons_MaBaiGiang",
                table: "MucCons",
                column: "MaBaiGiang");

            migrationBuilder.CreateIndex(
                name: "IX_TaiLieus_MaMucCon",
                table: "TaiLieus",
                column: "MaMucCon");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BaiTapNops");

            migrationBuilder.DropTable(
                name: "CauHoi_BaiLams");

            migrationBuilder.DropTable(
                name: "CauHoi_DeThis");

            migrationBuilder.DropTable(
                name: "DanhSachThis");

            migrationBuilder.DropTable(
                name: "HocVien_LopHocs");

            migrationBuilder.DropTable(
                name: "TaiLieus");

            migrationBuilder.DropTable(
                name: "BaiTaps");

            migrationBuilder.DropTable(
                name: "BaiLams");

            migrationBuilder.DropTable(
                name: "CauHois");

            migrationBuilder.DropTable(
                name: "MucCons");

            migrationBuilder.DropTable(
                name: "DeThis");

            migrationBuilder.DropTable(
                name: "HocViens");

            migrationBuilder.DropTable(
                name: "BaiGiangs");

            migrationBuilder.DropTable(
                name: "KyThis");

            migrationBuilder.DropTable(
                name: "Chuongs");

            migrationBuilder.DropTable(
                name: "LopHocs");

            migrationBuilder.DropTable(
                name: "GiangViens");

            migrationBuilder.DropTable(
                name: "KhoaHocs");

            migrationBuilder.DropTable(
                name: "TaiKhoans");
        }
    }
}
