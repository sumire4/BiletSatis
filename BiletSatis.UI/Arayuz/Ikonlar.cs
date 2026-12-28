using System.Text;
using DevExpress.Utils.Svg;

namespace BiletSatis.UI;

public enum Ikon { Yok, Ara, Ekle, Duzenle, Sil, Yenile, Bilet, Cikis, Onay, Takvim, YapayZeka, Otobus, Iptal, Ileri, Aktar }

/// <summary>Material Icons (Apache 2.0) vektör simgelerini istenen boyut ve renkte üretir.</summary>
public static class Ikonlar
{
    private static readonly Dictionary<Ikon, string> _yollar = new()
    {
        [Ikon.Ara] = "M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z",
        [Ikon.Ekle] = "M19 13h-6v6h-2v-6H5v-2h6V5h2v6h6v2z",
        [Ikon.Duzenle] = "M3 17.25V21h3.75L17.81 9.94l-3.75-3.75L3 17.25zM20.71 7.04c.39-.39.39-1.02 0-1.41l-2.34-2.34c-.39-.39-1.02-.39-1.41 0l-1.83 1.83 3.75 3.75 1.83-1.83z",
        [Ikon.Sil] = "M6 19c0 1.1.9 2 2 2h8c1.1 0 2-.9 2-2V7H6v12zM19 4h-3.5l-1-1h-5l-1 1H5v2h14V4z",
        [Ikon.Yenile] = "M17.65 6.35C16.2 4.9 14.21 4 12 4c-4.42 0-7.99 3.58-7.99 8s3.57 8 7.99 8c3.73 0 6.84-2.55 7.73-6h-2.08c-.82 2.33-3.04 4-5.65 4-3.31 0-6-2.69-6-6s2.69-6 6-6c1.66 0 3.14.69 4.22 1.78L13 11h7V4l-2.35 2.35z",
        [Ikon.Bilet] = "M22 10V6c0-1.11-.9-2-2-2H4c-1.1 0-1.99.89-1.99 2v4c1.1 0 1.99.9 1.99 2s-.89 2-2 2v4c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2v-4c-1.1 0-2-.9-2-2s.9-2 2-2zm-9 7.5h-2v-2h2v2zm0-4.5h-2v-2h2v2zm0-4.5h-2v-2h2v2z",
        [Ikon.Cikis] = "M17 7l-1.41 1.41L18.17 11H8v2h10.17l-2.58 2.58L17 17l5-5zM4 5h8V3H4c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h8v-2H4V5z",
        [Ikon.Onay] = "M9 16.17L4.83 12l-1.42 1.41L9 19 21 7l-1.41-1.41z",
        [Ikon.Takvim] = "M17 12h-5v5h5v-5zM16 1v2H8V1H6v2H5c-1.11 0-1.99.9-1.99 2L3 19c0 1.1.89 2 2 2h14c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2h-1V1h-2zm3 18H5V8h14v11z",
        [Ikon.YapayZeka] = "M19 9l1.25-2.75L23 5l-2.75-1.25L19 1l-1.25 2.75L15 5l2.75 1.25L19 9zm-7.5.5L9 4 6.5 9.5 1 12l5.5 2.5L9 20l2.5-5.5L17 12l-5.5-2.5zM19 15l-1.25 2.75L15 19l2.75 1.25L19 23l1.25-2.75L23 19l-2.75-1.25L19 15z",
        [Ikon.Otobus] = "M4 16c0 .88.39 1.67 1 2.22V20c0 .55.45 1 1 1h1c.55 0 1-.45 1-1v-1h8v1c0 .55.45 1 1 1h1c.55 0 1-.45 1-1v-1.78c.61-.55 1-1.34 1-2.22V6c0-3.5-3.58-4-8-4s-8 .5-8 4v10zm3.5 1c-.83 0-1.5-.67-1.5-1.5S6.67 14 7.5 14s1.5.67 1.5 1.5S8.33 17 7.5 17zm9 0c-.83 0-1.5-.67-1.5-1.5s.67-1.5 1.5-1.5 1.5.67 1.5 1.5-.67 1.5-1.5 1.5zm1.5-6H6V6h12v5z",
        [Ikon.Iptal] = "M12 2C6.47 2 2 6.47 2 12s4.47 10 10 10 10-4.47 10-10S17.53 2 12 2zm5 13.59L15.59 17 12 13.41 8.41 17 7 15.59 10.59 12 7 8.41 8.41 7 12 10.59 15.59 7 17 8.41 13.41 12 17 15.59z",
        [Ikon.Aktar] = "M19 9h-4V3H9v6H5l7 7 7-7zM5 18v2h14v-2H5z",
        [Ikon.Ileri] = "M12 4l-1.41 1.41L16.17 11H4v2h12.17l-5.58 5.59L12 20l8-8z"
    };

    private static readonly Dictionary<(Ikon, int, int), Image> _onbellek = new();

    public static Image? Al(Ikon ikon, int boyut, Color renk)
    {
        if (!_yollar.TryGetValue(ikon, out var yol)) return null;

        var anahtar = (ikon, boyut, renk.ToArgb());
        if (_onbellek.TryGetValue(anahtar, out var hazir)) return hazir;

        string svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\">" +
                     $"<path fill=\"#{renk.R:X2}{renk.G:X2}{renk.B:X2}\" d=\"{yol}\"/></svg>";
        using var akis = new MemoryStream(Encoding.UTF8.GetBytes(svg));
        var resim = SvgBitmap.Create(SvgImage.FromStream(akis)).Render(new Size(boyut, boyut), null);
        return _onbellek[anahtar] = resim;
    }
}
