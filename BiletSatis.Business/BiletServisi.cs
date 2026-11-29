// BiletServisi.cs
using BiletSatis.Data.Entities;
using BiletSatis.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BiletSatis.Business;


public class BiletServisi
{
    private readonly IRepository<Sefer> _seferler = new Repository<Sefer>();
    private readonly IRepository<Bilet> _biletler = new Repository<Bilet>();
    private readonly IRepository<Yolcu> _yolcular = new Repository<Yolcu>();
    private readonly SeferServisi _seferServisi = new();

    public Bilet Sat(Sefer sefer, Yolcu yolcu, int koltukNo, int personelId, IFiyatHesaplayici fiyat)
    {
        var otobus = sefer.Otobus
            ?? throw new InvalidOperationException("Sefer için otobüs bilgisi yüklenmemiş.");

        if (koltukNo < 1 || koltukNo > otobus.KoltukSayisi)
            throw new ArgumentOutOfRangeException(nameof(koltukNo),
                $"Koltuk numarası 1 ile {otobus.KoltukSayisi} arasında olmalı.");

        if (_seferServisi.DoluKoltuklar(sefer.Id).Contains(koltukNo))
            throw new KoltukDoluException(koltukNo);

        // Aynı TC'li yolcu varsa onu kullan, yoksa yeni ekle
        var mevcut = _yolcular.GetAll().FirstOrDefault(y => y.TcNo == yolcu.TcNo);
        if (mevcut == null)
        {
            _yolcular.Add(yolcu);
            mevcut = yolcu;
        }

        var bilet = new Bilet
        {
            SeferId = sefer.Id,
            YolcuId = mevcut.Id,
            PersonelId = personelId,
            KoltukNo = koltukNo,
            Ucret = fiyat.Hesapla(sefer)
        };

        try
        {
            _biletler.Add(bilet);
        }
        catch (DbUpdateException)
        {
            // Aynı anda başka bir satış aynı koltuğu almışsa veritabanı indeksi yakalar
            throw new KoltukDoluException(koltukNo);
        }

        return bilet;
    }

    public List<Bilet> Listele()
    => _biletler.GetAll(b => b.Sefer, b => b.Yolcu, b => b.Personel)
        .OrderByDescending(b => b.SatisTarihi)
        .ToList();

    public void Iptal(int biletId)
    {
        var bilet = _biletler.GetById(biletId)
            ?? throw new InvalidOperationException("Bilet bulunamadı.");

        if (bilet.Durum == BiletDurumu.Iptal)
            throw new InvalidOperationException("Bu bilet zaten iptal edilmiş.");

        var sefer = _seferler.GetById(bilet.SeferId);
        if (sefer != null && sefer.KalkisZamani <= DateTime.Now)
            throw new InvalidOperationException("Kalkış zamanı geçmiş seferin bileti iptal edilemez.");

        bilet.Durum = BiletDurumu.Iptal;
        _biletler.Update(bilet);
    }
}