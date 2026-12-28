using BiletSatis.Business;
using BiletSatis.Data.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BiletSatis.UI;

public partial class BiletSatisForm : XtraForm
{
    private readonly Sefer _sefer;
    private readonly Personel _personel;
    private readonly BiletServisi _biletServisi = new();
    private readonly SeferServisi _seferServisi = new();

    public BiletSatisForm(Sefer sefer, Personel personel)
    {
        InitializeComponent();
        _sefer = sefer;
        _personel = personel;

        Tema.FormuHazirla(this);
        baslik.Baslik = $"{_sefer.KalkisSehir?.Ad} → {_sefer.VarisSehir?.Ad}";
        baslik.Aciklama = $"{_sefer.KalkisZamani:dd.MM.yyyy HH:mm}   •   {_sefer.Otobus?.Tip}   •   {_sefer.Otobus?.Plaka}";

        cmbCinsiyet.Properties.Items.AddRange(new[] { "Kadın", "Erkek" });
        cmbCinsiyet.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

        BiletTuruKutusuKur();
        koltukPlani.Kur(_sefer.Otobus!, _seferServisi.DoluKoltuklar(_sefer.Id));
        UcretiGuncelle();
    }

    private void BiletTuruKutusuKur()
    {
        var turler = new List<IFiyatHesaplayici> { new TamFiyat(), new OgrenciFiyat(), new YasliFiyat() };
        cmbIndirim.Properties.DataSource = turler;
        cmbIndirim.Properties.DisplayMember = "Ad";
        cmbIndirim.Properties.ValueMember = "Ad"; // olmazsa seçilen tür kutuda görünmez
        cmbIndirim.Properties.Columns.Clear();
        cmbIndirim.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Tür"));
        cmbIndirim.Properties.ShowHeader = false;
        cmbIndirim.Properties.NullText = "";
        cmbIndirim.EditValue = turler[0].Ad;
        cmbIndirim.EditValueChanged += (s, e) => UcretiGuncelle();
    }

    private void koltukPlani_KoltukSecildi(object? sender, EventArgs e) => UcretiGuncelle();

    private IFiyatHesaplayici SeciliFiyat()
        => cmbIndirim.GetSelectedDataRow() as IFiyatHesaplayici ?? new TamFiyat();

    private void UcretiGuncelle()
    {
        lblKoltuk.Text = koltukPlani.SecilenKoltuk == 0
            ? "Koltuk seçilmedi"
            : $"{koltukPlani.SecilenKoltuk} numaralı koltuk";
        lblUcret.Text = $"{SeciliFiyat().Hesapla(_sefer):n2} ₺";
    }

    private void btnSat_Click(object? sender, EventArgs e)
    {
        if (koltukPlani.SecilenKoltuk == 0)
        {
            XtraMessageBox.Show("Lütfen koltuk krokisinden bir koltuk seçin.", "Koltuk seçilmedi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
                throw new ArgumentException("Soyad boş olamaz.");
            if (string.IsNullOrWhiteSpace(cmbCinsiyet.Text))
                throw new ArgumentException("Cinsiyet seçin.");

            // Yolcu özelliklerindeki doğrulamalar (ad boş mu, TC 11 haneli mi) burada devreye girer
            var yolcu = new Yolcu
            {
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text.Trim(),
                TcNo = txtTc.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                Cinsiyet = cmbCinsiyet.Text
            };

            var bilet = _biletServisi.Sat(_sefer, yolcu, koltukPlani.SecilenKoltuk, _personel.Id, SeciliFiyat());

            XtraMessageBox.Show(
                $"Bilet satıldı.\n\nYolcu: {yolcu.AdSoyad}\nKoltuk: {bilet.KoltukNo}\nÜcret: {bilet.Ucret:n2} ₺",
                "Satış tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
        catch (KoltukDoluException ex)
        {
            XtraMessageBox.Show(ex.Message, "Koltuk dolu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (ArgumentException ex)
        {
            XtraMessageBox.Show(ex.Message, "Geçersiz bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Satış sırasında bir hata oluştu: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}