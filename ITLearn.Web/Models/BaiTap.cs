// Trong thư mục Models/BAITAP.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class BaiTap
{
    [Key]
    public int MaBaiTap { get; set; }
    public string TenBaiTap { get; set; }
    public string? MoTa { get; set; }
    public string? FileDinhKem { get; set; }
    public DateTime? HanNop { get; set; }

    [ForeignKey("BaiGiang")]
    public int MaBaiGiang { get; set; }
    public virtual BaiGiang BaiGiang { get; set; }
}