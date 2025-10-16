// Trong thư mục Models/KYTHI.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class KyThi
{
    [Key]
    public int MaKyThi { get; set; }
    public string TenKyThi { get; set; }
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }
    public int ThoiGianLamBai { get; set; } // tính bằng phút

    [ForeignKey("LopHoc")]
    public int MaLopHoc { get; set; }
    public virtual LopHoc LopHoc { get; set; }
}