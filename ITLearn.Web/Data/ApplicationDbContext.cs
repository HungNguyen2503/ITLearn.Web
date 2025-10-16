// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<TaiKhoan> TaiKhoans { get; set; }
    public DbSet<GiangVien> GiangViens { get; set; }
    public DbSet<HocVien> HocViens { get; set; }
    public DbSet<KhoaHoc> KhoaHocs { get; set; }
    public DbSet<LopHoc> LopHocs { get; set; }
    public DbSet<Chuong> Chuongs { get; set; }
    public DbSet<BaiGiang> BaiGiangs { get; set; }
    public DbSet<MucCon> MucCons { get; set; }
    public DbSet<BaiTap> BaiTaps { get; set; }
    public DbSet<BaiTapNop> BaiTapNops { get; set; }
    public DbSet<KyThi> KyThis { get; set; }
    public DbSet<DeThi> DeThis { get; set; }
    public DbSet<CauHoi> CauHois { get; set; }
    public DbSet<BaiLam> BaiLams { get; set; }
    public DbSet<TaiLieu> TaiLieus { get; set; }
    public DbSet<HocVien_LopHoc> HocVien_LopHocs { get; set; }
    public DbSet<DanhSachThi> DanhSachThis { get; set; }
    public DbSet<CauHoi_DeThi> CauHoi_DeThis { get; set; }
    public DbSet<CauHoi_BaiLam> CauHoi_BaiLams { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // --- CẤU HÌNH CÁC MỐI QUAN HỆ ---

        // N-N: HocVien - LopHoc
        modelBuilder.Entity<HocVien_LopHoc>(entity =>
        {
            entity.HasKey(e => new { e.MaHocVien, e.MaLopHoc });
            entity.HasOne(e => e.HocVien).WithMany().HasForeignKey(e => e.MaHocVien).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.LopHoc).WithMany().HasForeignKey(e => e.MaLopHoc).OnDelete(DeleteBehavior.Cascade);
        });

        // N-N: KyThi - HocVien
        modelBuilder.Entity<DanhSachThi>(entity =>
        {
            entity.HasKey(e => new { e.MaKyThi, e.MaHocVien });
            entity.HasOne(e => e.KyThi).WithMany().HasForeignKey(e => e.MaKyThi).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.HocVien).WithMany().HasForeignKey(e => e.MaHocVien).OnDelete(DeleteBehavior.Cascade);
        });

        // N-N: DeThi - CauHoi
        modelBuilder.Entity<CauHoi_DeThi>(entity =>
        {
            entity.HasKey(e => new { e.MaDeThi, e.MaCauHoi });
            entity.HasOne(e => e.DeThi).WithMany().HasForeignKey(e => e.MaDeThi).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.CauHoi).WithMany().HasForeignKey(e => e.MaCauHoi).OnDelete(DeleteBehavior.Restrict);
        });

        // N-N: BaiLam - CauHoi
        modelBuilder.Entity<CauHoi_BaiLam>(entity =>
        {
            entity.HasKey(e => new { e.MaBaiLam, e.MaCauHoi });
            entity.HasOne(e => e.BaiLam).WithMany().HasForeignKey(e => e.MaBaiLam).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.CauHoi).WithMany().HasForeignKey(e => e.MaCauHoi).OnDelete(DeleteBehavior.Restrict);
        });

        // 1-N: GiangVien - LopHoc (không xóa dây chuyền)
        modelBuilder.Entity<LopHoc>()
            .HasOne(l => l.GiangVien)
            .WithMany()
            .HasForeignKey(l => l.MaGiangVien)
            .OnDelete(DeleteBehavior.Restrict);

        // --- CẤU HÌNH DECIMAL ---
        modelBuilder.Entity<BaiLam>().Property(p => p.Diem).HasColumnType("decimal(4, 2)");
        modelBuilder.Entity<BaiTapNop>().Property(p => p.Diem).HasColumnType("decimal(5, 2)");
    }
}
