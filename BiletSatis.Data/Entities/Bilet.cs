// Bilet.cs
namespace BiletSatis.Data.Entities;

public enum BiletDurumu { Satildi, Iptal }

public class Bilet
{
    public int Id { get; set; }
    public int SeferId { get; set; }
    public Sefer? Sefer { get; set; }
    public int YolcuId { get; set; }
    public Yolcu? Yolcu { get; set; }
    public int PersonelId { get; set; }
    public Personel? Personel { get; set; }
    public int KoltukNo { get; set; }
    public decimal Ucret { get; set; }
    public DateTime SatisTarihi { get; set; } = DateTime.Now;
    public BiletDurumu Durum { get; set; } = BiletDurumu.Satildi;
}