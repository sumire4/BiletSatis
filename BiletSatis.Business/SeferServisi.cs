// SeferServisi.cs
using BiletSatis.Data.Entities;
using BiletSatis.Data.Repositories;

namespace BiletSatis.Business;

public class SeferServisi
{
    private readonly IRepository<Sefer> _seferler = new Repository<Sefer>();
    private readonly IRepository<Bilet> _biletler = new Repository<Bilet>();
    private readonly IRepository<Sehir> _sehirler = new Repository<Sehir>();

    public List<Sehir> Sehirler() => _sehirler.GetAll().OrderBy(s => s.Ad).ToList();

    public List<Sefer> Ara(int kalkisSehirId, int varisSehirId, DateTime tarih)
    {
        if (kalkisSehirId == varisSehirId)
            throw new ArgumentException("Kalkış ve varış şehri aynı olamaz.");

        return _seferler.GetAll(s => s.KalkisSehir, s => s.VarisSehir, s => s.Otobus)
            .Where(s => s.KalkisSehirId == kalkisSehirId
                     && s.VarisSehirId == varisSehirId
                     && s.KalkisZamani.Date == tarih.Date)
            .OrderBy(s => s.KalkisZamani)
            .ToList();
    }

    public HashSet<int> DoluKoltuklar(int seferId)
        => _biletler.GetAll()
            .Where(b => b.SeferId == seferId && b.Durum == BiletDurumu.Satildi)
            .Select(b => b.KoltukNo)
            .ToHashSet();

    public List<Sefer> Listele()
    => _seferler.GetAll(s => s.KalkisSehir, s => s.VarisSehir, s => s.Otobus)
        .OrderBy(s => s.KalkisZamani)
        .ToList();

    public List<Otobus> Otobusler() => new Repository<Otobus>().GetAll();

    public void Kaydet(Sefer sefer)
    {
        if (sefer.KalkisSehirId == sefer.VarisSehirId)
            throw new ArgumentException("Kalkış ve varış şehri aynı olamaz.");
        if (sefer.OtobusId == 0)
            throw new ArgumentException("Otobüs seçilmelidir.");
        if (sefer.TabanFiyat <= 0)
            throw new ArgumentException("Fiyat 0'dan büyük olmalıdır.");
        if (sefer.Id == 0 && sefer.KalkisZamani <= DateTime.Now)
            throw new ArgumentException("Yeni seferin kalkış zamanı gelecekte olmalıdır.");

        if (sefer.Id == 0) _seferler.Add(sefer);
        else _seferler.Update(sefer);
    }

    public void Sil(int seferId)
    {
        bool satisVar = _biletler.GetAll()
            .Any(b => b.SeferId == seferId && b.Durum == BiletDurumu.Satildi);
        if (satisVar)
            throw new InvalidOperationException("Bu sefere satılmış bilet var, silinemez.");

        var sefer = _seferler.GetById(seferId)
            ?? throw new InvalidOperationException("Sefer bulunamadı.");
        _seferler.Delete(sefer);
    }
}
