// File: ViewModels/HocVienEditViewModel.cs
using System.ComponentModel.DataAnnotations;

public class HocVienEditViewModel
{
    [Required]
    public int MaHocVien { get; set; }
    [Required]
    public int MaTaiKhoan { get; set; }
    [Required(ErrorMessage = "Họ tên không được để trống")]
    public string HoTen { get; set; }
    [Required(ErrorMessage = "Email không được để trống")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    public string Email { get; set; }
    [Required(ErrorMessage = "Số điện thoại không được để trống")]
    public string SoDienThoai { get; set; }
    [Required(ErrorMessage = "Địa chỉ không được để trống")]
    public string DiaChi { get; set; }
    public bool TrangThai { get; set; }
}