// Trong thư mục Models/CAUHOI_DETHI.cs
public class CauHoi_DeThi
{
    // Khóa chính phức hợp
    public int MaDeThi { get; set; }
    public int MaCauHoi { get; set; }
    public virtual DeThi DeThi { get; set; }
    public virtual CauHoi CauHoi { get; set; }
}