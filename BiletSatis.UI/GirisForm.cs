using BiletSatis.Business;
using BiletSatis.Data.Entities;
using DevExpress.XtraEditors;

namespace BiletSatis.UI;

public class GirisForm : XtraForm
{
    private readonly TextEdit _txtKullanici = new();
    private readonly TextEdit _txtParola = new();
    private readonly AuthServisi _auth = new();

    public Personel? GirisYapan { get; private set; }

    public GirisForm()
    {
        Text = "Personel Girişi";
        ClientSize = new Size(320, 190);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblKullanici = new LabelControl { Text = "Kullanıcı adı", Location = new Point(20, 20) };
        _txtKullanici.Location = new Point(20, 40);
        _txtKullanici.Width = 280;

        var lblParola = new LabelControl { Text = "Parola", Location = new Point(20, 75) };
        _txtParola.Location = new Point(20, 95);
        _txtParola.Width = 280;
        _txtParola.Properties.PasswordChar = '*';

        var btnGiris = new SimpleButton { Text = "Giriş", Location = new Point(20, 135), Width = 280 };
        btnGiris.Click += BtnGiris_Click;
        AcceptButton = btnGiris; // Enter tuşu giriş yapar

        Controls.AddRange(new Control[] { lblKullanici, _txtKullanici, lblParola, _txtParola, btnGiris });
    }

    private void BtnGiris_Click(object? sender, EventArgs e)
    {
        try
        {
            var personel = _auth.Giris(_txtKullanici.Text.Trim(), _txtParola.Text);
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