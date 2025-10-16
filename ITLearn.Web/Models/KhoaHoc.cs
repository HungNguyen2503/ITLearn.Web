// Trong thư mục Models/KHOAHOC.cs
using System.ComponentModel.DataAnnotations;

public class KhoaHoc
{
    [Key]
    public int MaKhoaHoc { get; set; }
    public string TenKhoaHoc { get; set; }
    public string? MoTa { get; set; } // Dấu ? cho phép giá trị null, tương ứng với thiết kế
    public DateTime? ThoiGianBatDau { get; set; }
    public DateTime? ThoiGianKetThuc { get; set; }
}