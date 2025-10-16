// Trong thư mục Models/CHUONG.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Chuong
{
    [Key]
    public int MaChuong { get; set; }
    public string TenChuong { get; set; }

    [ForeignKey("LopHoc")]
    public int MaLopHoc { get; set; }
    public virtual LopHoc LopHoc { get; set; }

    public virtual ICollection<BaiGiang> BaiGiangs { get; set; } = new List<BaiGiang>();
}