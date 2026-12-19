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
        GridKur();
        Listele();
    }

    private void GridKur()
    {
        gridView1.OptionsBehavior.Editable = false;
        gridView1.OptionsView.ShowGroupPanel = false;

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