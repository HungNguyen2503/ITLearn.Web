using System.ComponentModel.DataAnnotations;

public class ThemChuongViewModel
{
    [Required(ErrorMessage = "Tên chương không được để trống")]
    public string TenChuong { get; set; }

    [Required]
    public int MaLopHoc { get; set; }
}