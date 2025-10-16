// Trong thư mục Models/MUCCON.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class MucCon
{
    [Key]
    public int MaMuc { get; set; }
    public string TenMuc { get; set; }
    public string? NoiDung { get; set; }

    [ForeignKey("BaiGiang")]
    public int MaBaiGiang { get; set; }
    public virtual BaiGiang BaiGiang { get; set; }
}