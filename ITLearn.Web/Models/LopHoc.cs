// Trong thưmuc Models/LOPHOC.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class LopHoc
{
    [Key]
    public int MaLopHoc { get; set; }
    public string TenLopHoc { get; set; }
    public string? MoTa { get; set; }
    public string TrangThai { get; set; }

    [ForeignKey("KhoaHoc")]
    public int MaKhoaHoc { get; set; }
    public virtual KhoaHoc KhoaHoc { get; set; }

    [ForeignKey("GiangVien")]
    public int MaGiangVien { get; set; }
    public virtual GiangVien GiangVien { get; set; }
}