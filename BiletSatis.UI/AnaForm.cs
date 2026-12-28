using BiletSatis.Business;
using BiletSatis.Data.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BiletSatis.UI;

public record SeferOzet(int Id, string Guzergah, DateTime Kalkis, string OtobusTipi, decimal Fiyat, int BosKoltuk);

public partial class AnaForm : XtraForm
{
    private readonly Personel _personel;
    private readonly SeferServisi _seferServisi = new();
    private readonly IYapayZekaServisi _yapayZeka = new GeminiServisi();
    private List<Sefer> _seferler = new();
    private List<Sehir> _sehirler = new();

    public bool OturumKapatildi { get; private set; }

    public AnaForm(Personel personel)
    {
        InitializeComponent();
        _personel = personel;
        Text = $"Otobüs Bilet Satış - {personel.AdSoyad} ({personel.Rol})";
        Tema.FormuHazirla(this);
        baslik.Baslik = $"Hoş geldiniz, {personel.Ad}";
        baslik.Aciklama = "Kalkış, varış ve tarihi seçip sefer arayın";
        lblPersonel.Text = personel.AdSoyad;
        lblRol.Text = personel.Rol == "Yonetici" ? "Yönetici" : "Gişe personeli";
        btnYonetim.Visible = personel.Rol == "Yonetici"; // sadece yönetici görür

        GridKur();
        try { _sehirler = _seferServisi.Sehirler(); }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Şehirler yüklenemedi: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        SehirKutusuKur(cmbKalkis);
        SehirKutusuKur(cmbVaris);
        dtTarih.DateTime = DateTime.Today.AddDays(1);
    }

    private void GridKur()
    {
        Tema.TabloyuHazirla(gridView1, "Sefer listesi boş. Yukarıdan arama yapın.");

        gridView1.Columns.AddVisible(nameof(SeferOzet.Guzergah), "Güzergah");

        var kalkis = gridView1.Columns.AddVisible(nameof(SeferOzet.Kalkis), "Kalkış zamanı");
        kalkis.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        kalkis.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";

        gridView1.Columns.AddVisible(nameof(SeferOzet.OtobusTipi), "Otobüs");

        var fiyat = gridView1.Columns.AddVisible(nameof(SeferOzet.Fiyat), "Fiyat (₺)");
        fiyat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        fiyat.DisplayFormat.FormatString = "n2";

        gridView1.Columns.AddVisible(nameof(SeferOzet.BosKoltuk), "Boş koltuk");
        Tema.BasligiSagaYasla(gridView1, nameof(SeferOzet.Fiyat), nameof(SeferOzet.BosKoltuk));
    }

    private void SehirKutusuKur(LookUpEdit kutu)
    {
        kutu.Properties.DataSource = _sehirler;
        kutu.Properties.DisplayMember = "Ad";
        kutu.Properties.ValueMember = "Id";
        kutu.Properties.Columns.Clear();
        kutu.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Şehir"));
        kutu.Properties.ShowHeader = false;
        kutu.Properties.NullText = "Seçiniz";
    }

    private void Ara()
    {
        if (cmbKalkis.EditValue is not int kalkis || cmbVaris.EditValue is not int varis)
        {
            XtraMessageBox.Show("Lütfen kalkış ve varış şehrini seçin.", "Eksik bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            _seferler = _seferServisi.Ara(kalkis, varis, dtTarih.DateTime);
            var tamFiyat = new TamFiyat();
            gridControl1.DataSource = _seferler.Select(s => new SeferOzet(
                s.Id,
                $"{s.KalkisSehir?.Ad} → {s.VarisSehir?.Ad}",
                s.KalkisZamani,
                s.Otobus?.Tip ?? "-",
                tamFiyat.Hesapla(s),
                (s.Otobus?.KoltukSayisi ?? 0) - _seferServisi.DoluKoltuklar(s.Id).Count)).ToList();

            lblListe.Text = $"Seferler ({_seferler.Count})";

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
        if (string.IsNullOrWhiteSpace(txtAi.Text))
        {
            XtraMessageBox.Show("Aramak istediğiniz seferi bir cümleyle yazın.", "Boş arama",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        btnAi.Enabled = false;
        try
        {
            var istek = await _yapayZeka.DogalDildenAramaAsync(txtAi.Text, _sehirler.Select(s => s.Ad));

            var kalkis = _sehirler.FirstOrDefault(s =>
                string.Equals(s.Ad, istek.Kalkis, StringComparison.CurrentCultureIgnoreCase));
            var varis = _sehirler.FirstOrDefault(s =>
                string.Equals(s.Ad, istek.Varis, StringComparison.CurrentCultureIgnoreCase));

            if (kalkis == null || varis == null)
            {
                XtraMessageBox.Show("Cümlede kalkış ve varış şehrini anlayamadım. Örnek: \"yarın İstanbul'dan Ankara'ya\".",
                    "Anlaşılamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            cmbKalkis.EditValue = kalkis.Id;
            cmbVaris.EditValue = varis.Id;
            if (istek.Tarih.HasValue) dtTarih.DateTime = istek.Tarih.Value;

            gridView1.ClearSorting();
            Ara();

            if (istek.Siralama == "ucuz")
                gridView1.Columns[nameof(SeferOzet.Fiyat)].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;
            else if (istek.Siralama == "erken")
                gridView1.Columns[nameof(SeferOzet.Kalkis)].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;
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
            btnAi.Enabled = true;
        }
    }

    private void BiletSat()
    {
        if (gridView1.GetFocusedRow() is not SeferOzet secili)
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

    private void btnAra_Click(object? sender, EventArgs e) => Ara();

    private void btnAi_Click(object? sender, EventArgs e) => AiAra();

    private void btnSat_Click(object? sender, EventArgs e) => BiletSat();

    private void btnBiletler_Click(object? sender, EventArgs e)
    {
        using var f = new BiletListeForm();
        f.ShowDialog();
        if (cmbKalkis.EditValue != null && cmbVaris.EditValue != null)
            Ara(); // iptal edilen koltuklar için boş koltuk sayısını yenile
    }

    private void btnYonetim_Click(object? sender, EventArgs e)
    {
        using var f = new SeferYonetimForm();
        f.ShowDialog();
    }

    private void btnCikis_Click(object? sender, EventArgs e)
    {
        OturumKapatildi = true;
        Close();
    }
}