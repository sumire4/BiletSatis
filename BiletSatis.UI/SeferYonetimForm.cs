using BiletSatis.Business;
using BiletSatis.Data.Entities;
using DevExpress.XtraEditors;

namespace BiletSatis.UI;

public record SeferKaydi(int Id, string Guzergah, DateTime Kalkis, string Otobus, decimal Fiyat);

public partial class SeferYonetimForm : XtraForm
{
    private readonly SeferServisi _servis = new();
    private List<Sefer> _seferler = new();

    public SeferYonetimForm()
    {
        InitializeComponent();
        Tema.FormuHazirla(this);
        GridKur();
        Listele();
    }

    private void GridKur()
    {
        Tema.TabloyuHazirla(gridView1, "Kayıtlı sefer yok. Yeni Sefer ile ekleyin.");

        gridView1.Columns.AddVisible(nameof(SeferKaydi.Guzergah), "Güzergah");

        var kalkis = gridView1.Columns.AddVisible(nameof(SeferKaydi.Kalkis), "Kalkış zamanı");
        kalkis.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        kalkis.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";

        gridView1.Columns.AddVisible(nameof(SeferKaydi.Otobus), "Otobüs");

        var fiyat = gridView1.Columns.AddVisible(nameof(SeferKaydi.Fiyat), "Taban fiyat (₺)");
        fiyat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        fiyat.DisplayFormat.FormatString = "n2";
        Tema.BasligiSagaYasla(gridView1, nameof(SeferKaydi.Fiyat));
    }

    private void Listele()
    {
        try
        {
            _seferler = _servis.Listele();
            gridControl1.DataSource = _seferler.Select(s => new SeferKaydi(
                s.Id,
                $"{s.KalkisSehir?.Ad} → {s.VarisSehir?.Ad}",
                s.KalkisZamani,
                $"{s.Otobus?.Plaka} ({s.Otobus?.Tip})",
                s.TabanFiyat)).ToList();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Seferler yüklenemedi: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private Sefer? SeciliSefer()
    {
        if (gridView1.GetFocusedRow() is not SeferKaydi secili)
        {
            XtraMessageBox.Show("Önce listeden bir sefer seçin.", "Sefer seçilmedi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }
        return _seferler.First(s => s.Id == secili.Id);
    }

    private void Duzenle(Sefer? sefer)
    {
        using var f = new SeferDuzenleForm(sefer);
        if (f.ShowDialog() == DialogResult.OK) Listele();
    }

    private void btnEkle_Click(object? sender, EventArgs e) => Duzenle(null);

    private void btnDuzenle_Click(object? sender, EventArgs e)
    {
        var sefer = SeciliSefer();
        if (sefer != null) Duzenle(sefer);
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        var sefer = SeciliSefer();
        if (sefer == null) return;

        var onay = XtraMessageBox.Show("Seçili sefer silinsin mi?", "Silme onayı",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay != DialogResult.Yes) return;

        try
        {
            _servis.Sil(sefer.Id);
            Listele();
        }
        catch (InvalidOperationException ex)
        {
            XtraMessageBox.Show(ex.Message, "Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Silme sırasında bir hata oluştu: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}