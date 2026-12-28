namespace BiletSatis.UI
{
    partial class BiletListeForm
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
            btnYenile = new MateryalButon();
            btnExcel = new MateryalButon();
            btnIptal = new MateryalButon();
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
            baslik.Baslik = "Satılan Biletler";
            baslik.Aciklama = "Satışları görüntüleyin, gerekirse iptal edin";
            baslik.Gorsel = Properties.Resources.bilet;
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
            tlpListe.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpListe.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            tlpListe.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            tlpListe.Controls.Add(lblListe, 0, 0);
            tlpListe.Controls.Add(btnYenile, 1, 0);
            tlpListe.Controls.Add(btnExcel, 2, 0);
            tlpListe.Controls.Add(btnIptal, 3, 0);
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
            lblListe.Text = "Satılan Biletler";
            // 
            // btnYenile
            // 
            btnYenile.Dock = DockStyle.Fill;
            btnYenile.Margin = new Padding(10, 0, 0, 0);
            btnYenile.Name = "btnYenile";
            btnYenile.Simge = Ikon.Yenile;
            btnYenile.Tur = ButonTuru.Ikincil;
            btnYenile.Size = new Size(200, 40);
            btnYenile.TabIndex = 1;
            btnYenile.Text = "Yenile";
            btnYenile.Click += btnYenile_Click;
            // 
            // btnExcel
            // 
            btnExcel.Dock = DockStyle.Fill;
            btnExcel.Margin = new Padding(10, 0, 0, 0);
            btnExcel.Name = "btnExcel";
            btnExcel.Simge = Ikon.Aktar;
            btnExcel.Tur = ButonTuru.Ikincil;
            btnExcel.Size = new Size(200, 40);
            btnExcel.TabIndex = 2;
            btnExcel.Text = "Excel'e Aktar";
            btnExcel.Click += btnExcel_Click;
            // 
            // btnIptal
            // 
            btnIptal.Dock = DockStyle.Fill;
            btnIptal.Margin = new Padding(10, 0, 0, 0);
            btnIptal.Name = "btnIptal";
            btnIptal.Simge = Ikon.Iptal;
            btnIptal.Tur = ButonTuru.Tehlike;
            btnIptal.Size = new Size(200, 40);
            btnIptal.TabIndex = 3;
            btnIptal.Text = "Seçili Bileti İptal Et";
            btnIptal.Click += btnIptal_Click;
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
            // BiletListeForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1080, 680);
            Controls.Add(tlpKok);
            MinimumSize = new Size(860, 520);
            StartPosition = FormStartPosition.CenterParent;
            Name = "BiletListeForm";
            Text = "Satılan Biletler";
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
        private MateryalButon btnYenile;
        private MateryalButon btnExcel;
        private MateryalButon btnIptal;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
    }
}
