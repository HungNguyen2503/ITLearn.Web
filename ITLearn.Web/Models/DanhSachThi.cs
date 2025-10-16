// Trong thư mục Models/DANHSACHTHI.cs
public class DanhSachThi
{
    // Khóa chính phức hợp
    public int MaKyThi { get; set; }
    public int MaHocVien { get; set; }
    public virtual KyThi KyThi { get; set; }
    public virtual HocVien HocVien { get; set; }
}