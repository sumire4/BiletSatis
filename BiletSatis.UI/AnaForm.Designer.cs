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
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            lblKalkis = new DevExpress.XtraEditors.LabelControl();
            cmbKalkis = new DevExpress.XtraEditors.LookUpEdit();
            lblVaris = new DevExpress.XtraEditors.LabelControl();
            cmbVaris = new DevExpress.XtraEditors.LookUpEdit();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            dtTarih = new DevExpress.XtraEditors.DateEdit();
            btnAra = new DevExpress.XtraEditors.SimpleButton();
            txtAi = new DevExpress.XtraEditors.TextEdit();
            btnAi = new DevExpress.XtraEditors.SimpleButton();
            pnlAlt = new DevExpress.XtraEditors.PanelControl();
            btnSat = new DevExpress.XtraEditors.SimpleButton();
            btnYonetim = new DevExpress.XtraEditors.SimpleButton();
            btnCikis = new DevExpress.XtraEditors.SimpleButton();
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            btnBiletler = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbKalkis.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbVaris.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(898, 10);
            pnlUst.TabIndex = 0;
            // 
            // lblKalkis
            // 
            lblKalkis.Location = new Point(85, 197);
            lblKalkis.Name = "lblKalkis";
            lblKalkis.Size = new Size(32, 16);
            lblKalkis.TabIndex = 0;
            lblKalkis.Text = "Kalkış";
            // 
            // cmbKalkis
            // 
            cmbKalkis.Location = new Point(138, 194);
            cmbKalkis.Name = "cmbKalkis";
            cmbKalkis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbKalkis.Size = new Size(156, 22);
            cmbKalkis.TabIndex = 1;
            // 
            // lblVaris
            // 
            lblVaris.Location = new Point(85, 219);
            lblVaris.Name = "lblVaris";
            lblVaris.Size = new Size(29, 16);
            lblVaris.TabIndex = 2;
            lblVaris.Text = "Varış";
            // 
            // cmbVaris
            // 
            cmbVaris.Location = new Point(138, 222);
            cmbVaris.Name = "cmbVaris";
            cmbVaris.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbVaris.Size = new Size(156, 22);
            cmbVaris.TabIndex = 3;
            // 
            // lblTarih
            // 
            lblTarih.Location = new Point(84, 271);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(30, 16);
            lblTarih.TabIndex = 4;
            lblTarih.Text = "Tarih";
            // 
            // dtTarih
            // 
            dtTarih.EditValue = null;
            dtTarih.Location = new Point(138, 268);
            dtTarih.Name = "dtTarih";
            dtTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Size = new Size(156, 22);
            dtTarih.TabIndex = 5;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(147, 314);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(118, 36);
            btnAra.TabIndex = 6;
            btnAra.Text = "Sefer Ara";
            btnAra.Click += btnAra_Click;
            // 
            // txtAi
            // 
            txtAi.Location = new Point(408, 216);
            txtAi.Name = "txtAi";
            txtAi.Properties.NullValuePrompt = "Yapay zekaya yazın: örn. yarın İstanbul'dan Ankara'ya en ucuz bilet";
            txtAi.Size = new Size(156, 22);
            txtAi.TabIndex = 7;
            // 
            // btnAi
            // 
            btnAi.Location = new Point(428, 271);
            btnAi.Name = "btnAi";
            btnAi.Size = new Size(118, 36);
            btnAi.TabIndex = 8;
            btnAi.Text = "Yapay Zeka ile Ara";
            btnAi.Click += btnAi_Click;
            // 
            // pnlAlt
            // 
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Location = new Point(0, 489);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(898, 31);
            pnlAlt.TabIndex = 9;
            // 
            // btnSat
            // 
            btnSat.Location = new Point(641, 177);
            btnSat.Name = "btnSat";
            btnSat.Size = new Size(118, 36);
            btnSat.TabIndex = 0;
            btnSat.Text = "Bilet Sat";
            btnSat.Click += btnSat_Click;
            // 
            // btnYonetim
            // 
            btnYonetim.Location = new Point(641, 225);
            btnYonetim.Name = "btnYonetim";
            btnYonetim.Size = new Size(118, 36);
            btnYonetim.TabIndex = 10;
            btnYonetim.Text = "Sefer Yönetimi";
            btnYonetim.Click += btnYonetim_Click;
            // 
            // btnCikis
            // 
            btnCikis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCikis.Location = new Point(739, 271);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(118, 36);
            btnCikis.TabIndex = 11;
            btnCikis.Text = "Oturumu Kapat";
            btnCikis.Click += btnCikis_Click;
            // 
            // gridControl1
            // 
            gridControl1.Dock = DockStyle.Fill;
            gridControl1.Location = new Point(0, 0);
            gridControl1.MainView = gridView1;
            gridControl1.Name = "gridControl1";
            gridControl1.Size = new Size(898, 520);
            gridControl1.TabIndex = 12;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            // 
            // btnBiletler
            // 
            btnBiletler.Location = new Point(627, 313);
            btnBiletler.Name = "btnBiletler";
            btnBiletler.Size = new Size(118, 36);
            btnBiletler.TabIndex = 13;
            btnBiletler.Text = "Satılan Biletler";
            btnBiletler.Click += btnBiletler_Click;
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(898, 520);
            Controls.Add(btnBiletler);
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
            Controls.Add(btnCikis);
            Controls.Add(btnYonetim);
            Controls.Add(btnSat);
            Controls.Add(btnAi);
            Controls.Add(txtAi);
            Controls.Add(btnAra);
            Controls.Add(dtTarih);
            Controls.Add(lblTarih);
            Controls.Add(cmbVaris);
            Controls.Add(lblVaris);
            Controls.Add(cmbKalkis);
            Controls.Add(lblKalkis);
            Controls.Add(gridControl1);
            MinimumSize = new Size(900, 560);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AnaForm";
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbKalkis.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbVaris.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblKalkis;
        private DevExpress.XtraEditors.LookUpEdit cmbKalkis;
        private DevExpress.XtraEditors.LabelControl lblVaris;
        private DevExpress.XtraEditors.LookUpEdit cmbVaris;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.SimpleButton btnAra;
        private DevExpress.XtraEditors.TextEdit txtAi;
        private DevExpress.XtraEditors.SimpleButton btnAi;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.SimpleButton btnSat;
        private DevExpress.XtraEditors.SimpleButton btnYonetim;
        private DevExpress.XtraEditors.SimpleButton btnCikis;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.SimpleButton btnBiletler;
    }
}