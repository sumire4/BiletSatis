using BiletSatis.Business;
using BiletSatis.Data.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BiletSatis.UI;

public record SecenekOgesi(int Id, string Ad);

public class SeferDuzenleForm : XtraForm
{
    private readonly SeferServisi _servis = new();
    private readonly Sefer? _mevcut;
    private readonly LookUpEdit _cmbKalkis = new();
    private readonly LookUpEdit _cmbVaris = new();
    private readonly LookUpEdit _cmbOtobus = new();
    private readonly DateEdit _dtTarih = new();
    private readonly TimeEdit _tmSaat = new();
    private readonly SpinEdit _spnFiyat = new();

    public SeferDuzenleForm(Sefer? mevcut)
    {
        _mevcut = mevcut;
        Text = mevcut == null ? "Yeni Sefer" : "Sefer Düzenle";
        ClientSize = new Size(380, 400);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var sehirler = _servis.Sehirler().Select(s => new SecenekOgesi(s.Id, s.Ad)).ToList();
        var otobusler = _servis.Otobusler().Select(o => new SecenekOgesi(o.Id, $"{o.Plaka} - {o.Tip}")).ToList();

        SecimKutusu(_cmbKalkis, "Kalkış şehri", 15, sehirler);
        SecimKutusu(_cmbVaris, "Varış şehri", 70, sehirler);
        SecimKutusu(_cmbOtobus, "Otobüs", 125, otobusler);

        Etiket("Tarih", 180);
        _dtTarih.Location = new Point(15, 198);
        _dtTarih.Width = 340;
        Controls.Add(_dtTarih);

        Etiket("Saat", 235);
        _tmSaat.Location = new Point(15, 253);
        _tmSaat.Width = 340;
        Controls.Add(_tmSaat);

        Etiket("Taban fiyat (₺)", 290);
        _spnFiyat.Location = new Point(15, 308);
        _spnFiyat.Width = 340;
        _spnFiyat.Properties.MinValue = 0;
        _spnFiyat.Properties.MaxValue = 100000;
        _spnFiyat.Properties.Increment = 10;
        Controls.Add(_spnFiyat);

        var btnKaydet = new SimpleButton { Text = "Kaydet", Location = new Point(15, 350), Size = new Size(340, 35) };
        btnKaydet.Click += BtnKaydet_Click;
        Controls.Add(btnKaydet);

        if (mevcut != null)
        {
            _cmbKalkis.EditValue = mevcut.KalkisSehirId;
            _cmbVaris.EditValue = mevcut.VarisSehirId;
            _cmbOtobus.EditValue = mevcut.OtobusId;
            _dtTarih.DateTime = mevcut.KalkisZamani.Date;
            _tmSaat.Time = mevcut.KalkisZamani;
            _spnFiyat.Value = mevcut.TabanFiyat;
        }
        else
        {
            _dtTarih.DateTime = DateTime.Today.AddDays(1);
            _tmSaat.Time = DateTime.Today.AddHours(9);
        }
    }

    private void Etiket(string metin, int y)
        => Controls.Add(new LabelControl { Text = metin, Location = new Point(15, y) });

    private void SecimKutusu(LookUpEdit kutu, string etiket, int y, List<SecenekOgesi> liste)
    {
        Etiket(etiket, y);
        kutu.Location = new Point(15, y + 18);
        kutu.Width = 340;
        kutu.Properties.DataSource = liste;
        kutu.Properties.DisplayMember = "Ad";
        kutu.Properties.ValueMember = "Id";
        kutu.Properties.Columns.Add(new LookUpColumnInfo("Ad", ""));
        kutu.Properties.ShowHeader = false;
        kutu.Properties.NullText = "Seçiniz";
        Controls.Add(kutu);
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_cmbKalkis.EditValue is not int kalkis ||
                _cmbVaris.EditValue is not int varis ||
                _cmbOtobus.EditValue is not int otobus)
                throw new ArgumentException("Kalkış, varış ve otobüs seçilmelidir.");

            var sefer = new Sefer
            {
                Id = _mevcut?.Id ?? 0,
                KalkisSehirId = kalkis,
                VarisSehirId = varis,
                OtobusId = otobus,
                KalkisZamani = _dtTarih.DateTime.Date + _tmSaat.Time.TimeOfDay,
                TabanFiyat = _spnFiyat.Value
            };

            _servis.Kaydet(sefer);
            DialogResult = DialogResult.OK;
        }
        catch (ArgumentException ex)
        {
            XtraMessageBox.Show(ex.Message, "Geçersiz bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}