// Trong thư mục Models/BAIGIANG.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class BaiGiang
{
    [Key]
    public int MaBaiGiang { get; set; }
    public string TenBaiGiang { get; set; }
    public string? NoiDung { get; set; }

    [ForeignKey("Chuong")]
    public int MaChuong { get; set; }
    public virtual Chuong Chuong { get; set; }
}