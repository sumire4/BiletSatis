using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BiletSatis.UI;

/// <summary>Düz renkli DevExpress paneli. Diğer Material panellerin temel sınıfı.</summary>
[ToolboxItem(true)]
public class RenkliPanel : PanelControl
{
    public RenkliPanel()
    {
        BorderStyle = BorderStyles.NoBorder;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
        Renk = Tema.Yuzey;
    }

    [Category("Material")]
    public Color Renk
    {
        get => Appearance.BackColor;
        set
        {
            Appearance.BackColor = value;
            Appearance.Options.UseBackColor = true;
            Invalidate();
        }
    }

    protected Color ArkaRenk => Parent?.BackColor ?? Tema.Zemin;

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Ciz(e.Graphics);
    }

    /// <summary>Alt sınıflar kendi görünümünü burada çizer.</summary>
    protected virtual void Ciz(Graphics g) => g.Clear(Renk);
}

/// <summary>Yuvarlak köşeli, hafif gölgeli Material kart.</summary>
[ToolboxItem(true)]
public class MateryalKart : RenkliPanel
{
    protected override void Ciz(Graphics g)
    {
        g.Clear(ArkaRenk);
        float yaricap = LogicalToDeviceUnits(12);
        int golge = LogicalToDeviceUnits(4);

        for (int i = golge; i > 0; i--)
        {
            using var golgeYolu = Tema.YuvarlakYol(
                new RectangleF(golge - i, golge - i + 1, Width - 2 * (golge - i) - 1, Height - 2 * (golge - i) - 2), yaricap);
            using var golgeFirca = new SolidBrush(Color.FromArgb(7, 20, 40, 60));
            g.FillPath(golgeFirca, golgeYolu);
        }

        using var yol = Tema.YuvarlakYol(
            new RectangleF(golge, golge - 1, Width - 2 * golge - 1, Height - 2 * golge - 1), yaricap);
        using var firca = new SolidBrush(Renk);
        g.FillPath(firca, yol);
    }
}

/// <summary>Sayfa üstündeki başlık şeridi: solda başlık ve açıklama, sağda görsel.</summary>
[ToolboxItem(true)]
public class SayfaBasligi : RenkliPanel
{
    private string _baslik = "";
    private string _aciklama = "";
    private Image? _gorsel;

    [Category("Material"), DefaultValue("")]
    public string Baslik { get => _baslik; set { _baslik = value; Invalidate(); } }

    [Category("Material"), DefaultValue("")]
    public string Aciklama { get => _aciklama; set { _aciklama = value; Invalidate(); } }

    [Category("Material"), DefaultValue(null)]
    public Image? Gorsel { get => _gorsel; set { _gorsel = value; Invalidate(); } }

    /// <summary>Metnin üstten uzaklığı; alt sınıf görseline göre değiştirebilir.</summary>
    protected virtual int MetinUst(int metinYuksekligi) => (Height - metinYuksekligi) / 2;

    protected override void Ciz(Graphics g)
    {
        g.Clear(ArkaRenk);
        var alan = new Rectangle(0, 0, Width - 1, Height - 1);
        using var yol = Tema.YuvarlakYol(alan, LogicalToDeviceUnits(12));
        ZeminCiz(g, yol, alan);

        var eski = g.Save();
        g.SetClip(yol);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        int metinSagi = _gorsel == null ? Width : GorselCiz(g, _gorsel);
        g.Restore(eski);

        MetinCiz(g, metinSagi);
    }

    protected virtual Color MetinRengi => Color.White;

    protected virtual void ZeminCiz(Graphics g, GraphicsPath yol, Rectangle alan)
    {
        using var firca = new LinearGradientBrush(alan, Tema.BirincilKoyu, Tema.Birincil, LinearGradientMode.Horizontal);
        g.FillPath(firca, yol);
    }

    /// <summary>Görseli çizer ve metnin geçmemesi gereken x konumunu döndürür.</summary>
    protected virtual int GorselCiz(Graphics g, Image gorsel)
    {
        int bosluk = LogicalToDeviceUnits(6);
        int h = Height - 2 * bosluk;
        int w = gorsel.Width * h / gorsel.Height;
        int x = Width - w - LogicalToDeviceUnits(20);
        g.DrawImage(gorsel, x, bosluk, w, h);
        return x;
    }

    private void MetinCiz(Graphics g, int sag)
    {
        using var buyuk = new Font("Segoe UI Semibold", 17F);
        using var kucuk = new Font("Segoe UI", 10F);
        const TextFormatFlags bicim = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

        int x = LogicalToDeviceUnits(22);
        int h1 = TextRenderer.MeasureText(g, "Ağ", buyuk).Height;
        int h2 = TextRenderer.MeasureText(g, "Ağ", kucuk).Height;
        int y = MetinUst(h1 + h2);
        int genislik = Math.Max(0, sag - x);
        TextRenderer.DrawText(g, _baslik, buyuk, new Rectangle(x, y, genislik, h1), MetinRengi, bicim);
        TextRenderer.DrawText(g, _aciklama, kucuk, new Rectangle(x + 2, y + h1, genislik, h2), MetinRengi, bicim);
    }
}

/// <summary>Ana sayfa başlığı: yolda giden otobüs, yol şeridi panel genişliğine uzar.</summary>
[ToolboxItem(true)]
public class YolBasligi : SayfaBasligi
{
    protected override Color MetinRengi => Tema.Metin;

    protected override int MetinUst(int metinYuksekligi) => LogicalToDeviceUnits(16);

    protected override void ZeminCiz(Graphics g, GraphicsPath yol, Rectangle alan)
    {
        using var firca = new LinearGradientBrush(alan, Color.FromArgb(214, 232, 241), Color.White, LinearGradientMode.Vertical);
        g.FillPath(firca, yol);
    }

    protected override int GorselCiz(Graphics g, Image gorsel)
    {
        int h = Height - LogicalToDeviceUnits(8);
        int w = gorsel.Width * h / gorsel.Height;
        int x = Width - w;
        int y = Height - h;

        // Görselin sol kenarındaki yolu tekrar ederek şeridi panelin soluna kadar uzat
        int parca = gorsel.Width * 174 / 2000; // bir yol çizgisi + boşluk
        int hedef = Math.Max(1, w * 174 / 2000);
        for (int sol = x - hedef; sol > -hedef; sol -= hedef)
            g.DrawImage(gorsel, new Rectangle(sol, y, hedef + 1, h), new Rectangle(0, 0, parca, gorsel.Height), GraphicsUnit.Pixel);

        g.DrawImage(gorsel, x, y, w, h);
        return x + w / 5;
    }
}
