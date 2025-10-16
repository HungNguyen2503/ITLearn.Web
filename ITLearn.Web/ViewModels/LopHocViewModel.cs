// File: ViewModels/LopHocViewModel.cs
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

public class LopHocViewModel
{
    public int MaLopHoc { get; set; }

    [Required(ErrorMessage = "Tên lớp học không được để trống")]
    public string TenLopHoc { get; set; }

    public string? MoTa { get; set; }

    [Required(ErrorMessage = "Trạng thái không được để trống")]
    public string TrangThai { get; set; }

    [Required(ErrorMessage = "Bạn phải chọn khóa học")]
    public int MaKhoaHoc { get; set; }

    [Required(ErrorMessage = "Bạn phải chọn giảng viên")]
    public int MaGiangVien { get; set; }

    // Dùng để hiển thị trong View
    public string? TenKhoaHoc { get; set; }
    public string? TenGiangVien { get; set; }

    // Dùng để đổ dữ liệu cho dropdown
    public IEnumerable<SelectListItem>? DanhSachKhoaHoc { get; set; }
    public IEnumerable<SelectListItem>? DanhSachGiangVien { get; set; }
}