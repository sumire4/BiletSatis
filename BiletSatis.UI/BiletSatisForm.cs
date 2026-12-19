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
    private readonly Dictionary<int, SimpleButton> _koltuklar = new();
    private int _secilenKoltuk;

    public BiletSatisForm(Sefer sefer, Personel personel)
    {
        InitializeComponent();
        _sefer = sefer;
        _personel = personel;

        lblBilgi.Text = $"{_sefer.KalkisSehir?.Ad} → {_sefer.VarisSehir?.Ad}   |   " +
                        $"{_sefer.KalkisZamani:dd.MM.yyyy HH:mm}   |   {_sefer.Otobus?.Tip}";

        lblUcret.Appearance.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        lblUcret.Appearance.Options.UseFont = true;

        cmbCinsiyet.Properties.Items.AddRange(new[] { "Kadın", "Erkek" });
        cmbCinsiyet.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

        BiletTuruKutusuKur();
        KoltukKrokisiKur();
        UcretiGuncelle();
    }

    private void BiletTuruKutusuKur()
    {
        var turler = new List<IFiyatHesaplayici> { new TamFiyat(), new OgrenciFiyat(), new YasliFiyat() };
        cmbIndirim.Properties.DataSource = turler;
        cmbIndirim.Properties.DisplayMember = "Ad";
        cmbIndirim.Properties.Columns.Clear();
        cmbIndirim.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Tür"));
        cmbIndirim.Properties.ShowHeader = false;
        cmbIndirim.Properties.NullText = "";
        cmbIndirim.ItemIndex = 0;
        cmbIndirim.EditValueChanged += (s, e) => UcretiGuncelle();
    }

    private void KoltukKrokisiKur()
    {
        var otobus = _sefer.Otobus!;
        var dolu = _seferServisi.DoluKoltuklar(_sefer.Id);

        for (int no = 1; no <= otobus.KoltukSayisi; no++)
        {
            int sira = (no - 1) / otobus.SiraKoltuk;
            int kolon = (no - 1) % otobus.SiraKoltuk;
            int x = 10 + kolon * 44 + (kolon >= otobus.KoridorSonrasi ? 30 : 0);
            int y = 10 + sira * 40;

            var btn = new SimpleButton { Text = no.ToString(), Location = new Point(x, y), Size = new Size(40, 34) };
            btn.LookAndFeel.UseDefaultLookAndFeel = false;
            btn.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;

            if (dolu.Contains(no))
            {
                Boya(btn, Color.IndianRed);
                btn.Enabled = false;
            }
            else
            {
                Boya(btn, Color.WhiteSmoke);
                int koltukNo = no;
                btn.Click += (s, e) => KoltukSec(koltukNo);
            }

            _koltuklar[no] = btn;
            pnlKoltuklar.Controls.Add(btn);
        }
    }

    private static void Boya(SimpleButton btn, Color renk)
    {
        btn.Appearance.BackColor = renk;
        btn.Appearance.Options.UseBackColor = true;
    }

    private void KoltukSec(int no)
    {
        if (_secilenKoltuk != 0)
            Boya(_koltuklar[_secilenKoltuk], Color.WhiteSmoke);

        _secilenKoltuk = no;
        Boya(_koltuklar[no], Color.MediumSeaGreen);
        UcretiGuncelle();
    }

    private IFiyatHesaplayici SeciliFiyat()
        => cmbIndirim.GetSelectedDataRow() as IFiyatHesaplayici ?? new TamFiyat();

    private void UcretiGuncelle()
    {
        string koltuk = _secilenKoltuk == 0 ? "seçilmedi" : _secilenKoltuk.ToString();
        lblUcret.Text = $"Koltuk: {koltuk}   |   Ücret: {SeciliFiyat().Hesapla(_sefer):n2} ₺";
    }

    private void btnSat_Click(object? sender, EventArgs e)
    {
        if (_secilenKoltuk == 0)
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

            var bilet = _biletServisi.Sat(_sefer, yolcu, _secilenKoltuk, _personel.Id, SeciliFiyat());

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