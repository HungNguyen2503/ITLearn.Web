// Trong thư mục Models/BAITAPNOP.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class BaiTapNop
{
    [Key]
    public int MaBaiTapNop { get; set; }
    public string? FileNop { get; set; }
    public DateTime NgayNop { get; set; }
    public int LanNop { get; set; }
    public decimal? Diem { get; set; }
    public string? NhanXet { get; set; }
    public DateTime? NgayCham { get; set; }
    public string TrangThai { get; set; }

    [ForeignKey("BaiTap")]
    public int MaBaiTap { get; set; }
    public virtual BaiTap BaiTap { get; set; }

    [ForeignKey("HocVien")]
    public int MaHocVien { get; set; }
    public virtual HocVien HocVien { get; set; }
}