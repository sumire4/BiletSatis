// FiyatHesaplayicilar.cs  (Strateji deseni: arayüz + soyut sınıf + alt sınıflar)
using BiletSatis.Data.Entities;

namespace BiletSatis.Business;

public interface IFiyatHesaplayici
{
    string Ad { get; }
    decimal Hesapla(Sefer sefer);
}

public abstract class FiyatHesaplayiciBase : IFiyatHesaplayici
{
    public abstract string Ad { get; }
    protected abstract decimal IndirimOrani { get; }

    public decimal Hesapla(Sefer sefer)
    {
        decimal baz = sefer.TabanFiyat * (sefer.Otobus?.FiyatCarpani ?? 1m);
        return Math.Round(baz * (1 - IndirimOrani), 2);
    }
}

public class TamFiyat : FiyatHesaplayiciBase
{
    public override string Ad => "Tam";
    protected override decimal IndirimOrani => 0m;
}

public class OgrenciFiyat : FiyatHesaplayiciBase
{
    public override string Ad => "Öğrenci (%20)";
    protected override decimal IndirimOrani => 0.20m;
}

public class YasliFiyat : FiyatHesaplayiciBase
{
    public override string Ad => "65 yaş üstü (%30)";
    protected override decimal IndirimOrani => 0.30m;
}