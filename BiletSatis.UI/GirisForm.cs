using BiletSatis.Business;
using BiletSatis.Data.Entities;
using DevExpress.XtraEditors;

namespace BiletSatis.UI;

public partial class GirisForm : XtraForm
{
    private readonly AuthServisi _auth = new();

    public Personel? GirisYapan { get; private set; }

    public GirisForm()
    {
        InitializeComponent();

        // Giriş düğmesini kırmızı yap
        btnGiris.LookAndFeel.UseDefaultLookAndFeel = false;
        btnGiris.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        btnGiris.Appearance.BackColor = Color.Firebrick;
        btnGiris.Appearance.ForeColor = Color.White;
        btnGiris.Appearance.Options.UseBackColor = true;
        btnGiris.Appearance.Options.UseForeColor = true;
    }

    private void btnGiris_Click(object? sender, EventArgs e)
    {
        try
        {
            var personel = _auth.Giris(txtKullanici.Text.Trim(), txtParola.Text);
            if (personel == null)
            {
                XtraMessageBox.Show("Kullanıcı adı veya parola hatalı.", "Giriş başarısız",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GirisYapan = personel;
            DialogResult = DialogResult.OK; // formu kapatır
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Giriş sırasında bir hata oluştu: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}