// Otobus.cs  (soyut sınıf + iki alt sınıf: çok biçimlilik)
namespace BiletSatis.Data.Entities;



public abstract class Otobus
{
    public int Id { get; set; }
    public string Plaka { get; set; } = "";
    public int FirmaId { get; set; }
    public Firma? Firma { get; set; }

    public abstract int KoltukSayisi { get; }
    public abstract decimal FiyatCarpani { get; }
    public abstract string Tip { get; }

    public abstract int SiraKoltuk { get; }        // bir sıradaki koltuk sayısı
    public abstract int KoridorSonrasi { get; }    // koridor kaçıncı koltuktan sonra

}

public class StandartOtobus : Otobus
{
    public override int KoltukSayisi => 46;
    public override decimal FiyatCarpani => 1.0m;
    public override string Tip => "Standart (2+2)";
    public override int SiraKoltuk => 4;
    public override int KoridorSonrasi => 2;
}

public class VipOtobus : Otobus
{
    public override int KoltukSayisi => 30;
    public override decimal FiyatCarpani => 1.4m;
    public override string Tip => "VIP (1+2)";
    public override int SiraKoltuk => 3;
    public override int KoridorSonrasi => 1;
}