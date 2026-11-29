// Kisi.cs
namespace BiletSatis.Data.Entities;

public abstract class Kisi
{
    public int Id { get; set; }

    private string _ad = "";
    public string Ad
    {
        get => _ad;
        set => _ad = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Ad boş olamaz.")
            : value.Trim();
    }

    public string Soyad { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string AdSoyad => $"{Ad} {Soyad}";
}