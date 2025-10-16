// File: ViewModels/GiangVienCreateViewModel.cs
using System.ComponentModel.DataAnnotations;

public class GiangVienCreateViewModel
{
    [Required(ErrorMessage = "Họ tên không được để trống")]
    public string HoTen { get; set; }

    [Required(ErrorMessage = "Email không được để trống")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Số điện thoại không được để trống")]
    public string SoDienThoai { get; set; }

    [Required(ErrorMessage = "Địa chỉ không được để trống")]
    public string DiaChi { get; set; }

    [Required(ErrorMessage = "Chuyên môn không được để trống")]
    public string ChuyenMon { get; set; }

    // --- Thông tin cho bảng TaiKhoan ---
    [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
    public string TenDangNhap { get; set; }

    [Required(ErrorMessage = "Mật khẩu không được để trống")]
    [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
    public string MatKhau { get; set; }
}