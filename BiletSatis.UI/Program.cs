using BiletSatis.Business;

namespace BiletSatis.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Tema.Uygula();
        BaslangicVerisi.Yukle();

        while (true)
        {
            using var giris = new GirisForm();
            if (giris.ShowDialog() != DialogResult.OK)
                break; // giriş penceresi kapatıldı, uygulamadan çık

            using var ana = new AnaForm(giris.GirisYapan!);
            Application.Run(ana);

            if (!ana.OturumKapatildi)
                break; // sağ üstteki X ile kapatıldı, uygulamadan çık
        }
    }
}