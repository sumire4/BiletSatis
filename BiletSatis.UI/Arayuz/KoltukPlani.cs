using System.ComponentModel;
using System.Drawing.Drawing2D;
using BiletSatis.Data.Entities;
using DevExpress.XtraEditors;

namespace BiletSatis.UI;

public enum KoltukDurumu { Bos, Secili, Dolu }

/// <summary>Krokideki tek bir koltuk.</summary>
[ToolboxItem(false)]
public class KoltukButonu : SimpleButton
{
    private KoltukDurumu _durum;
    private bool _uzerinde;

    public KoltukButonu(int no)
    {
        No = no;
        Text = no.ToString();
        AccessibleName = $"Koltuk {no}";
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
    }

    public int No { get; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public KoltukDurumu Durum
    {
        get => _durum;
        set { _durum = value; Enabled = value != KoltukDurumu.Dolu; Invalidate(); }
    }

    protected override void OnMouseEnter(EventArgs e) { _uzerinde = true; base.OnMouseEnter(e); Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { _uzerinde = false; base.OnMouseLeave(e); Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Tema.Yuzey);
        KoltukCiz(e.Graphics, new Rectangle(1, 1, Width - 3, Height - 3), _durum, _uzerinde || Focused);

        var yazi = _durum switch { KoltukDurumu.Secili => Color.White, KoltukDurumu.Dolu => Color.FromArgb(110, 124, 135), _ => Tema.Metin };
        using var font = new Font("Segoe UI Semibold", 9F);
        TextRenderer.DrawText(e.Graphics, Text, font, new Rectangle(0, 0, Width - Width / 5, Height), yazi,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

    /// <summary>Üstten görünüş: oturma yeri ve sağda sırtlık (otobüsün önü soldadır).</summary>
    public static void KoltukCiz(Graphics g, Rectangle r, KoltukDurumu durum, bool vurgulu)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var (dolgu, sirtlik, kenar) = durum switch
        {
            KoltukDurumu.Secili => (Tema.Basari, Color.FromArgb(27, 94, 32), Color.FromArgb(27, 94, 32)),
            KoltukDurumu.Dolu => (Color.FromArgb(214, 221, 226), Color.FromArgb(184, 195, 203), Color.FromArgb(184, 195, 203)),
            _ => (Color.White, Color.FromArgb(207, 216, 222), Color.FromArgb(144, 164, 174))
        };
        if (vurgulu && durum == KoltukDurumu.Bos) (dolgu, kenar) = (Color.FromArgb(232, 245, 233), Tema.Basari);

        using var yol = Tema.YuvarlakYol(r, r.Height / 5f);
        using var firca = new SolidBrush(dolgu);
        g.FillPath(firca, yol);

        int en = Math.Max(3, r.Width / 5);
        using var sirtYolu = Tema.YuvarlakYol(new RectangleF(r.Right - en, r.Y, en, r.Height), en / 2f);
        using var sirtFirca = new SolidBrush(sirtlik);
        g.FillPath(sirtFirca, sirtYolu);

        using var kalem = new Pen(kenar, vurgulu ? 2 : 1);
        g.DrawPath(kalem, yol);
    }
}

/// <summary>Otobüsün üstten görünüşü. Koltuk düzenini Otobus sınıfından (çok biçimlilik) alır.</summary>
[ToolboxItem(true)]
public class KoltukPlani : RenkliPanel
{
    private readonly Dictionary<int, KoltukButonu> _koltuklar = new();
    private Otobus? _otobus;
    private Rectangle _govde;

    [Browsable(false)]
    public int SecilenKoltuk { get; private set; }

    [Category("Material")]
    public event EventHandler? KoltukSecildi;

    public void Kur(Otobus otobus, ISet<int> dolu)
    {
        _otobus = otobus;
        SecilenKoltuk = 0;
        foreach (var eski in _koltuklar.Values) eski.Dispose();
        _koltuklar.Clear();

        for (int no = 1; no <= otobus.KoltukSayisi; no++)
        {
            var koltuk = new KoltukButonu(no) { Durum = dolu.Contains(no) ? KoltukDurumu.Dolu : KoltukDurumu.Bos };
            koltuk.Click += (s, e) => Sec(((KoltukButonu)s!).No);
            _koltuklar[no] = koltuk;
            Controls.Add(koltuk);
        }
        Yerlestir();
    }

    public void Sec(int no)
    {
        if (!_koltuklar.TryGetValue(no, out var yeni) || yeni.Durum == KoltukDurumu.Dolu) return;
        if (_koltuklar.TryGetValue(SecilenKoltuk, out var eski)) eski.Durum = KoltukDurumu.Bos;

        SecilenKoltuk = no;
        yeni.Durum = KoltukDurumu.Secili;
        KoltukSecildi?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Yerlestir();
    }

    private int AciklamaYuksekligi => LogicalToDeviceUnits(30);

    /// <summary>Koltukları panele sığacak en uygun boyutta yerleştirir.</summary>
    private void Yerlestir()
    {
        if (_otobus == null || Width < 50 || Height < 50) return;

        int siraSayisi = (_otobus.KoltukSayisi + _otobus.SiraKoltuk - 1) / _otobus.SiraKoltuk;
        // Ön kabin yaklaşık 2 sıra, koridor 0,7 koltuk yer kaplar
        float enAdim = (Width - 4) / (siraSayisi + 2.4f);
        float boyAdim = (Height - AciklamaYuksekligi - 4) / (_otobus.SiraKoltuk + 1.2f);
        int adim = (int)Math.Min(Math.Min(enAdim, boyAdim), LogicalToDeviceUnits(56));
        int boyut = adim - Math.Max(4, adim / 8);

        int w = (int)(adim * (siraSayisi + 2.3f));
        int h = (int)(adim * (_otobus.SiraKoltuk + 1.1f));
        _govde = new Rectangle((Width - w) / 2, (Height - AciklamaYuksekligi - h) / 2, w, h);

        SuspendLayout();
        foreach (var (no, koltuk) in _koltuklar)
        {
            int sira = (no - 1) / _otobus.SiraKoltuk;
            int kolon = (no - 1) % _otobus.SiraKoltuk;
            float koridor = kolon >= _otobus.KoridorSonrasi ? 0.7f : 0f;
            koltuk.SetBounds(
                _govde.X + (int)(adim * (2 + sira)),
                _govde.Y + (int)(adim * (0.24f + kolon + koridor)),
                boyut, boyut);
        }
        ResumeLayout();
        Invalidate();
    }

    protected override void Ciz(Graphics g)
    {
        base.Ciz(g);
        if (_otobus == null) return;

        // Gövde
        using (var yol = Tema.YuvarlakYol(_govde, LogicalToDeviceUnits(22)))
        using (var kalem = new Pen(Color.FromArgb(144, 164, 174), LogicalToDeviceUnits(2)))
            g.DrawPath(kalem, yol);

        // Ön cam ve direksiyon
        int u = _govde.Height / 10;
        using (var cam = new SolidBrush(Tema.LacivertAcik))
        using (var camYolu = Tema.YuvarlakYol(new RectangleF(_govde.X + u * 0.6f, _govde.Y + u * 1.5f, u * 0.7f, _govde.Height - u * 3f), u * 0.35f))
            g.FillPath(cam, camYolu);
        using (var kalem = new Pen(Tema.LacivertAcik, LogicalToDeviceUnits(3)))
        {
            float cap = u * 1.7f, dx = _govde.X + u * 1.9f, dy = _govde.Bottom - u * 3.3f;
            g.DrawEllipse(kalem, dx, dy, cap, cap);
            g.DrawLine(kalem, dx, dy + cap / 2, dx + cap, dy + cap / 2);
        }

        AciklamaCiz(g);
    }

    private void AciklamaCiz(Graphics g)
    {
        var ogeler = new[] { ("Boş", KoltukDurumu.Bos), ("Seçili", KoltukDurumu.Secili), ("Dolu", KoltukDurumu.Dolu) };
        using var font = new Font("Segoe UI", 9F);
        int kutu = LogicalToDeviceUnits(16), oge = LogicalToDeviceUnits(84);
        int x = (Width - oge * ogeler.Length) / 2, y = Height - kutu - LogicalToDeviceUnits(4);
        foreach (var (ad, durum) in ogeler)
        {
            KoltukButonu.KoltukCiz(g, new Rectangle(x, y, kutu, kutu), durum, false);
            TextRenderer.DrawText(g, ad, font, new Rectangle(x + kutu + 6, y - 4, oge - kutu, kutu + 8), Tema.MetinSoluk,
                TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            x += oge;
        }
    }
}
