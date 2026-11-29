// IYapayZekaServisi.cs
namespace BiletSatis.Business;

public record AramaIstegi(string? Kalkis, string? Varis, DateTime? Tarih, string? Siralama);

public interface IYapayZekaServisi
{
    Task<AramaIstegi> DogalDildenAramaAsync(string metin, IEnumerable<string> sehirler);
}