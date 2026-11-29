using BiletSatis.Business;
using BiletSatis.Data.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace BiletSatis.UI;

public record BiletOzet(int Id, string Yolcu, string Guzergah, DateTime Kalkis,
                        int Koltuk, decimal Ucret, string Durum, string Personel);

public class BiletListeForm : XtraForm
{
    private readonly BiletServisi _biletServisi = new();
    private readonly SeferServisi _seferServisi = new();
    private readonly GridControl _grid = new();
    private readonly GridView _view;

    public BiletListeForm()
    {
        Text = "Satılan Biletler";
        ClientSize = new Size(900, 500);
        StartPosition = FormStartPosition.CenterParent;

        _view = new GridView(_grid);
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _grid.Dock = DockStyle.Fill;
        _view.OptionsBehavior.Editable = false;
        _view.OptionsView.ShowGroupPanel = false;

        _view.Columns.AddVisible(nameof(BiletOzet.Yolcu), "Yolcu");
        _view.Columns.AddVisible(nameof(BiletOzet.Guzergah), "Güzergah");
        var kalkis = _view.Columns.AddVisible(nameof(BiletOzet.Kalkis), "Kalkış zamanı");
        kalkis.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        kalkis.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        _view.Columns.AddVisible(nameof(BiletOzet.Koltuk), "Koltuk");
        var ucret = _view.Columns.AddVisible(nameof(BiletOzet.Ucret), "Ücret (₺)");
        ucret.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        ucret.DisplayFormat.FormatString = "n2";
        _view.Columns.AddVisible(nameof(BiletOzet.Durum), "Durum");
        _view.Columns.AddVisible(nameof(BiletOzet.Personel), "Satan personel");

        var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 55 };
        var btnIptal = new SimpleButton { Text = "Seçili Bileti İptal Et", Location = new Point(15, 13), Size = new Size(180, 30) };
        btnIptal.Click += (s, e) => Iptal();
        var btnYenile = new SimpleButton { Text = "Yenile", Location = new Point(210, 13), Size = new Size(100, 30) };
        btnYenile.Click += (s, e) => Listele();
        alt.Controls.AddRange(new Control[] { btnIptal, btnYenile });

        Controls.AddRange(new Control[] { _grid, alt });
        Listele();
    }

    private void Listele()
    {
        try
        {
            var sehirAd = _seferServisi.Sehirler().ToDictionary(s => s.Id, s => s.Ad);
            _grid.DataSource = _biletServisi.Listele().Select(b => new BiletOzet(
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

    private void Iptal()
    {
        if (_view.GetFocusedRow() is not BiletOzet secili)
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
            XtraMessageBox.Show("İptal sırasında hata oluştu: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}