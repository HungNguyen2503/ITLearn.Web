// Trong thư mục Models/DETHI.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class DeThi
{
    [Key]
    public int MaDeThi { get; set; }
    public int SoCauHoi { get; set; }
    public string? DoKho { get; set; }

    [ForeignKey("KyThi")]
    public int MaKyThi { get; set; }
    public virtual KyThi KyThi { get; set; }
}