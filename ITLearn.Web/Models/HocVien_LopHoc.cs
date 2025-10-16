// Trong thư mục Models/HOCVIEN_LOPHOC.cs
public class HocVien_LopHoc
{
    // Khóa chính phức hợp
    public int MaHocVien { get; set; }
    public int MaLopHoc { get; set; }
    public virtual HocVien HocVien { get; set; }
    public virtual LopHoc LopHoc { get; set; }
}