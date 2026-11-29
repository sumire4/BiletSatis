// Sefer.cs
namespace BiletSatis.Data.Entities;

public class Sefer
{
    public int Id { get; set; }
    public int KalkisSehirId { get; set; }
    public Sehir? KalkisSehir { get; set; }
    public int VarisSehirId { get; set; }
    public Sehir? VarisSehir { get; set; }
    public DateTime KalkisZamani { get; set; }
    public decimal TabanFiyat { get; set; }
    public int OtobusId { get; set; }
    public Otobus? Otobus { get; set; }
    public List<Bilet> Biletler { get; set; } = new();
}