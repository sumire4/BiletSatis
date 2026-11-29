using BiletSatis.Business;
using BiletSatis.Data.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace BiletSatis.UI;

public record SeferKaydi(int Id, string Guzergah, DateTime Kalkis, string Otobus, decimal Fiyat);

public class SeferYonetimForm : XtraForm
{
    private readonly SeferServisi _servis = new();
    private readonly GridControl _grid = new();
    private readonly GridView _view;
    private List<Sefer> _seferler = new();

    public SeferYonetimForm()
    {
        Text = "Sefer Yönetimi";
        ClientSize = new Size(850, 500);
        StartPosition = FormStartPosition.CenterParent;

        _view = new GridView(_grid);
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _grid.Dock = DockStyle.Fill;
        _view.OptionsBehavior.Editable = false;
        _view.OptionsView.ShowGroupPanel = false;

        _view.Columns.AddVisible(nameof(SeferKaydi.Guzergah), "Güzergah");
        var kalkis = _view.Columns.AddVisible(nameof(SeferKaydi.Kalkis), "Kalkış zamanı");
        kalkis.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        kalkis.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        _view.Columns.AddVisible(nameof(SeferKaydi.Otobus), "Otobüs");
        var fiyat = _view.Columns.AddVisible(nameof(SeferKaydi.Fiyat), "Taban fiyat (₺)");
        fiyat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        fiyat.DisplayFormat.FormatString = "n2";

        var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 55 };
        var btnEkle = new SimpleButton { Text = "Yeni Sefer", Location = new Point(15, 13), Size = new Size(120, 30) };
        var btnDuzenle = new SimpleButton { Text = "Düzenle", Location = new Point(150, 13), Size = new Size(120, 30) };
        var btnSil = new SimpleButton { Text = "Sil", Location = new Point(285, 13), Size = new Size(120, 30) };
        btnEkle.Click += (s, e) => Duzenle(null);
        btnDuzenle.Click += (s, e) => SeciliyiDuzenle();
        btnSil.Click += (s, e) => Sil();
        alt.Controls.AddRange(new Control[] { btnEkle, btnDuzenle, btnSil });

        Controls.AddRange(new Control[] { _grid, alt });
        Listele();
    }

    private void Listele()
    {
        try
        {
            _seferler = _servis.Listele();
            _grid.DataSource = _seferler.Select(s => new SeferKaydi(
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
        if (_view.GetFocusedRow() is not SeferKaydi secili)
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

    private void SeciliyiDuzenle()
    {
        var sefer = SeciliSefer();
        if (sefer != null) Duzenle(sefer);
    }

    private void Sil()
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
            XtraMessageBox.Show("Silme sırasında hata oluştu: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}