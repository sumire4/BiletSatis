namespace BiletSatis.UI
{
    partial class AnaForm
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
            tlpIcerik = new TableLayoutPanel();
            baslik = new YolBasligi();
            kartArama = new MateryalKart();
            tlpArama = new TableLayoutPanel();
            lblKalkis = new DevExpress.XtraEditors.LabelControl();
            lblVaris = new DevExpress.XtraEditors.LabelControl();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            cmbKalkis = new DevExpress.XtraEditors.LookUpEdit();
            cmbVaris = new DevExpress.XtraEditors.LookUpEdit();
            dtTarih = new DevExpress.XtraEditors.DateEdit();
            btnAra = new MateryalButon();
            txtAi = new DevExpress.XtraEditors.TextEdit();
            btnAi = new MateryalButon();
            kartListe = new MateryalKart();
            tlpListe = new TableLayoutPanel();
            lblListe = new DevExpress.XtraEditors.LabelControl();
            btnSat = new MateryalButon();
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            pnlMenu = new RenkliPanel();
            lblMarka = new DevExpress.XtraEditors.LabelControl();
            picProfil = new PictureBox();
            lblPersonel = new DevExpress.XtraEditors.LabelControl();
            lblRol = new DevExpress.XtraEditors.LabelControl();
            btnBiletler = new MateryalButon();
            btnYonetim = new MateryalButon();
            btnCikis = new MateryalButon();
            tlpIcerik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)baslik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kartArama).BeginInit();
            kartArama.SuspendLayout();
            tlpArama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbKalkis.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbVaris.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kartListe).BeginInit();
            kartListe.SuspendLayout();
            tlpListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlMenu).BeginInit();
            pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProfil).BeginInit();
            SuspendLayout();
            // 
            // tlpIcerik
            // 
            tlpIcerik.ColumnCount = 1;
            tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpIcerik.Controls.Add(baslik, 0, 0);
            tlpIcerik.Controls.Add(kartArama, 0, 1);
            tlpIcerik.Controls.Add(kartListe, 0, 2);
            tlpIcerik.RowCount = 3;
            tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));
            tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Absolute, 166F));
            tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpIcerik.Dock = DockStyle.Fill;
            tlpIcerik.Padding = new Padding(16);
            tlpIcerik.Name = "tlpIcerik";
            tlpIcerik.Size = new Size(970, 760);
            tlpIcerik.TabIndex = 0;
            // 
            // baslik
            // 
            baslik.Dock = DockStyle.Fill;
            baslik.Margin = new Padding(4, 0, 4, 8);
            baslik.Name = "baslik";
            baslik.Gorsel = Properties.Resources.otobus_yol;
            baslik.Size = new Size(200, 40);
            baslik.TabIndex = 0;
            // 
            // kartArama
            // 
            kartArama.Controls.Add(tlpArama);
            kartArama.Dock = DockStyle.Fill;
            kartArama.Margin = new Padding(0, 0, 0, 8);
            kartArama.Padding = new Padding(20, 14, 20, 18);
            kartArama.Name = "kartArama";
            kartArama.Size = new Size(200, 40);
            kartArama.TabIndex = 1;
            // 
            // tlpArama
            // 
            tlpArama.ColumnCount = 4;
            tlpArama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpArama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpArama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpArama.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            tlpArama.Controls.Add(lblKalkis, 0, 0);
            tlpArama.Controls.Add(lblVaris, 1, 0);
            tlpArama.Controls.Add(lblTarih, 2, 0);
            tlpArama.Controls.Add(cmbKalkis, 0, 1);
            tlpArama.Controls.Add(cmbVaris, 1, 1);
            tlpArama.Controls.Add(dtTarih, 2, 1);
            tlpArama.Controls.Add(btnAra, 3, 1);
            tlpArama.Controls.Add(txtAi, 0, 3);
            tlpArama.Controls.Add(btnAi, 3, 3);
            tlpArama.SetColumnSpan(txtAi, 3);
            tlpArama.RowCount = 5;
            tlpArama.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpArama.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpArama.RowStyles.Add(new RowStyle(SizeType.Absolute, 14F));
            tlpArama.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpArama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpArama.Dock = DockStyle.Fill;
            tlpArama.Name = "tlpArama";
            tlpArama.Size = new Size(200, 40);
            tlpArama.TabIndex = 0;
            // 
            // lblKalkis
            // 
            lblKalkis.Appearance.Font = new Font("Segoe UI", 9F);
            lblKalkis.Appearance.Options.UseFont = true;
            lblKalkis.Appearance.ForeColor = Tema.MetinSoluk;
            lblKalkis.Appearance.Options.UseForeColor = true;
            lblKalkis.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblKalkis.Appearance.Options.UseTextOptions = true;
            lblKalkis.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblKalkis.Dock = DockStyle.Fill;
            lblKalkis.Margin = new Padding(0);
            lblKalkis.Name = "lblKalkis";
            lblKalkis.Size = new Size(200, 40);
            lblKalkis.TabIndex = 0;
            lblKalkis.Text = "Kalkış";
            // 
            // lblVaris
            // 
            lblVaris.Appearance.Font = new Font("Segoe UI", 9F);
            lblVaris.Appearance.Options.UseFont = true;
            lblVaris.Appearance.ForeColor = Tema.MetinSoluk;
            lblVaris.Appearance.Options.UseForeColor = true;
            lblVaris.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblVaris.Appearance.Options.UseTextOptions = true;
            lblVaris.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblVaris.Dock = DockStyle.Fill;
            lblVaris.Margin = new Padding(0);
            lblVaris.Name = "lblVaris";
            lblVaris.Size = new Size(200, 40);
            lblVaris.TabIndex = 1;
            lblVaris.Text = "Varış";
            // 
            // lblTarih
            // 
            lblTarih.Appearance.Font = new Font("Segoe UI", 9F);
            lblTarih.Appearance.Options.UseFont = true;
            lblTarih.Appearance.ForeColor = Tema.MetinSoluk;
            lblTarih.Appearance.Options.UseForeColor = true;
            lblTarih.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblTarih.Appearance.Options.UseTextOptions = true;
            lblTarih.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblTarih.Dock = DockStyle.Fill;
            lblTarih.Margin = new Padding(0);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(200, 40);
            lblTarih.TabIndex = 2;
            lblTarih.Text = "Tarih";
            // 
            // cmbKalkis
            // 
            cmbKalkis.Dock = DockStyle.Fill;
            cmbKalkis.Margin = new Padding(0, 0, 12, 0);
            cmbKalkis.Name = "cmbKalkis";
            cmbKalkis.Properties.AutoHeight = false;
            cmbKalkis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbKalkis.Size = new Size(200, 40);
            cmbKalkis.TabIndex = 3;
            // 
            // cmbVaris
            // 
            cmbVaris.Dock = DockStyle.Fill;
            cmbVaris.Margin = new Padding(0, 0, 12, 0);
            cmbVaris.Name = "cmbVaris";
            cmbVaris.Properties.AutoHeight = false;
            cmbVaris.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbVaris.Size = new Size(200, 40);
            cmbVaris.TabIndex = 4;
            // 
            // dtTarih
            // 
            dtTarih.EditValue = null;
            dtTarih.Dock = DockStyle.Fill;
            dtTarih.Margin = new Padding(0, 0, 12, 0);
            dtTarih.Name = "dtTarih";
            dtTarih.Properties.AutoHeight = false;
            dtTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Size = new Size(200, 40);
            dtTarih.TabIndex = 5;
            // 
            // btnAra
            // 
            btnAra.Dock = DockStyle.Fill;
            btnAra.Margin = new Padding(0);
            btnAra.Name = "btnAra";
            btnAra.Simge = Ikon.Ara;
            btnAra.Size = new Size(200, 40);
            btnAra.TabIndex = 6;
            btnAra.Text = "Sefer Ara";
            btnAra.Click += btnAra_Click;
            // 
            // txtAi
            // 
            txtAi.Dock = DockStyle.Fill;
            txtAi.Margin = new Padding(0, 0, 12, 0);
            txtAi.Name = "txtAi";
            txtAi.Properties.AutoHeight = false;
            txtAi.Properties.NullValuePrompt = "Yapay zekaya yazın: örn. yarın İstanbul'dan Ankara'ya en ucuz bilet";
            txtAi.Size = new Size(200, 40);
            txtAi.TabIndex = 7;
            // 
            // btnAi
            // 
            btnAi.Dock = DockStyle.Fill;
            btnAi.Margin = new Padding(0);
            btnAi.Name = "btnAi";
            btnAi.Simge = Ikon.YapayZeka;
            btnAi.Tur = ButonTuru.Ikincil;
            btnAi.Size = new Size(200, 40);
            btnAi.TabIndex = 8;
            btnAi.Text = "Yapay Zeka ile Ara";
            btnAi.Click += btnAi_Click;
            // 
            // kartListe
            // 
            kartListe.Controls.Add(tlpListe);
            kartListe.Dock = DockStyle.Fill;
            kartListe.Margin = new Padding(0);
            kartListe.Padding = new Padding(20, 14, 20, 18);
            kartListe.Name = "kartListe";
            kartListe.Size = new Size(200, 40);
            kartListe.TabIndex = 2;
            // 
            // tlpListe
            // 
            tlpListe.ColumnCount = 2;
            tlpListe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpListe.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            tlpListe.Controls.Add(lblListe, 0, 0);
            tlpListe.Controls.Add(btnSat, 1, 0);
            tlpListe.Controls.Add(gridControl1, 0, 2);
            tlpListe.SetColumnSpan(gridControl1, 2);
            tlpListe.RowCount = 3;
            tlpListe.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpListe.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            tlpListe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpListe.Dock = DockStyle.Fill;
            tlpListe.Name = "tlpListe";
            tlpListe.Size = new Size(200, 40);
            tlpListe.TabIndex = 0;
            // 
            // lblListe
            // 
            lblListe.Appearance.Font = new Font("Segoe UI Semibold", 12F);
            lblListe.Appearance.Options.UseFont = true;
            lblListe.Appearance.ForeColor = Tema.Metin;
            lblListe.Appearance.Options.UseForeColor = true;
            lblListe.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblListe.Appearance.Options.UseTextOptions = true;
            lblListe.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblListe.Dock = DockStyle.Fill;
            lblListe.Margin = new Padding(0);
            lblListe.Name = "lblListe";
            lblListe.Size = new Size(200, 40);
            lblListe.TabIndex = 0;
            lblListe.Text = "Seferler";
            // 
            // btnSat
            // 
            btnSat.Dock = DockStyle.Fill;
            btnSat.Margin = new Padding(0);
            btnSat.Name = "btnSat";
            btnSat.Simge = Ikon.Bilet;
            btnSat.Size = new Size(200, 40);
            btnSat.TabIndex = 1;
            btnSat.Text = "Bilet Sat";
            btnSat.Click += btnSat_Click;
            // 
            // gridControl1
            // 
            gridControl1.MainView = gridView1;
            gridControl1.Dock = DockStyle.Fill;
            gridControl1.Margin = new Padding(0);
            gridControl1.Name = "gridControl1";
            gridControl1.Size = new Size(200, 40);
            gridControl1.TabIndex = 2;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            // 
            // pnlMenu
            // 
            pnlMenu.Controls.Add(lblMarka);
            pnlMenu.Controls.Add(picProfil);
            pnlMenu.Controls.Add(lblPersonel);
            pnlMenu.Controls.Add(lblRol);
            pnlMenu.Controls.Add(btnBiletler);
            pnlMenu.Controls.Add(btnYonetim);
            pnlMenu.Controls.Add(btnCikis);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Renk = Tema.Lacivert;
            pnlMenu.Size = new Size(230, 760);
            pnlMenu.TabIndex = 1;
            // 
            // lblMarka
            // 
            lblMarka.Appearance.Font = new Font("Segoe UI Semibold", 14F);
            lblMarka.Appearance.Options.UseFont = true;
            lblMarka.Appearance.ForeColor = Color.White;
            lblMarka.Appearance.Options.UseForeColor = true;
            lblMarka.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblMarka.Location = new Point(16, 22);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new Size(204, 30);
            lblMarka.TabIndex = 0;
            lblMarka.Text = "OTOBÜS BİLETİ";
            // 
            // picProfil
            // 
            picProfil.Location = new Point(65, 76);
            picProfil.Name = "picProfil";
            picProfil.Image = Properties.Resources.gorevli;
            picProfil.SizeMode = PictureBoxSizeMode.Zoom;
            picProfil.Size = new Size(100, 100);
            picProfil.TabIndex = 1;
            picProfil.TabStop = false;
            // 
            // lblPersonel
            // 
            lblPersonel.Appearance.Font = new Font("Segoe UI Semibold", 11F);
            lblPersonel.Appearance.Options.UseFont = true;
            lblPersonel.Appearance.ForeColor = Color.White;
            lblPersonel.Appearance.Options.UseForeColor = true;
            lblPersonel.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblPersonel.Appearance.Options.UseTextOptions = true;
            lblPersonel.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblPersonel.Location = new Point(10, 184);
            lblPersonel.Name = "lblPersonel";
            lblPersonel.Size = new Size(210, 26);
            lblPersonel.TabIndex = 2;
            lblPersonel.Text = "Personel";
            // 
            // lblRol
            // 
            lblRol.Appearance.Font = new Font("Segoe UI", 9F);
            lblRol.Appearance.Options.UseFont = true;
            lblRol.Appearance.ForeColor = Color.FromArgb(176, 190, 201);
            lblRol.Appearance.Options.UseForeColor = true;
            lblRol.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblRol.Appearance.Options.UseTextOptions = true;
            lblRol.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblRol.Location = new Point(10, 210);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(210, 22);
            lblRol.TabIndex = 3;
            lblRol.Text = "Rol";
            // 
            // btnBiletler
            // 
            btnBiletler.Location = new Point(12, 256);
            btnBiletler.Name = "btnBiletler";
            btnBiletler.Simge = Ikon.Bilet;
            btnBiletler.Tur = ButonTuru.Menu;
            btnBiletler.Size = new Size(206, 44);
            btnBiletler.TabIndex = 4;
            btnBiletler.Text = "Satılan Biletler";
            btnBiletler.Click += btnBiletler_Click;
            // 
            // btnYonetim
            // 
            btnYonetim.Location = new Point(12, 304);
            btnYonetim.Name = "btnYonetim";
            btnYonetim.Simge = Ikon.Otobus;
            btnYonetim.Tur = ButonTuru.Menu;
            btnYonetim.Size = new Size(206, 44);
            btnYonetim.TabIndex = 5;
            btnYonetim.Text = "Sefer Yönetimi";
            btnYonetim.Click += btnYonetim_Click;
            // 
            // btnCikis
            // 
            btnCikis.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCikis.Location = new Point(12, 700);
            btnCikis.Name = "btnCikis";
            btnCikis.Simge = Ikon.Cikis;
            btnCikis.Tur = ButonTuru.Menu;
            btnCikis.Size = new Size(206, 44);
            btnCikis.TabIndex = 6;
            btnCikis.Text = "Oturumu Kapat";
            btnCikis.Click += btnCikis_Click;
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1200, 760);
            Controls.Add(tlpIcerik);
            Controls.Add(pnlMenu);
            MinimumSize = new Size(1040, 660);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "AnaForm";
            Text = "Otobüs Bilet Satış";
            tlpIcerik.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)baslik).EndInit();
            ((System.ComponentModel.ISupportInitialize)kartArama).EndInit();
            kartArama.ResumeLayout(false);
            tlpArama.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)cmbKalkis.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbVaris.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)kartListe).EndInit();
            kartListe.ResumeLayout(false);
            tlpListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlMenu).EndInit();
            pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picProfil).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpIcerik;
        private YolBasligi baslik;
        private MateryalKart kartArama;
        private TableLayoutPanel tlpArama;
        private DevExpress.XtraEditors.LabelControl lblKalkis;
        private DevExpress.XtraEditors.LabelControl lblVaris;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.LookUpEdit cmbKalkis;
        private DevExpress.XtraEditors.LookUpEdit cmbVaris;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private MateryalButon btnAra;
        private DevExpress.XtraEditors.TextEdit txtAi;
        private MateryalButon btnAi;
        private MateryalKart kartListe;
        private TableLayoutPanel tlpListe;
        private DevExpress.XtraEditors.LabelControl lblListe;
        private MateryalButon btnSat;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private RenkliPanel pnlMenu;
        private DevExpress.XtraEditors.LabelControl lblMarka;
        private PictureBox picProfil;
        private DevExpress.XtraEditors.LabelControl lblPersonel;
        private DevExpress.XtraEditors.LabelControl lblRol;
        private MateryalButon btnBiletler;
        private MateryalButon btnYonetim;
        private MateryalButon btnCikis;
    }
}
