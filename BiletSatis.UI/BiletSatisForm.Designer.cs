namespace BiletSatis.UI
{
    partial class BiletSatisForm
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
            tlpKok = new TableLayoutPanel();
            baslik = new SayfaBasligi();
            kartKoltuk = new MateryalKart();
            koltukPlani = new KoltukPlani();
            lblKoltukBaslik = new DevExpress.XtraEditors.LabelControl();
            kartYolcu = new MateryalKart();
            tlpYolcu = new TableLayoutPanel();
            lblYolcuBaslik = new DevExpress.XtraEditors.LabelControl();
            lblAd = new DevExpress.XtraEditors.LabelControl();
            lblSoyad = new DevExpress.XtraEditors.LabelControl();
            lblTc = new DevExpress.XtraEditors.LabelControl();
            txtAd = new DevExpress.XtraEditors.TextEdit();
            txtSoyad = new DevExpress.XtraEditors.TextEdit();
            txtTc = new DevExpress.XtraEditors.TextEdit();
            lblTelefon = new DevExpress.XtraEditors.LabelControl();
            lblCinsiyet = new DevExpress.XtraEditors.LabelControl();
            lblTur = new DevExpress.XtraEditors.LabelControl();
            txtTelefon = new DevExpress.XtraEditors.TextEdit();
            cmbCinsiyet = new DevExpress.XtraEditors.ComboBoxEdit();
            cmbIndirim = new DevExpress.XtraEditors.LookUpEdit();
            kartOzet = new MateryalKart();
            lblUcret = new DevExpress.XtraEditors.LabelControl();
            lblKoltuk = new DevExpress.XtraEditors.LabelControl();
            lblOzetBaslik = new DevExpress.XtraEditors.LabelControl();
            btnSat = new MateryalButon();
            tlpKok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)baslik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kartKoltuk).BeginInit();
            kartKoltuk.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)koltukPlani).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kartYolcu).BeginInit();
            kartYolcu.SuspendLayout();
            tlpYolcu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTc.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbIndirim.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kartOzet).BeginInit();
            kartOzet.SuspendLayout();
            SuspendLayout();
            // 
            // tlpKok
            // 
            tlpKok.ColumnCount = 2;
            tlpKok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpKok.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310F));
            tlpKok.Controls.Add(baslik, 0, 0);
            tlpKok.Controls.Add(kartKoltuk, 0, 1);
            tlpKok.Controls.Add(kartYolcu, 0, 2);
            tlpKok.Controls.Add(kartOzet, 1, 2);
            tlpKok.SetColumnSpan(baslik, 2);
            tlpKok.SetColumnSpan(kartKoltuk, 2);
            tlpKok.RowCount = 3;
            tlpKok.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            tlpKok.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKok.RowStyles.Add(new RowStyle(SizeType.Absolute, 246F));
            tlpKok.Dock = DockStyle.Fill;
            tlpKok.Padding = new Padding(16);
            tlpKok.Name = "tlpKok";
            tlpKok.Size = new Size(1100, 720);
            tlpKok.TabIndex = 0;
            // 
            // baslik
            // 
            baslik.Dock = DockStyle.Fill;
            baslik.Margin = new Padding(4, 0, 4, 8);
            baslik.Name = "baslik";
            baslik.Gorsel = Properties.Resources.bilet;
            baslik.Size = new Size(200, 40);
            baslik.TabIndex = 0;
            // 
            // kartKoltuk
            // 
            kartKoltuk.Controls.Add(koltukPlani);
            kartKoltuk.Controls.Add(lblKoltukBaslik);
            kartKoltuk.Dock = DockStyle.Fill;
            kartKoltuk.Margin = new Padding(0, 0, 0, 8);
            kartKoltuk.Padding = new Padding(20, 12, 20, 14);
            kartKoltuk.Name = "kartKoltuk";
            kartKoltuk.Size = new Size(200, 40);
            kartKoltuk.TabIndex = 1;
            // 
            // koltukPlani
            // 
            koltukPlani.Dock = DockStyle.Fill;
            koltukPlani.Name = "koltukPlani";
            koltukPlani.Size = new Size(200, 40);
            koltukPlani.TabIndex = 0;
            koltukPlani.KoltukSecildi += koltukPlani_KoltukSecildi;
            // 
            // lblKoltukBaslik
            // 
            lblKoltukBaslik.Appearance.Font = new Font("Segoe UI Semibold", 12F);
            lblKoltukBaslik.Appearance.Options.UseFont = true;
            lblKoltukBaslik.Appearance.ForeColor = Tema.Metin;
            lblKoltukBaslik.Appearance.Options.UseForeColor = true;
            lblKoltukBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblKoltukBaslik.Dock = DockStyle.Top;
            lblKoltukBaslik.Name = "lblKoltukBaslik";
            lblKoltukBaslik.Size = new Size(1000, 28);
            lblKoltukBaslik.TabIndex = 1;
            lblKoltukBaslik.Text = "Koltuk seçimi";
            // 
            // kartYolcu
            // 
            kartYolcu.Controls.Add(tlpYolcu);
            kartYolcu.Dock = DockStyle.Fill;
            kartYolcu.Margin = new Padding(0, 0, 8, 0);
            kartYolcu.Padding = new Padding(20, 12, 8, 14);
            kartYolcu.Name = "kartYolcu";
            kartYolcu.Size = new Size(200, 40);
            kartYolcu.TabIndex = 2;
            // 
            // tlpYolcu
            // 
            tlpYolcu.ColumnCount = 3;
            tlpYolcu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpYolcu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpYolcu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpYolcu.Controls.Add(lblYolcuBaslik, 0, 0);
            tlpYolcu.Controls.Add(lblAd, 0, 1);
            tlpYolcu.Controls.Add(lblSoyad, 1, 1);
            tlpYolcu.Controls.Add(lblTc, 2, 1);
            tlpYolcu.Controls.Add(txtAd, 0, 2);
            tlpYolcu.Controls.Add(txtSoyad, 1, 2);
            tlpYolcu.Controls.Add(txtTc, 2, 2);
            tlpYolcu.Controls.Add(lblTelefon, 0, 4);
            tlpYolcu.Controls.Add(lblCinsiyet, 1, 4);
            tlpYolcu.Controls.Add(lblTur, 2, 4);
            tlpYolcu.Controls.Add(txtTelefon, 0, 5);
            tlpYolcu.Controls.Add(cmbCinsiyet, 1, 5);
            tlpYolcu.Controls.Add(cmbIndirim, 2, 5);
            tlpYolcu.SetColumnSpan(lblYolcuBaslik, 3);
            tlpYolcu.RowCount = 7;
            tlpYolcu.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpYolcu.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpYolcu.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpYolcu.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
            tlpYolcu.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpYolcu.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpYolcu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpYolcu.Dock = DockStyle.Fill;
            tlpYolcu.Name = "tlpYolcu";
            tlpYolcu.Size = new Size(200, 40);
            tlpYolcu.TabIndex = 0;
            // 
            // lblYolcuBaslik
            // 
            lblYolcuBaslik.Appearance.Font = new Font("Segoe UI Semibold", 12F);
            lblYolcuBaslik.Appearance.Options.UseFont = true;
            lblYolcuBaslik.Appearance.ForeColor = Tema.Metin;
            lblYolcuBaslik.Appearance.Options.UseForeColor = true;
            lblYolcuBaslik.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblYolcuBaslik.Appearance.Options.UseTextOptions = true;
            lblYolcuBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblYolcuBaslik.Dock = DockStyle.Fill;
            lblYolcuBaslik.Margin = new Padding(0);
            lblYolcuBaslik.Name = "lblYolcuBaslik";
            lblYolcuBaslik.Size = new Size(200, 40);
            lblYolcuBaslik.TabIndex = 0;
            lblYolcuBaslik.Text = "Yolcu bilgileri";
            // 
            // lblAd
            // 
            lblAd.Appearance.Font = new Font("Segoe UI", 9F);
            lblAd.Appearance.Options.UseFont = true;
            lblAd.Appearance.ForeColor = Tema.MetinSoluk;
            lblAd.Appearance.Options.UseForeColor = true;
            lblAd.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblAd.Appearance.Options.UseTextOptions = true;
            lblAd.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblAd.Dock = DockStyle.Fill;
            lblAd.Margin = new Padding(0);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(200, 40);
            lblAd.TabIndex = 1;
            lblAd.Text = "Ad";
            // 
            // lblSoyad
            // 
            lblSoyad.Appearance.Font = new Font("Segoe UI", 9F);
            lblSoyad.Appearance.Options.UseFont = true;
            lblSoyad.Appearance.ForeColor = Tema.MetinSoluk;
            lblSoyad.Appearance.Options.UseForeColor = true;
            lblSoyad.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblSoyad.Appearance.Options.UseTextOptions = true;
            lblSoyad.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblSoyad.Dock = DockStyle.Fill;
            lblSoyad.Margin = new Padding(0);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(200, 40);
            lblSoyad.TabIndex = 2;
            lblSoyad.Text = "Soyad";
            // 
            // lblTc
            // 
            lblTc.Appearance.Font = new Font("Segoe UI", 9F);
            lblTc.Appearance.Options.UseFont = true;
            lblTc.Appearance.ForeColor = Tema.MetinSoluk;
            lblTc.Appearance.Options.UseForeColor = true;
            lblTc.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblTc.Appearance.Options.UseTextOptions = true;
            lblTc.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblTc.Dock = DockStyle.Fill;
            lblTc.Margin = new Padding(0);
            lblTc.Name = "lblTc";
            lblTc.Size = new Size(200, 40);
            lblTc.TabIndex = 3;
            lblTc.Text = "TC Kimlik No";
            // 
            // txtAd
            // 
            txtAd.Dock = DockStyle.Fill;
            txtAd.Margin = new Padding(0, 0, 12, 0);
            txtAd.Name = "txtAd";
            txtAd.Properties.AutoHeight = false;
            txtAd.Size = new Size(200, 40);
            txtAd.TabIndex = 4;
            // 
            // txtSoyad
            // 
            txtSoyad.Dock = DockStyle.Fill;
            txtSoyad.Margin = new Padding(0, 0, 12, 0);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Properties.AutoHeight = false;
            txtSoyad.Size = new Size(200, 40);
            txtSoyad.TabIndex = 5;
            // 
            // txtTc
            // 
            txtTc.Dock = DockStyle.Fill;
            txtTc.Margin = new Padding(0, 0, 12, 0);
            txtTc.Name = "txtTc";
            txtTc.Properties.AutoHeight = false;
            txtTc.Properties.MaxLength = 11;
            txtTc.Properties.NullValuePrompt = "11 haneli";
            txtTc.Size = new Size(200, 40);
            txtTc.TabIndex = 6;
            // 
            // lblTelefon
            // 
            lblTelefon.Appearance.Font = new Font("Segoe UI", 9F);
            lblTelefon.Appearance.Options.UseFont = true;
            lblTelefon.Appearance.ForeColor = Tema.MetinSoluk;
            lblTelefon.Appearance.Options.UseForeColor = true;
            lblTelefon.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblTelefon.Appearance.Options.UseTextOptions = true;
            lblTelefon.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblTelefon.Dock = DockStyle.Fill;
            lblTelefon.Margin = new Padding(0);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(200, 40);
            lblTelefon.TabIndex = 7;
            lblTelefon.Text = "Telefon";
            // 
            // lblCinsiyet
            // 
            lblCinsiyet.Appearance.Font = new Font("Segoe UI", 9F);
            lblCinsiyet.Appearance.Options.UseFont = true;
            lblCinsiyet.Appearance.ForeColor = Tema.MetinSoluk;
            lblCinsiyet.Appearance.Options.UseForeColor = true;
            lblCinsiyet.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblCinsiyet.Appearance.Options.UseTextOptions = true;
            lblCinsiyet.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblCinsiyet.Dock = DockStyle.Fill;
            lblCinsiyet.Margin = new Padding(0);
            lblCinsiyet.Name = "lblCinsiyet";
            lblCinsiyet.Size = new Size(200, 40);
            lblCinsiyet.TabIndex = 8;
            lblCinsiyet.Text = "Cinsiyet";
            // 
            // lblTur
            // 
            lblTur.Appearance.Font = new Font("Segoe UI", 9F);
            lblTur.Appearance.Options.UseFont = true;
            lblTur.Appearance.ForeColor = Tema.MetinSoluk;
            lblTur.Appearance.Options.UseForeColor = true;
            lblTur.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblTur.Appearance.Options.UseTextOptions = true;
            lblTur.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblTur.Dock = DockStyle.Fill;
            lblTur.Margin = new Padding(0);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(200, 40);
            lblTur.TabIndex = 9;
            lblTur.Text = "Bilet türü";
            // 
            // txtTelefon
            // 
            txtTelefon.Dock = DockStyle.Fill;
            txtTelefon.Margin = new Padding(0, 0, 12, 0);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Properties.AutoHeight = false;
            txtTelefon.Size = new Size(200, 40);
            txtTelefon.TabIndex = 10;
            // 
            // cmbCinsiyet
            // 
            cmbCinsiyet.Dock = DockStyle.Fill;
            cmbCinsiyet.Margin = new Padding(0, 0, 12, 0);
            cmbCinsiyet.Name = "cmbCinsiyet";
            cmbCinsiyet.Properties.AutoHeight = false;
            cmbCinsiyet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbCinsiyet.Size = new Size(200, 40);
            cmbCinsiyet.TabIndex = 11;
            // 
            // cmbIndirim
            // 
            cmbIndirim.Dock = DockStyle.Fill;
            cmbIndirim.Margin = new Padding(0, 0, 12, 0);
            cmbIndirim.Name = "cmbIndirim";
            cmbIndirim.Properties.AutoHeight = false;
            cmbIndirim.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbIndirim.Size = new Size(200, 40);
            cmbIndirim.TabIndex = 12;
            // 
            // kartOzet
            // 
            kartOzet.Controls.Add(lblUcret);
            kartOzet.Controls.Add(lblKoltuk);
            kartOzet.Controls.Add(lblOzetBaslik);
            kartOzet.Controls.Add(btnSat);
            kartOzet.Dock = DockStyle.Fill;
            kartOzet.Margin = new Padding(0);
            kartOzet.Padding = new Padding(20, 12, 20, 20);
            kartOzet.Name = "kartOzet";
            kartOzet.Size = new Size(200, 40);
            kartOzet.TabIndex = 3;
            // 
            // lblUcret
            // 
            lblUcret.Appearance.Font = new Font("Segoe UI Semibold", 24F);
            lblUcret.Appearance.Options.UseFont = true;
            lblUcret.Appearance.ForeColor = Tema.Birincil;
            lblUcret.Appearance.Options.UseForeColor = true;
            lblUcret.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblUcret.Appearance.Options.UseTextOptions = true;
            lblUcret.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblUcret.Dock = DockStyle.Fill;
            lblUcret.Name = "lblUcret";
            lblUcret.Size = new Size(200, 40);
            lblUcret.TabIndex = 0;
            lblUcret.Text = "0,00 ₺";
            // 
            // lblKoltuk
            // 
            lblKoltuk.Appearance.Font = new Font("Segoe UI", 10F);
            lblKoltuk.Appearance.Options.UseFont = true;
            lblKoltuk.Appearance.ForeColor = Tema.MetinSoluk;
            lblKoltuk.Appearance.Options.UseForeColor = true;
            lblKoltuk.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblKoltuk.Appearance.Options.UseTextOptions = true;
            lblKoltuk.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblKoltuk.Dock = DockStyle.Top;
            lblKoltuk.Name = "lblKoltuk";
            lblKoltuk.Size = new Size(270, 28);
            lblKoltuk.TabIndex = 1;
            lblKoltuk.Text = "Koltuk seçilmedi";
            // 
            // lblOzetBaslik
            // 
            lblOzetBaslik.Appearance.Font = new Font("Segoe UI Semibold", 12F);
            lblOzetBaslik.Appearance.Options.UseFont = true;
            lblOzetBaslik.Appearance.ForeColor = Tema.Metin;
            lblOzetBaslik.Appearance.Options.UseForeColor = true;
            lblOzetBaslik.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblOzetBaslik.Appearance.Options.UseTextOptions = true;
            lblOzetBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblOzetBaslik.Dock = DockStyle.Top;
            lblOzetBaslik.Name = "lblOzetBaslik";
            lblOzetBaslik.Size = new Size(270, 32);
            lblOzetBaslik.TabIndex = 2;
            lblOzetBaslik.Text = "Ödenecek tutar";
            // 
            // btnSat
            // 
            btnSat.Dock = DockStyle.Bottom;
            btnSat.Name = "btnSat";
            btnSat.Simge = Ikon.Onay;
            btnSat.Size = new Size(270, 46);
            btnSat.TabIndex = 3;
            btnSat.Text = "Satışı Tamamla";
            btnSat.Click += btnSat_Click;
            // 
            // BiletSatisForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1100, 720);
            Controls.Add(tlpKok);
            MinimumSize = new Size(960, 680);
            StartPosition = FormStartPosition.CenterParent;
            Name = "BiletSatisForm";
            Text = "Bilet Satışı";
            tlpKok.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)baslik).EndInit();
            ((System.ComponentModel.ISupportInitialize)kartKoltuk).EndInit();
            kartKoltuk.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)koltukPlani).EndInit();
            ((System.ComponentModel.ISupportInitialize)kartYolcu).EndInit();
            kartYolcu.ResumeLayout(false);
            tlpYolcu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTc.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbIndirim.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)kartOzet).EndInit();
            kartOzet.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpKok;
        private SayfaBasligi baslik;
        private MateryalKart kartKoltuk;
        private KoltukPlani koltukPlani;
        private DevExpress.XtraEditors.LabelControl lblKoltukBaslik;
        private MateryalKart kartYolcu;
        private TableLayoutPanel tlpYolcu;
        private DevExpress.XtraEditors.LabelControl lblYolcuBaslik;
        private DevExpress.XtraEditors.LabelControl lblAd;
        private DevExpress.XtraEditors.LabelControl lblSoyad;
        private DevExpress.XtraEditors.LabelControl lblTc;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.TextEdit txtSoyad;
        private DevExpress.XtraEditors.TextEdit txtTc;
        private DevExpress.XtraEditors.LabelControl lblTelefon;
        private DevExpress.XtraEditors.LabelControl lblCinsiyet;
        private DevExpress.XtraEditors.LabelControl lblTur;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraEditors.ComboBoxEdit cmbCinsiyet;
        private DevExpress.XtraEditors.LookUpEdit cmbIndirim;
        private MateryalKart kartOzet;
        private DevExpress.XtraEditors.LabelControl lblUcret;
        private DevExpress.XtraEditors.LabelControl lblKoltuk;
        private DevExpress.XtraEditors.LabelControl lblOzetBaslik;
        private MateryalButon btnSat;
    }
}
