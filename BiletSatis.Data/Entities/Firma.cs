// Firma.cs, Sehir.cs
namespace BiletSatis.Data.Entities;

public class Firma
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Telefon { get; set; } = "";
    public List<Otobus> Otobusler { get; set; } = new();
}

public class Sehir
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
}