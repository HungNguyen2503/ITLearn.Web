// Trong thư mục Models/CAUHOI_BAILAM.cs
public class CauHoi_BaiLam
{
    // Khóa chính phức hợp
    public int MaBaiLam { get; set; }
    public int MaCauHoi { get; set; }
    public char DapAnHVChon { get; set; } // Đáp án học viên chọn
    public virtual BaiLam BaiLam { get; set; }
    public virtual CauHoi CauHoi { get; set; }
}