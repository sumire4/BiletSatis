using BiletSatis.Business;
using BiletSatis.Data.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace BiletSatis.UI;

public record SeferOzet(int Id, string Guzergah, DateTime Kalkis, string OtobusTipi, decimal Fiyat, int BosKoltuk);

public partial class AnaForm : XtraForm
{
    private readonly Personel _personel;
    private readonly SeferServisi _seferServisi = new();
    private List<Sefer> _seferler = new();
    private readonly TextEdit _txtAi = new();
    private readonly SimpleButton _btnAi = new();
    private readonly IYapayZekaServisi _yapayZeka = new GeminiServisi();

    private readonly LookUpEdit _cmbKalkis = new();
    private readonly LookUpEdit _cmbVaris = new();
    private readonly DateEdit _dtTarih = new();
    private readonly GridControl _grid = new();
    private readonly GridView _view;

    public bool OturumKapatildi { get; private set; }

    public AnaForm(Personel personel)
    {
        InitializeComponent();
        _personel = personel;
        Text = $"Otobüs Bilet Satış - {personel.AdSoyad} ({personel.Rol})";
        ClientSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;

        // Grid
        _view = new GridView(_grid);
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _grid.Dock = DockStyle.Fill;
        _view.OptionsBehavior.Editable = false;
        _view.OptionsView.ShowGroupPanel = false;

        _view.Columns.AddVisible(nameof(SeferOzet.Guzergah), "Güzergah");

        var kalkis = _view.Columns.AddVisible(nameof(SeferOzet.Kalkis), "Kalkış zamanı");
        kalkis.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        kalkis.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";

        _view.Columns.AddVisible(nameof(SeferOzet.OtobusTipi), "Otobüs");

        var fiyat = _view.Columns.AddVisible(nameof(SeferOzet.Fiyat), "Fiyat (₺)");
        fiyat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        fiyat.DisplayFormat.FormatString = "n2";

        _view.Columns.AddVisible(nameof(SeferOzet.BosKoltuk), "Boş koltuk");

        // Üst panel: arama kriterleri
        var ust = new PanelControl { Dock = DockStyle.Top, Height = 115 };
        SehirKutusuKur(_cmbKalkis, 15);
        SehirKutusuKur(_cmbVaris, 230);
        _dtTarih.Location = new Point(445, 30);
        _dtTarih.Width = 150;
        _dtTarih.DateTime = DateTime.Today.AddDays(1);
        var btnAra = new SimpleButton { Text = "Sefer Ara", Location = new Point(615, 28), Width = 110 };
        btnAra.Click += (s, e) => Ara();
        ust.Controls.AddRange(new Control[]
        {
            new LabelControl { Text = "Kalkış", Location = new Point(15, 10) },
            new LabelControl { Text = "Varış", Location = new Point(230, 10) },
            new LabelControl { Text = "Tarih", Location = new Point(445, 10) },
            _cmbKalkis, _cmbVaris, _dtTarih, btnAra
        });
        _txtAi.Location = new Point(15, 78);
        _txtAi.Width = 700;
        _txtAi.Properties.NullValuePrompt = "Yapay zekaya yazın: örn. yarın İstanbul'dan Ankara'ya en ucuz bilet";
        _txtAi.Properties.NullValuePromptShowForEmptyValue = true;
        _btnAi.Text = "Yapay Zeka ile Ara";
        _btnAi.Location = new Point(730, 76);
        _btnAi.Width = 150;
        _btnAi.Click += (s, e) => AiAra();
        ust.Controls.AddRange(new Control[] { _txtAi, _btnAi });

        // Alt panel: işlem düğmeleri
        var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 55 };
        var btnSat = new SimpleButton { Text = "Bilet Sat", Location = new Point(15, 13), Size = new Size(150, 30) };
        btnSat.Click += (s, e) => BiletSat();
        var btnBiletler = new SimpleButton { Text = "Satılan Biletler", Location = new Point(185, 13), Size = new Size(150, 30) };
        var btnYonetim = new SimpleButton
        {
            Text = "Sefer Yönetimi",
            Location = new Point(350, 13),
            Size = new Size(150, 30),
            Visible = _personel.Rol == "Yonetici"   // sadece yönetici görür
        };
        btnYonetim.Click += (s, e) =>
        {
            using var f = new SeferYonetimForm();
            f.ShowDialog();
        };
        btnBiletler.Click += (s, e) =>
        {
            using var f = new BiletListeForm();
            f.ShowDialog();
            if (_cmbKalkis.EditValue != null && _cmbVaris.EditValue != null)
                Ara(); // iptal edilen koltuklar için boş koltuk sayısını yenile
        };
        var btnCikis = new SimpleButton
        {
            Text = "Oturumu Kapat",
            Size = new Size(150, 30),
            Location = new Point(735, 13),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        btnCikis.Click += (s, e) => { OturumKapatildi = true; Close(); };
        alt.Controls.AddRange(new Control[] { btnSat, btnBiletler, btnYonetim, btnCikis });

        // Dock sırası: önce Fill, sonra kenar panelleri eklenir
        Controls.AddRange(new Control[] { _grid, alt, ust });
    }

    private void SehirKutusuKur(LookUpEdit kutu, int x)
    {
        kutu.Location = new Point(x, 30);
        kutu.Width = 200;
        try
        {
            kutu.Properties.DataSource = _seferServisi.Sehirler();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Şehirler yüklenemedi: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        kutu.Properties.DisplayMember = "Ad";
        kutu.Properties.ValueMember = "Id";
        kutu.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Şehir"));
        kutu.Properties.ShowHeader = false;
        kutu.Properties.NullText = "Seçiniz";
    }

    private void Ara()
    {
        if (_cmbKalkis.EditValue is not int kalkis || _cmbVaris.EditValue is not int varis)
        {
            XtraMessageBox.Show("Lütfen kalkış ve varış şehrini seçin.", "Eksik bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            _seferler = _seferServisi.Ara(kalkis, varis, _dtTarih.DateTime);
            var tamFiyat = new TamFiyat();
            _grid.DataSource = _seferler.Select(s => new SeferOzet(
                s.Id,
                $"{s.KalkisSehir?.Ad} → {s.VarisSehir?.Ad}",
                s.KalkisZamani,
                s.Otobus?.Tip ?? "-",
                tamFiyat.Hesapla(s),
                (s.Otobus?.KoltukSayisi ?? 0) - _seferServisi.DoluKoltuklar(s.Id).Count)).ToList();

            if (_seferler.Count == 0)
                XtraMessageBox.Show("Bu kriterlere uygun sefer bulunamadı.", "Sonuç yok",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (ArgumentException ex)
        {
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Arama sırasında hata oluştu: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private async void AiAra()
    {
        if (string.IsNullOrWhiteSpace(_txtAi.Text))
        {
            XtraMessageBox.Show("Aramak istediğiniz seferi bir cümleyle yazın.", "Boş arama",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _btnAi.Enabled = false;
        try
        {
            var sehirler = _seferServisi.Sehirler();
            var istek = await _yapayZeka.DogalDildenAramaAsync(_txtAi.Text, sehirler.Select(s => s.Ad));

            var kalkis = sehirler.FirstOrDefault(s =>
                string.Equals(s.Ad, istek.Kalkis, StringComparison.CurrentCultureIgnoreCase));
            var varis = sehirler.FirstOrDefault(s =>
                string.Equals(s.Ad, istek.Varis, StringComparison.CurrentCultureIgnoreCase));

            if (kalkis == null || varis == null)
            {
                XtraMessageBox.Show("Cümlede kalkış ve varış şehrini anlayamadım. Örnek: \"yarın İstanbul'dan Ankara'ya\".",
                    "Anlaşılamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _cmbKalkis.EditValue = kalkis.Id;
            _cmbVaris.EditValue = varis.Id;
            if (istek.Tarih.HasValue) _dtTarih.DateTime = istek.Tarih.Value;

            _view.ClearSorting();
            Ara();

            if (istek.Siralama == "ucuz")
                _view.Columns[nameof(SeferOzet.Fiyat)].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;
            else if (istek.Siralama == "erken")
                _view.Columns[nameof(SeferOzet.Kalkis)].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;
        }
        catch (InvalidOperationException ex)
        {
            XtraMessageBox.Show(ex.Message, "Yapay zeka hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            XtraMessageBox.Show("Yapay zeka servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.", "Bağlantı hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _btnAi.Enabled = true;
        }
    }
    private void BiletSat()
    {
        if (_view.GetFocusedRow() is not SeferOzet secili)
        {
            XtraMessageBox.Show("Önce listeden bir sefer seçin.", "Sefer seçilmedi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var sefer = _seferler.First(s => s.Id == secili.Id);
        using var form = new BiletSatisForm(sefer, _personel);
        if (form.ShowDialog() == DialogResult.OK)
            Ara(); // boş koltuk sayılarını yenile
    }
}