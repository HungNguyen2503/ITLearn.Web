// Trong thư mục Models/BAILAM.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class BaiLam
{
    [Key]
    public int MaBaiLam { get; set; }
    public int SoCauDung { get; set; }
    public decimal Diem { get; set; }
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime ThoiGianKetThuc { get; set; }

    [ForeignKey("HocVien")]
    public int MaHocVien { get; set; }
    public virtual HocVien HocVien { get; set; }

    [ForeignKey("DeThi")]
    public int MaDeThi { get; set; }
    public virtual DeThi DeThi { get; set; }
}