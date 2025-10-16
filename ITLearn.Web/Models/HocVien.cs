// Trong thư mục Models/HOCVIEN.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class HocVien
{
    [Key]
    public int MaHocVien { get; set; }
    public string HoTen { get; set; }
    public string Email { get; set; }
    public string SoDienThoai { get; set; }
    public string DiaChi { get; set; }

    // Khóa ngoại
    [ForeignKey("TaiKhoan")]
    public int MaTaiKhoan { get; set; }
    public virtual TaiKhoan TaiKhoan { get; set; }
}