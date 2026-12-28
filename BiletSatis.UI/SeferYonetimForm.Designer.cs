namespace BiletSatis.UI
{
    partial class SeferYonetimForm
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
            kartListe = new MateryalKart();
            tlpListe = new TableLayoutPanel();
            lblListe = new DevExpress.XtraEditors.LabelControl();
            btnSil = new MateryalButon();
            btnDuzenle = new MateryalButon();
            btnEkle = new MateryalButon();
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            tlpKok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)baslik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kartListe).BeginInit();
            kartListe.SuspendLayout();
            tlpListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // tlpKok
            // 
            tlpKok.ColumnCount = 1;
            tlpKok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpKok.Controls.Add(baslik, 0, 0);
            tlpKok.Controls.Add(kartListe, 0, 1);
            tlpKok.RowCount = 2;
            tlpKok.RowStyles.Add(new RowStyle(SizeType.Absolute, 132F));
            tlpKok.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKok.Dock = DockStyle.Fill;
            tlpKok.Padding = new Padding(16);
            tlpKok.Name = "tlpKok";
            tlpKok.Size = new Size(1080, 680);
            tlpKok.TabIndex = 0;
            // 
            // baslik
            // 
            baslik.Dock = DockStyle.Fill;
            baslik.Margin = new Padding(4, 0, 4, 8);
            baslik.Name = "baslik";
            baslik.Baslik = "Sefer Yönetimi";
            baslik.Aciklama = "Sefer ekleyin, düzenleyin veya silin";
            baslik.Gorsel = Properties.Resources.bakim;
            baslik.Size = new Size(200, 40);
            baslik.TabIndex = 0;
            // 
            // kartListe
            // 
            kartListe.Controls.Add(tlpListe);
            kartListe.Dock = DockStyle.Fill;
            kartListe.Margin = new Padding(0);
            kartListe.Padding = new Padding(20, 14, 20, 18);
            kartListe.Name = "kartListe";
            kartListe.Size = new Size(200, 40);
            kartListe.TabIndex = 1;
            // 
            // tlpListe
            // 
            tlpListe.ColumnCount = 4;
            tlpListe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpListe.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpListe.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            tlpListe.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tlpListe.Controls.Add(lblListe, 0, 0);
            tlpListe.Controls.Add(btnSil, 1, 0);
            tlpListe.Controls.Add(btnDuzenle, 2, 0);
            tlpListe.Controls.Add(btnEkle, 3, 0);
            tlpListe.Controls.Add(gridControl1, 0, 2);
            tlpListe.SetColumnSpan(gridControl1, 4);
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
            lblListe.Text = "Sefer Yönetimi";
            // 
            // btnSil
            // 
            btnSil.Dock = DockStyle.Fill;
            btnSil.Margin = new Padding(10, 0, 0, 0);
            btnSil.Name = "btnSil";
            btnSil.Simge = Ikon.Sil;
            btnSil.Tur = ButonTuru.Tehlike;
            btnSil.Size = new Size(200, 40);
            btnSil.TabIndex = 1;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Dock = DockStyle.Fill;
            btnDuzenle.Margin = new Padding(10, 0, 0, 0);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Simge = Ikon.Duzenle;
            btnDuzenle.Tur = ButonTuru.Ikincil;
            btnDuzenle.Size = new Size(200, 40);
            btnDuzenle.TabIndex = 2;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnEkle
            // 
            btnEkle.Dock = DockStyle.Fill;
            btnEkle.Margin = new Padding(10, 0, 0, 0);
            btnEkle.Name = "btnEkle";
            btnEkle.Simge = Ikon.Ekle;
            btnEkle.Size = new Size(200, 40);
            btnEkle.TabIndex = 3;
            btnEkle.Text = "Yeni Sefer";
            btnEkle.Click += btnEkle_Click;
            // 
            // gridControl1
            // 
            gridControl1.MainView = gridView1;
            gridControl1.Dock = DockStyle.Fill;
            gridControl1.Margin = new Padding(0);
            gridControl1.Name = "gridControl1";
            gridControl1.Size = new Size(200, 40);
            gridControl1.TabIndex = 4;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            // 
            // SeferYonetimForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1080, 680);
            Controls.Add(tlpKok);
            MinimumSize = new Size(860, 520);
            StartPosition = FormStartPosition.CenterParent;
            Name = "SeferYonetimForm";
            Text = "Sefer Yönetimi";
            tlpKok.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)baslik).EndInit();
            ((System.ComponentModel.ISupportInitialize)kartListe).EndInit();
            kartListe.ResumeLayout(false);
            tlpListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpKok;
        private SayfaBasligi baslik;
        private MateryalKart kartListe;
        private TableLayoutPanel tlpListe;
        private DevExpress.XtraEditors.LabelControl lblListe;
        private MateryalButon btnSil;
        private MateryalButon btnDuzenle;
        private MateryalButon btnEkle;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
    }
}
