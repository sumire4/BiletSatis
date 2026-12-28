namespace BiletSatis.UI
{
    partial class GirisForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlGiris = new RenkliPanel();
            pictureBox1 = new PictureBox();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
            lblKullanici = new DevExpress.XtraEditors.LabelControl();
            txtKullanici = new DevExpress.XtraEditors.TextEdit();
            lblParola = new DevExpress.XtraEditors.LabelControl();
            txtParola = new DevExpress.XtraEditors.TextEdit();
            btnGiris = new MateryalButon();
            pnlMarka = new RenkliPanel();
            lblMarka = new DevExpress.XtraEditors.LabelControl();
            lblSlogan = new DevExpress.XtraEditors.LabelControl();
            picOtobus = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pnlGiris).BeginInit();
            pnlGiris.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtKullanici.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtParola.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlMarka).BeginInit();
            pnlMarka.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picOtobus).BeginInit();
            SuspendLayout();
            // 
            // pnlGiris
            // 
            pnlGiris.Controls.Add(pictureBox1);
            pnlGiris.Controls.Add(lblBaslik);
            pnlGiris.Controls.Add(lblAciklama);
            pnlGiris.Controls.Add(lblKullanici);
            pnlGiris.Controls.Add(txtKullanici);
            pnlGiris.Controls.Add(lblParola);
            pnlGiris.Controls.Add(txtParola);
            pnlGiris.Controls.Add(btnGiris);
            pnlGiris.Dock = DockStyle.Fill;
            pnlGiris.Name = "pnlGiris";
            pnlGiris.Size = new Size(440, 560);
            pnlGiris.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(150, 36);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Image = Properties.Resources.Gemini_Generated_Image_734b6243c068a98e;
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Size = new Size(140, 140);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblBaslik
            // 
            lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 19F);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Appearance.ForeColor = Tema.Birincil;
            lblBaslik.Appearance.Options.UseForeColor = true;
            lblBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblBaslik.Appearance.Options.UseTextOptions = true;
            lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblBaslik.Location = new Point(60, 184);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(320, 40);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "Personel Girişi";
            // 
            // lblAciklama
            // 
            lblAciklama.Appearance.Font = new Font("Segoe UI", 10F);
            lblAciklama.Appearance.Options.UseFont = true;
            lblAciklama.Appearance.ForeColor = Tema.MetinSoluk;
            lblAciklama.Appearance.Options.UseForeColor = true;
            lblAciklama.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblAciklama.Appearance.Options.UseTextOptions = true;
            lblAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblAciklama.Location = new Point(60, 226);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(320, 24);
            lblAciklama.TabIndex = 2;
            lblAciklama.Text = "Devam etmek için oturum açın";
            // 
            // lblKullanici
            // 
            lblKullanici.Appearance.Font = new Font("Segoe UI", 9F);
            lblKullanici.Appearance.Options.UseFont = true;
            lblKullanici.Appearance.ForeColor = Tema.MetinSoluk;
            lblKullanici.Appearance.Options.UseForeColor = true;
            lblKullanici.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblKullanici.Location = new Point(60, 272);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(320, 20);
            lblKullanici.TabIndex = 3;
            lblKullanici.Text = "Kullanıcı adı";
            // 
            // txtKullanici
            // 
            txtKullanici.Location = new Point(60, 294);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Properties.AutoHeight = false;
            txtKullanici.Properties.NullValuePrompt = "Kullanıcı adınızı yazın";
            txtKullanici.Size = new Size(320, 42);
            txtKullanici.TabIndex = 4;
            // 
            // lblParola
            // 
            lblParola.Appearance.Font = new Font("Segoe UI", 9F);
            lblParola.Appearance.Options.UseFont = true;
            lblParola.Appearance.ForeColor = Tema.MetinSoluk;
            lblParola.Appearance.Options.UseForeColor = true;
            lblParola.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblParola.Location = new Point(60, 350);
            lblParola.Name = "lblParola";
            lblParola.Size = new Size(320, 20);
            lblParola.TabIndex = 5;
            lblParola.Text = "Parola";
            // 
            // txtParola
            // 
            txtParola.Location = new Point(60, 372);
            txtParola.Name = "txtParola";
            txtParola.Properties.AutoHeight = false;
            txtParola.Properties.NullValuePrompt = "Parolanızı yazın";
            txtParola.Properties.UseSystemPasswordChar = true;
            txtParola.Size = new Size(320, 42);
            txtParola.TabIndex = 6;
            // 
            // btnGiris
            // 
            btnGiris.Location = new Point(60, 440);
            btnGiris.Name = "btnGiris";
            btnGiris.Simge = Ikon.Ileri;
            btnGiris.Size = new Size(320, 46);
            btnGiris.TabIndex = 7;
            btnGiris.Text = "Giriş Yap";
            btnGiris.Click += btnGiris_Click;
            // 
            // pnlMarka
            // 
            pnlMarka.Controls.Add(lblMarka);
            pnlMarka.Controls.Add(lblSlogan);
            pnlMarka.Controls.Add(picOtobus);
            pnlMarka.Dock = DockStyle.Left;
            pnlMarka.Name = "pnlMarka";
            pnlMarka.Renk = Tema.BirincilKoyu;
            pnlMarka.Size = new Size(460, 560);
            pnlMarka.TabIndex = 1;
            // 
            // lblMarka
            // 
            lblMarka.Appearance.Font = new Font("Segoe UI Semibold", 24F);
            lblMarka.Appearance.Options.UseFont = true;
            lblMarka.Appearance.ForeColor = Color.White;
            lblMarka.Appearance.Options.UseForeColor = true;
            lblMarka.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblMarka.Location = new Point(36, 56);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new Size(400, 48);
            lblMarka.TabIndex = 0;
            lblMarka.Text = "OTOBÜS BİLETİ";
            // 
            // lblSlogan
            // 
            lblSlogan.Appearance.Font = new Font("Segoe UI", 12F);
            lblSlogan.Appearance.Options.UseFont = true;
            lblSlogan.Appearance.ForeColor = Color.FromArgb(255, 214, 214);
            lblSlogan.Appearance.Options.UseForeColor = true;
            lblSlogan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblSlogan.Location = new Point(38, 106);
            lblSlogan.Name = "lblSlogan";
            lblSlogan.Size = new Size(400, 28);
            lblSlogan.TabIndex = 1;
            lblSlogan.Text = "Satış ve Sefer Yönetim Otomasyonu";
            // 
            // picOtobus
            // 
            picOtobus.Location = new Point(20, 210);
            picOtobus.Name = "picOtobus";
            picOtobus.Image = Properties.Resources.otobus;
            picOtobus.SizeMode = PictureBoxSizeMode.Zoom;
            picOtobus.Size = new Size(420, 260);
            picOtobus.TabIndex = 2;
            picOtobus.TabStop = false;
            // 
            // GirisForm
            // 
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(900, 560);
            Controls.Add(pnlGiris);
            Controls.Add(pnlMarka);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "GirisForm";
            Text = "Otobüs Bilet Satış - Personel Girişi";
            ((System.ComponentModel.ISupportInitialize)pnlGiris).EndInit();
            pnlGiris.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtKullanici.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtParola.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlMarka).EndInit();
            pnlMarka.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picOtobus).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private RenkliPanel pnlGiris;
        private PictureBox pictureBox1;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.LabelControl lblKullanici;
        private DevExpress.XtraEditors.TextEdit txtKullanici;
        private DevExpress.XtraEditors.LabelControl lblParola;
        private DevExpress.XtraEditors.TextEdit txtParola;
        private MateryalButon btnGiris;
        private RenkliPanel pnlMarka;
        private DevExpress.XtraEditors.LabelControl lblMarka;
        private DevExpress.XtraEditors.LabelControl lblSlogan;
        private PictureBox picOtobus;
    }
}
