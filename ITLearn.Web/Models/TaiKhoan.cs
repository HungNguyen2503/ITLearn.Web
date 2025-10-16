// Trong thư mục Models/TAIKHOAN.cs
using System.ComponentModel.DataAnnotations;

public class TaiKhoan
{
    [Key]
    public int MaTaiKhoan { get; set; }
    public string TenDangNhap { get; set; }
    public string MatKhau { get; set; }
    public string VaiTro { get; set; }
    public bool TrangThai { get; set; }
}