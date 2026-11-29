// Personel.cs
namespace BiletSatis.Data.Entities;

public class Personel : Kisi
{
    public string KullaniciAdi { get; set; } = "";
    public string ParolaHash { get; set; } = "";
    public string Rol { get; set; } = "Gise"; // Gise veya Yonetici
}