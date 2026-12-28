using BiletSatis.Business;
using BiletSatis.Data.Entities;
using DevExpress.XtraEditors;

namespace BiletSatis.UI;

public record BiletOzet(int Id, string Yolcu, string Guzergah, DateTime Kalkis,
                        int Koltuk, decimal Ucret, string Durum, string Personel);

public partial class BiletListeForm : XtraForm
{
    private readonly BiletServisi _biletServisi = new();
    private readonly SeferServisi _seferServisi = new();

    public BiletListeForm()
    {
        InitializeComponent();
        Tema.FormuHazirla(this);
        GridKur();
        Listele();
    }

    private void GridKur()
    {
        Tema.TabloyuHazirla(gridView1, "Henüz satılmış bilet yok.");

        gridView1.Columns.AddVisible(nameof(BiletOzet.Yolcu), "Yolcu");
        gridView1.Columns.AddVisible(nameof(BiletOzet.Guzergah), "Güzergah");

        var kalkis = gridView1.Columns.AddVisible(nameof(BiletOzet.Kalkis), "Kalkış zamanı");
        kalkis.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        kalkis.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";

        gridView1.Columns.AddVisible(nameof(BiletOzet.Koltuk), "Koltuk");

        var ucret = gridView1.Columns.AddVisible(nameof(BiletOzet.Ucret), "Ücret (₺)");
        ucret.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        ucret.DisplayFormat.FormatString = "n2";

        gridView1.Columns.AddVisible(nameof(BiletOzet.Durum), "Durum");
        gridView1.Columns.AddVisible(nameof(BiletOzet.Personel), "Satan personel");
        Tema.BasligiSagaYasla(gridView1, nameof(BiletOzet.Koltuk), nameof(BiletOzet.Ucret));

        // İçeriği kısa sütunlar daha dar olsun (oransal genişlik)
        gridView1.Columns[nameof(BiletOzet.Kalkis)].Width = 95;
        gridView1.Columns[nameof(BiletOzet.Guzergah)].Width = 95;
        gridView1.Columns[nameof(BiletOzet.Koltuk)].Width = 45;
        gridView1.Columns[nameof(BiletOzet.Ucret)].Width = 60;
        gridView1.Columns[nameof(BiletOzet.Durum)].Width = 50;

        // Satılan yeşil, iptal edilen kırmızı yazılsın
        gridView1.RowCellStyle += (s, e) =>
        {
            if (e.Column.FieldName == nameof(BiletOzet.Durum))
                e.Appearance.ForeColor = Equals(e.CellValue, "İptal") ? Tema.Birincil : Tema.Basari;
        };
    }

    private void Listele()
    {
        try
        {
            var sehirAd = _seferServisi.Sehirler().ToDictionary(s => s.Id, s => s.Ad);
            gridControl1.DataSource = _biletServisi.Listele().Select(b => new BiletOzet(
                b.Id,
                b.Yolcu?.AdSoyad ?? "-",
                $"{sehirAd.GetValueOrDefault(b.Sefer!.KalkisSehirId)} → {sehirAd.GetValueOrDefault(b.Sefer.VarisSehirId)}",
                b.Sefer.KalkisZamani,
                b.KoltukNo,
                b.Ucret,
                b.Durum == BiletDurumu.Iptal ? "İptal" : "Satıldı",
                b.Personel?.AdSoyad ?? "-")).ToList();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Biletler yüklenemedi: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnYenile_Click(object? sender, EventArgs e) => Listele();

    private void btnExcel_Click(object? sender, EventArgs e)
    {
        if (gridView1.RowCount == 0)
        {
            XtraMessageBox.Show("Aktarılacak bilet yok.", "Liste boş",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var pencere = new SaveFileDialog
        {
            Title = "Excel'e aktar",
            Filter = "Excel dosyası (*.xlsx)|*.xlsx",
            DefaultExt = "xlsx",
            FileName = $"Biletler_{DateTime.Now:yyyy-MM-dd}.xlsx"
        };
        if (pencere.ShowDialog(this) == DialogResult.OK)
            ExceleAktar(pencere.FileName);
    }

    /// <summary>Listeyi ekrandaki sıralama ve filtreyle Excel dosyasına yazar.</summary>
    private void ExceleAktar(string dosyaYolu)
    {
        try
        {
            gridView1.ExportToXlsx(dosyaYolu);
            XtraMessageBox.Show("Biletler aktarıldı:\n" + dosyaYolu, "Aktarma tamamlandı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            XtraMessageBox.Show("Dosya yazılamadı. Dosya Excel'de açıksa kapatıp tekrar deneyin.", "Aktarılamadı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Aktarma sırasında bir hata oluştu: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnIptal_Click(object? sender, EventArgs e)
    {
        if (gridView1.GetFocusedRow() is not BiletOzet secili)
        {
            XtraMessageBox.Show("Önce listeden bir bilet seçin.", "Bilet seçilmedi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (secili.Durum == "İptal")
        {
            XtraMessageBox.Show("Bu bilet zaten iptal edilmiş.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var onay = XtraMessageBox.Show(
            $"{secili.Yolcu} adlı yolcunun {secili.Koltuk} numaralı koltuk bileti iptal edilsin mi?",
            "İptal onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay != DialogResult.Yes) return;

        try
        {
            _biletServisi.Iptal(secili.Id);
            Listele();
        }
        catch (InvalidOperationException ex)
        {
            XtraMessageBox.Show(ex.Message, "İptal edilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("İptal sırasında bir hata oluştu: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}