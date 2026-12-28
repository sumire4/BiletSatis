using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace BiletSatis.UI;

/// <summary>Uygulamanın tüm renk, yazı tipi ve ortak görünüm ayarları. Renk değiştirmek için yalnızca burası düzenlenir.</summary>
public static class Tema
{
    public static readonly Color Birincil = Color.FromArgb(211, 47, 47);
    public static readonly Color BirincilKoyu = Color.FromArgb(160, 24, 32);
    public static readonly Color BirincilAcik = Color.FromArgb(253, 236, 236);
    public static readonly Color Lacivert = Color.FromArgb(31, 45, 58);
    public static readonly Color LacivertAcik = Color.FromArgb(49, 67, 84);
    public static readonly Color Zemin = Color.FromArgb(241, 244, 247);
    public static readonly Color Yuzey = Color.White;
    public static readonly Color Cizgi = Color.FromArgb(207, 216, 222);
    public static readonly Color Metin = Color.FromArgb(33, 43, 54);
    public static readonly Color MetinSoluk = Color.FromArgb(96, 112, 125);
    public static readonly Color Basari = Color.FromArgb(46, 125, 50);

    /// <summary>Program açılırken bir kez çağrılır.</summary>
    public static void Uygula()
    {
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10F);
        WindowsFormsSettings.DefaultMenuFont = new Font("Segoe UI", 10F);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        WindowsFormsSettings.TrackWindowsAccentColor = DevExpress.Utils.DefaultBoolean.False;
        WindowsFormsSettings.SetAccentColor(Birincil);
    }

    /// <summary>Formun simgesini ve zemin rengini ayarlar.</summary>
    public static void FormuHazirla(XtraForm form)
    {
        form.Appearance.BackColor = Zemin;
        form.Appearance.Options.UseBackColor = true;
        form.IconOptions.Image = Ikonlar.Al(Ikon.Otobus, 32, Birincil);
    }

    /// <summary>Tüm listeler aynı görünsün diye ortak tablo ayarları.</summary>
    public static void TabloyuHazirla(GridView view, string bosMesaj)
    {
        view.OptionsBehavior.Editable = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.FocusRectStyle = DrawFocusRectStyle.None;
        view.RowHeight = 38;
        view.ColumnPanelRowHeight = 40;

        view.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9.75F);
        view.Appearance.HeaderPanel.ForeColor = MetinSoluk;
        view.Appearance.HeaderPanel.Options.UseFont = true;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;

        foreach (var satir in new[] { view.Appearance.FocusedRow, view.Appearance.HideSelectionRow })
        {
            satir.BackColor = BirincilAcik;
            satir.ForeColor = Metin;
            satir.Options.UseBackColor = true;
            satir.Options.UseForeColor = true;
        }

        view.CustomDrawEmptyForeground += (s, e) =>
        {
            TextRenderer.DrawText(e.Graphics, bosMesaj, new Font("Segoe UI", 11F), e.Bounds, MetinSoluk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        };
    }

    /// <summary>Sayı sütunlarının başlığını değerler gibi sağa hizalar.</summary>
    public static void BasligiSagaYasla(GridView view, params string[] alanlar)
    {
        foreach (string alan in alanlar)
        {
            var baslik = view.Columns[alan].AppearanceHeader;
            baslik.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            baslik.Options.UseTextOptions = true;
        }
    }

    /// <summary>Köşeleri yuvarlatılmış dikdörtgen yolu üretir.</summary>
    public static GraphicsPath YuvarlakYol(RectangleF r, float yaricap)
    {
        float cap = Math.Max(1, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
