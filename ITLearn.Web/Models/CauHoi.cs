// Trong thư mục Models/CAUHOI.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class CauHoi
{
    [Key]
    public int MaCauHoi { get; set; }
    public string NoiDungCauHoi { get; set; }
    public string DapAnA { get; set; }
    public string DapAnB { get; set; }
    public string DapAnC { get; set; }
    public string DapAnD { get; set; }
    public char DapAnDung { get; set; }
    public string DoKho { get; set; }

    [ForeignKey("Chuong")]
    public int MaChuong { get; set; }
    public virtual Chuong Chuong { get; set; }
}