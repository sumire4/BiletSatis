using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.XtraEditors;

namespace BiletSatis.UI;

public enum ButonTuru { Birincil, Ikincil, Tehlike, Menu }

/// <summary>Material görünümlü DevExpress düğmesi. Türü ve simgesi tasarımcıdan seçilebilir.</summary>
[ToolboxItem(true)]
public class MateryalButon : SimpleButton
{
    private ButonTuru _tur = ButonTuru.Birincil;
    private Ikon _simge = Ikon.Yok;
    private bool _uzerinde;
    private bool _basili;

    public MateryalButon()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
    }

    [Category("Material"), DefaultValue(ButonTuru.Birincil)]
    public ButonTuru Tur { get => _tur; set { _tur = value; Invalidate(); } }

    [Category("Material"), DefaultValue(Ikon.Yok)]
    public Ikon Simge { get => _simge; set { _simge = value; Invalidate(); } }

    protected override void OnMouseEnter(EventArgs e) { _uzerinde = true; base.OnMouseEnter(e); Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { _uzerinde = _basili = false; base.OnMouseLeave(e); Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { _basili = true; base.OnMouseDown(e); Invalidate(); }
    protected override void OnMouseUp(MouseEventArgs e) { _basili = false; base.OnMouseUp(e); Invalidate(); }

    private (Color zemin, Color yazi, Color kenar) Renkler()
    {
        if (!Enabled) return (Color.FromArgb(224, 229, 233), Color.FromArgb(130, 144, 155), Color.Empty);

        bool vurgu = _uzerinde || _basili;
        return _tur switch
        {
            ButonTuru.Birincil => (_basili ? Tema.BirincilKoyu : _uzerinde ? Color.FromArgb(190, 36, 38) : Tema.Birincil, Color.White, Color.Empty),
            ButonTuru.Tehlike => (vurgu ? Tema.BirincilAcik : Tema.Yuzey, Tema.Birincil, Tema.Birincil),
            ButonTuru.Menu => (vurgu ? Tema.LacivertAcik : Tema.Lacivert, Color.White, Color.Empty),
            _ => (vurgu ? Tema.Zemin : Tema.Yuzey, Tema.Metin, Tema.Cizgi)
        };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Tema.Yuzey);

        var (zemin, yazi, kenar) = Renkler();
        using (var yol = Tema.YuvarlakYol(new RectangleF(1, 1, Width - 3, Height - 3), LogicalToDeviceUnits(8)))
        {
            using var firca = new SolidBrush(zemin);
            g.FillPath(firca, yol);
            if (Focused && Enabled) kenar = _tur is ButonTuru.Birincil ? Tema.Lacivert : _tur is ButonTuru.Menu ? Color.White : Tema.Metin;
            if (!kenar.IsEmpty)
            {
                using var kalem = new Pen(kenar, Focused ? 2 : 1);
                g.DrawPath(kalem, yol);
            }
        }

        using var font = new Font("Segoe UI Semibold", 10F);
        const TextFormatFlags bicim = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
        int ikonBoyu = LogicalToDeviceUnits(18);
        int ara = LogicalToDeviceUnits(8);
        int ikonYeri = _simge == Ikon.Yok ? 0 : ikonBoyu + ara;
        int metinEni = Math.Min(TextRenderer.MeasureText(g, Text, font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width + 2, Width - ikonYeri - 2 * ara);

        // Menü düğmeleri sola, diğerleri ortaya hizalanır
        int x = _tur == ButonTuru.Menu ? LogicalToDeviceUnits(14) : (Width - ikonYeri - metinEni) / 2;
        if (Ikonlar.Al(_simge, ikonBoyu, yazi) is { } resim)
            g.DrawImage(resim, x, (Height - ikonBoyu) / 2, ikonBoyu, ikonBoyu);
        TextRenderer.DrawText(g, Text, font, new Rectangle(x + ikonYeri, 0, metinEni, Height - 1), yazi, bicim);
    }
}
