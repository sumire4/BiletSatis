// AuthServisi.cs
using System.Security.Cryptography;
using BiletSatis.Data.Entities;
using BiletSatis.Data.Repositories;

namespace BiletSatis.Business;

public class AuthServisi
{
    private readonly IRepository<Personel> _personeller = new Repository<Personel>();

    public Personel? Giris(string kullaniciAdi, string parola)
    {
        var p = _personeller.GetAll().FirstOrDefault(x => x.KullaniciAdi == kullaniciAdi);
        return p != null && Dogrula(parola, p.ParolaHash) ? p : null;
    }

    public static string Hashle(string parola)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(parola, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
    }

    private static bool Dogrula(string parola, string saklanan)
    {
        var parca = saklanan.Split(':');
        if (parca.Length != 2) return false;
        var salt = Convert.FromBase64String(parca[0]);
        var beklenen = Convert.FromBase64String(parca[1]);
        var hash = Rfc2898DeriveBytes.Pbkdf2(parola, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(hash, beklenen);
    }
}