// BaslangicVerisi.cs  (ilk çalıştırmada örnek veri)
using BiletSatis.Data;
using BiletSatis.Data.Entities;

namespace BiletSatis.Business;

public static class BaslangicVerisi
{
    public static void Yukle()
    {
        using var db = new BiletSatisContext();
        db.Database.EnsureCreated();

        if (!db.Personeller.Any())
            db.Personeller.Add(new Personel
            {
                Ad = "Sistem",
                Soyad = "Yöneticisi",
                KullaniciAdi = "admin",
                ParolaHash = AuthServisi.Hashle("admin123"), // sadece demo parolası
                Rol = "Yonetici"
            });

        if (!db.Otobusler.Any())
            db.Otobusler.AddRange(
                new StandartOtobus { Plaka = "06 ABC 123", FirmaId = 1 },
                new VipOtobus { Plaka = "34 XYZ 456", FirmaId = 1 });
        db.SaveChanges();

        if (!db.Seferler.Any())
        {
            var o = db.Otobusler.ToList();
            var yarin = DateTime.Today.AddDays(1);
            db.Seferler.AddRange(
                new Sefer { KalkisSehirId = 1, VarisSehirId = 2, KalkisZamani = yarin.AddHours(9), TabanFiyat = 650, OtobusId = o[0].Id },
                new Sefer { KalkisSehirId = 1, VarisSehirId = 2, KalkisZamani = yarin.AddHours(22), TabanFiyat = 700, OtobusId = o[1].Id },
                new Sefer { KalkisSehirId = 2, VarisSehirId = 3, KalkisZamani = yarin.AddHours(11), TabanFiyat = 600, OtobusId = o[0].Id });
            db.SaveChanges();
        }
    }
}