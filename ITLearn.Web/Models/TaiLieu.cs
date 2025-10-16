// Trong thư mục Models/TAILIEU.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class TaiLieu
{
    [Key]
    public int MaTaiLieu { get; set; }
    public string FileTaiLieu { get; set; }

    [ForeignKey("MucCon")]
    public int MaMucCon { get; set; }
    public virtual MucCon MucCon { get; set; }
}