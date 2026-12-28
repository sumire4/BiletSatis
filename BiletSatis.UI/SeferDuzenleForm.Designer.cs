namespace BiletSatis.UI
{
    partial class SeferDuzenleForm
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
            kartSefer = new MateryalKart();
            tlpSefer = new TableLayoutPanel();
            lblKalkis = new DevExpress.XtraEditors.LabelControl();
            lblVaris = new DevExpress.XtraEditors.LabelControl();
            cmbKalkis = new DevExpress.XtraEditors.LookUpEdit();
            cmbVaris = new DevExpress.XtraEditors.LookUpEdit();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            lblSaat = new DevExpress.XtraEditors.LabelControl();
            dtTarih = new DevExpress.XtraEditors.DateEdit();
            tmSaat = new DevExpress.XtraEditors.TimeEdit();
            lblOtobus = new DevExpress.XtraEditors.LabelControl();
            lblFiyat = new DevExpress.XtraEditors.LabelControl();
            cmbOtobus = new DevExpress.XtraEditors.LookUpEdit();
            spnFiyat = new DevExpress.XtraEditors.SpinEdit();
            btnKaydet = new MateryalButon();
            tlpKok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)baslik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kartSefer).BeginInit();
            kartSefer.SuspendLayout();
            tlpSefer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbKalkis.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbVaris.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tmSaat.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbOtobus.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnFiyat.Properties).BeginInit();
            SuspendLayout();
            // 
            // tlpKok
            // 
            tlpKok.ColumnCount = 1;
            tlpKok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpKok.Controls.Add(baslik, 0, 0);
            tlpKok.Controls.Add(kartSefer, 0, 1);
            tlpKok.RowCount = 2;
            tlpKok.RowStyles.Add(new RowStyle(SizeType.Absolute, 132F));
            tlpKok.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKok.Dock = DockStyle.Fill;
            tlpKok.Padding = new Padding(16);
            tlpKok.Name = "tlpKok";
            tlpKok.Size = new Size(680, 500);
            tlpKok.TabIndex = 0;
            // 
            // baslik
            // 
            baslik.Dock = DockStyle.Fill;
            baslik.Margin = new Padding(4, 0, 4, 8);
            baslik.Name = "baslik";
            baslik.Gorsel = Properties.Resources.otobus;
            baslik.Size = new Size(200, 40);
            baslik.TabIndex = 0;
            // 
            // kartSefer
            // 
            kartSefer.Controls.Add(tlpSefer);
            kartSefer.Dock = DockStyle.Fill;
            kartSefer.Margin = new Padding(0);
            kartSefer.Padding = new Padding(20, 12, 8, 16);
            kartSefer.Name = "kartSefer";
            kartSefer.Size = new Size(200, 40);
            kartSefer.TabIndex = 1;
            // 
            // tlpSefer
            // 
            tlpSefer.ColumnCount = 2;
            tlpSefer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpSefer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpSefer.Controls.Add(lblKalkis, 0, 0);
            tlpSefer.Controls.Add(lblVaris, 1, 0);
            tlpSefer.Controls.Add(cmbKalkis, 0, 1);
            tlpSefer.Controls.Add(cmbVaris, 1, 1);
            tlpSefer.Controls.Add(lblTarih, 0, 2);
            tlpSefer.Controls.Add(lblSaat, 1, 2);
            tlpSefer.Controls.Add(dtTarih, 0, 3);
            tlpSefer.Controls.Add(tmSaat, 1, 3);
            tlpSefer.Controls.Add(lblOtobus, 0, 4);
            tlpSefer.Controls.Add(lblFiyat, 1, 4);
            tlpSefer.Controls.Add(cmbOtobus, 0, 5);
            tlpSefer.Controls.Add(spnFiyat, 1, 5);
            tlpSefer.Controls.Add(btnKaydet, 1, 7);
            tlpSefer.RowCount = 8;
            tlpSefer.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpSefer.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpSefer.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpSefer.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpSefer.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpSefer.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpSefer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSefer.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpSefer.Dock = DockStyle.Fill;
            tlpSefer.Name = "tlpSefer";
            tlpSefer.Size = new Size(200, 40);
            tlpSefer.TabIndex = 0;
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
            lblKalkis.Text = "Kalkış şehri";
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
            lblVaris.Text = "Varış şehri";
            // 
            // cmbKalkis
            // 
            cmbKalkis.Dock = DockStyle.Fill;
            cmbKalkis.Margin = new Padding(0, 0, 12, 0);
            cmbKalkis.Name = "cmbKalkis";
            cmbKalkis.Properties.AutoHeight = false;
            cmbKalkis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbKalkis.Size = new Size(200, 40);
            cmbKalkis.TabIndex = 2;
            // 
            // cmbVaris
            // 
            cmbVaris.Dock = DockStyle.Fill;
            cmbVaris.Margin = new Padding(0, 0, 12, 0);
            cmbVaris.Name = "cmbVaris";
            cmbVaris.Properties.AutoHeight = false;
            cmbVaris.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbVaris.Size = new Size(200, 40);
            cmbVaris.TabIndex = 3;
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
            lblTarih.TabIndex = 4;
            lblTarih.Text = "Tarih";
            // 
            // lblSaat
            // 
            lblSaat.Appearance.Font = new Font("Segoe UI", 9F);
            lblSaat.Appearance.Options.UseFont = true;
            lblSaat.Appearance.ForeColor = Tema.MetinSoluk;
            lblSaat.Appearance.Options.UseForeColor = true;
            lblSaat.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblSaat.Appearance.Options.UseTextOptions = true;
            lblSaat.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblSaat.Dock = DockStyle.Fill;
            lblSaat.Margin = new Padding(0);
            lblSaat.Name = "lblSaat";
            lblSaat.Size = new Size(200, 40);
            lblSaat.TabIndex = 5;
            lblSaat.Text = "Saat";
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
            dtTarih.TabIndex = 6;
            // 
            // tmSaat
            // 
            tmSaat.EditValue = new DateTime(2026, 12, 23, 0, 0, 0, 0);
            tmSaat.Dock = DockStyle.Fill;
            tmSaat.Margin = new Padding(0, 0, 12, 0);
            tmSaat.Name = "tmSaat";
            tmSaat.Properties.AutoHeight = false;
            tmSaat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            tmSaat.Properties.MaskSettings.Set("mask", "HH:mm");
            tmSaat.Properties.UseMaskAsDisplayFormat = true;
            tmSaat.Size = new Size(200, 40);
            tmSaat.TabIndex = 7;
            // 
            // lblOtobus
            // 
            lblOtobus.Appearance.Font = new Font("Segoe UI", 9F);
            lblOtobus.Appearance.Options.UseFont = true;
            lblOtobus.Appearance.ForeColor = Tema.MetinSoluk;
            lblOtobus.Appearance.Options.UseForeColor = true;
            lblOtobus.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblOtobus.Appearance.Options.UseTextOptions = true;
            lblOtobus.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblOtobus.Dock = DockStyle.Fill;
            lblOtobus.Margin = new Padding(0);
            lblOtobus.Name = "lblOtobus";
            lblOtobus.Size = new Size(200, 40);
            lblOtobus.TabIndex = 8;
            lblOtobus.Text = "Otobüs";
            // 
            // lblFiyat
            // 
            lblFiyat.Appearance.Font = new Font("Segoe UI", 9F);
            lblFiyat.Appearance.Options.UseFont = true;
            lblFiyat.Appearance.ForeColor = Tema.MetinSoluk;
            lblFiyat.Appearance.Options.UseForeColor = true;
            lblFiyat.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblFiyat.Appearance.Options.UseTextOptions = true;
            lblFiyat.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblFiyat.Dock = DockStyle.Fill;
            lblFiyat.Margin = new Padding(0);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(200, 40);
            lblFiyat.TabIndex = 9;
            lblFiyat.Text = "Taban fiyat (₺)";
            // 
            // cmbOtobus
            // 
            cmbOtobus.Dock = DockStyle.Fill;
            cmbOtobus.Margin = new Padding(0, 0, 12, 0);
            cmbOtobus.Name = "cmbOtobus";
            cmbOtobus.Properties.AutoHeight = false;
            cmbOtobus.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbOtobus.Size = new Size(200, 40);
            cmbOtobus.TabIndex = 10;
            // 
            // spnFiyat
            // 
            spnFiyat.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnFiyat.Dock = DockStyle.Fill;
            spnFiyat.Margin = new Padding(0, 0, 12, 0);
            spnFiyat.Name = "spnFiyat";
            spnFiyat.Properties.AutoHeight = false;
            spnFiyat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnFiyat.Properties.MaskSettings.Set("mask", "n2");
            spnFiyat.Properties.UseMaskAsDisplayFormat = true;
            spnFiyat.Size = new Size(200, 40);
            spnFiyat.TabIndex = 11;
            // 
            // btnKaydet
            // 
            btnKaydet.Dock = DockStyle.Fill;
            btnKaydet.Margin = new Padding(0, 0, 12, 0);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Simge = Ikon.Onay;
            btnKaydet.Size = new Size(200, 40);
            btnKaydet.TabIndex = 12;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // SeferDuzenleForm
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(680, 500);
            Controls.Add(tlpKok);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "SeferDuzenleForm";
            Text = "Sefer Düzenle";
            tlpKok.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)baslik).EndInit();
            ((System.ComponentModel.ISupportInitialize)kartSefer).EndInit();
            kartSefer.ResumeLayout(false);
            tlpSefer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)cmbKalkis.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbVaris.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)tmSaat.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbOtobus.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnFiyat.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpKok;
        private SayfaBasligi baslik;
        private MateryalKart kartSefer;
        private TableLayoutPanel tlpSefer;
        private DevExpress.XtraEditors.LabelControl lblKalkis;
        private DevExpress.XtraEditors.LabelControl lblVaris;
        private DevExpress.XtraEditors.LookUpEdit cmbKalkis;
        private DevExpress.XtraEditors.LookUpEdit cmbVaris;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.LabelControl lblSaat;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.TimeEdit tmSaat;
        private DevExpress.XtraEditors.LabelControl lblOtobus;
        private DevExpress.XtraEditors.LabelControl lblFiyat;
        private DevExpress.XtraEditors.LookUpEdit cmbOtobus;
        private DevExpress.XtraEditors.SpinEdit spnFiyat;
        private MateryalButon btnKaydet;
    }
}
