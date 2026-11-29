using BiletSatis.Business;
using BiletSatis.Data.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BiletSatis.UI;

public class BiletSatisForm : XtraForm
{
    private readonly Sefer _sefer;
    private readonly Personel _personel;
    private readonly BiletServisi _biletServisi = new();
    private readonly SeferServisi _seferServisi = new();
    private readonly Dictionary<int, SimpleButton> _koltuklar = new();
    private int _secilenKoltuk;

    private readonly TextEdit _txtAd = new();
    private readonly TextEdit _txtSoyad = new();
    private readonly TextEdit _txtTc = new();
    private readonly TextEdit _txtTelefon = new();
    private readonly ComboBoxEdit _cmbCinsiyet = new();
    private readonly LookUpEdit _cmbIndirim = new();
    private readonly LabelControl _lblUcret = new();

    public BiletSatisForm(Sefer sefer, Personel personel)
    {
        _sefer = sefer;
        _personel = personel;

        Text = "Bilet Satışı";
        ClientSize = new Size(760, 560);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        KoltukKrokisiKur();
        FormKur();
        UcretiGuncelle();
    }

    private void KoltukKrokisiKur()
    {
        var otobus = _sefer.Otobus!;
        var dolu = _seferServisi.DoluKoltuklar(_sefer.Id);

        var alan = new XtraScrollableControl { Location = new Point(10, 10), Size = new Size(260, 540) };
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
            alan.Controls.Add(btn);
        }
        Controls.Add(alan);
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

    private void FormKur()
    {
        var bilgi = new LabelControl
        {
            Location = new Point(290, 15),
            Text = $"{_sefer.KalkisSehir?.Ad} → {_sefer.VarisSehir?.Ad}   |   {_sefer.KalkisZamani:dd.MM.yyyy HH:mm}   |   {_sefer.Otobus?.Tip}"
        };
        Controls.Add(bilgi);

        Alan("Ad", _txtAd, 50);
        Alan("Soyad", _txtSoyad, 105);
        Alan("TC Kimlik No", _txtTc, 160);
        Alan("Telefon", _txtTelefon, 215);

        _txtTc.Properties.MaxLength = 11;

        Etiket("Cinsiyet", 270);
        _cmbCinsiyet.Location = new Point(290, 288);
        _cmbCinsiyet.Width = 440;
        _cmbCinsiyet.Properties.Items.AddRange(new[] { "Kadın", "Erkek" });
        _cmbCinsiyet.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        Controls.Add(_cmbCinsiyet);

        Etiket("Bilet türü", 325);
        _cmbIndirim.Location = new Point(290, 343);
        _cmbIndirim.Width = 440;
        var turler = new List<IFiyatHesaplayici> { new TamFiyat(), new OgrenciFiyat(), new YasliFiyat() };
        _cmbIndirim.Properties.DataSource = turler;
        _cmbIndirim.Properties.DisplayMember = "Ad";
        _cmbIndirim.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Tür"));
        _cmbIndirim.Properties.ShowHeader = false;
        _cmbIndirim.Properties.NullText = "";
        _cmbIndirim.EditValue = null;
        _cmbIndirim.ItemIndex = 0;
        _cmbIndirim.EditValueChanged += (s, e) => UcretiGuncelle();
        Controls.Add(_cmbIndirim);

        _lblUcret.Location = new Point(290, 395);
        _lblUcret.Appearance.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        _lblUcret.Appearance.Options.UseFont = true;
        Controls.Add(_lblUcret);

        var btnSat = new SimpleButton { Text = "Satışı Tamamla", Location = new Point(290, 440), Size = new Size(440, 40) };
        btnSat.Click += BtnSat_Click;
        Controls.Add(btnSat);
    }

    private void Etiket(string metin, int y)
        => Controls.Add(new LabelControl { Text = metin, Location = new Point(290, y) });

    private void Alan(string etiket, TextEdit kutu, int y)
    {
        Etiket(etiket, y);
        kutu.Location = new Point(290, y + 18);
        kutu.Width = 440;
        Controls.Add(kutu);
    }

    private IFiyatHesaplayici SeciliFiyat()
        => _cmbIndirim.GetSelectedDataRow() as IFiyatHesaplayici ?? new TamFiyat();

    private void UcretiGuncelle()
    {
        string koltuk = _secilenKoltuk == 0 ? "seçilmedi" : _secilenKoltuk.ToString();
        _lblUcret.Text = $"Koltuk: {koltuk}   |   Ücret: {SeciliFiyat().Hesapla(_sefer):n2} ₺";
    }

    private void BtnSat_Click(object? sender, EventArgs e)
    {
        if (_secilenKoltuk == 0)
        {
            XtraMessageBox.Show("Lütfen koltuk krokisinden bir koltuk seçin.", "Koltuk seçilmedi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            if (string.IsNullOrWhiteSpace(_txtSoyad.Text))
                throw new ArgumentException("Soyad boş olamaz.");
            if (string.IsNullOrWhiteSpace(_cmbCinsiyet.Text))
                throw new ArgumentException("Cinsiyet seçin.");

            // Yolcu özelliklerindeki doğrulamalar (ad boş mu, TC 11 haneli mi) burada devreye girer
            var yolcu = new Yolcu
            {
                Ad = _txtAd.Text,
                Soyad = _txtSoyad.Text.Trim(),
                TcNo = _txtTc.Text.Trim(),
                Telefon = _txtTelefon.Text.Trim(),
                Cinsiyet = _cmbCinsiyet.Text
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
            XtraMessageBox.Show("Satış sırasında hata oluştu: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}