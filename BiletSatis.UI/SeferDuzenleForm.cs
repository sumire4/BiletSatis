using BiletSatis.Business;
using BiletSatis.Data.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BiletSatis.UI;

public record SecenekOgesi(int Id, string Ad);

public partial class SeferDuzenleForm : XtraForm
{
    private readonly SeferServisi _servis = new();
    private readonly Sefer? _mevcut;

    public SeferDuzenleForm(Sefer? mevcut)
    {
        InitializeComponent();
        _mevcut = mevcut;
        Text = mevcut == null ? "Yeni Sefer" : "Sefer Düzenle";
        Tema.FormuHazirla(this);
        baslik.Baslik = Text;
        baslik.Aciklama = "Güzergah, zaman ve fiyat bilgileri";

        var sehirler = _servis.Sehirler().Select(s => new SecenekOgesi(s.Id, s.Ad)).ToList();
        var otobusler = _servis.Otobusler()
            .Select(o => new SecenekOgesi(o.Id, $"{o.Plaka} - {o.Tip}")).ToList();

        SecimKutusuKur(cmbKalkis, sehirler);
        SecimKutusuKur(cmbVaris, sehirler);
        SecimKutusuKur(cmbOtobus, otobusler);

        spnFiyat.Properties.MinValue = 0;
        spnFiyat.Properties.MaxValue = 100000;
        spnFiyat.Properties.Increment = 10;

        if (mevcut != null)
        {
            cmbKalkis.EditValue = mevcut.KalkisSehirId;
            cmbVaris.EditValue = mevcut.VarisSehirId;
            cmbOtobus.EditValue = mevcut.OtobusId;
            dtTarih.DateTime = mevcut.KalkisZamani.Date;
            tmSaat.Time = mevcut.KalkisZamani;
            spnFiyat.Value = mevcut.TabanFiyat;
        }
        else
        {
            dtTarih.DateTime = DateTime.Today.AddDays(1);
            tmSaat.Time = DateTime.Today.AddHours(9);
        }
    }

    private static void SecimKutusuKur(LookUpEdit kutu, List<SecenekOgesi> liste)
    {
        kutu.Properties.DataSource = liste;
        kutu.Properties.DisplayMember = "Ad";
        kutu.Properties.ValueMember = "Id";
        kutu.Properties.Columns.Clear();
        kutu.Properties.Columns.Add(new LookUpColumnInfo("Ad", ""));
        kutu.Properties.ShowHeader = false;
        kutu.Properties.NullText = "Seçiniz";
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            if (cmbKalkis.EditValue is not int kalkis ||
                cmbVaris.EditValue is not int varis ||
                cmbOtobus.EditValue is not int otobus)
                throw new ArgumentException("Kalkış, varış ve otobüs seçilmelidir.");

            var sefer = new Sefer
            {
                Id = _mevcut?.Id ?? 0,
                KalkisSehirId = kalkis,
                VarisSehirId = varis,
                OtobusId = otobus,
                KalkisZamani = dtTarih.DateTime.Date + tmSaat.Time.TimeOfDay,
                TabanFiyat = spnFiyat.Value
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
            XtraMessageBox.Show("Kayıt sırasında bir hata oluştu: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}