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
            lblKalkis = new DevExpress.XtraEditors.LabelControl();
            cmbKalkis = new DevExpress.XtraEditors.LookUpEdit();
            lblVaris = new DevExpress.XtraEditors.LabelControl();
            cmbVaris = new DevExpress.XtraEditors.GridLookUpEdit();
            gridLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            lblOtobus = new DevExpress.XtraEditors.LabelControl();
            cmbOtobus = new DevExpress.XtraEditors.LookUpEdit();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            dtTarih = new DevExpress.XtraEditors.DateEdit();
            lblSaat = new DevExpress.XtraEditors.LabelControl();
            tmSaat = new DevExpress.XtraEditors.TimeEdit();
            lblFiyat = new DevExpress.XtraEditors.LabelControl();
            spnFiyat = new DevExpress.XtraEditors.SpinEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)cmbKalkis.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbVaris.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridLookUpEdit1View).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbOtobus.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tmSaat.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnFiyat.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblKalkis
            // 
            lblKalkis.Location = new Point(0, 0);
            lblKalkis.Name = "lblKalkis";
            lblKalkis.Size = new Size(64, 16);
            lblKalkis.TabIndex = 0;
            lblKalkis.Text = "Kalkış şehri";
            // 
            // cmbKalkis
            // 
            cmbKalkis.Location = new Point(52, 79);
            cmbKalkis.Name = "cmbKalkis";
            cmbKalkis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbKalkis.Size = new Size(156, 22);
            cmbKalkis.TabIndex = 1;
            // 
            // lblVaris
            // 
            lblVaris.Location = new Point(77, 136);
            lblVaris.Name = "lblVaris";
            lblVaris.Size = new Size(61, 16);
            lblVaris.TabIndex = 2;
            lblVaris.Text = "Varış şehri";
            // 
            // cmbVaris
            // 
            cmbVaris.Location = new Point(88, 179);
            cmbVaris.Name = "cmbVaris";
            cmbVaris.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbVaris.Properties.PopupView = gridLookUpEdit1View;
            cmbVaris.Size = new Size(156, 22);
            cmbVaris.TabIndex = 3;
            // 
            // gridLookUpEdit1View
            // 
            gridLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            gridLookUpEdit1View.Name = "gridLookUpEdit1View";
            gridLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // lblOtobus
            // 
            lblOtobus.Location = new Point(88, 237);
            lblOtobus.Name = "lblOtobus";
            lblOtobus.Size = new Size(40, 16);
            lblOtobus.TabIndex = 4;
            lblOtobus.Text = "Otobüs";
            // 
            // cmbOtobus
            // 
            cmbOtobus.Location = new Point(101, 284);
            cmbOtobus.Name = "cmbOtobus";
            cmbOtobus.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbOtobus.Size = new Size(156, 22);
            cmbOtobus.TabIndex = 5;
            // 
            // lblTarih
            // 
            lblTarih.Location = new Point(101, 350);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(30, 16);
            lblTarih.TabIndex = 6;
            lblTarih.Text = "Tarih";
            // 
            // dtTarih
            // 
            dtTarih.EditValue = null;
            dtTarih.Location = new Point(101, 405);
            dtTarih.Name = "dtTarih";
            dtTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Size = new Size(156, 22);
            dtTarih.TabIndex = 7;
            // 
            // lblSaat
            // 
            lblSaat.Location = new Point(249, 350);
            lblSaat.Name = "lblSaat";
            lblSaat.Size = new Size(26, 16);
            lblSaat.TabIndex = 9;
            lblSaat.Text = "Saat";
            // 
            // tmSaat
            // 
            tmSaat.EditValue = new DateTime(2026, 12, 23, 0, 0, 0, 0);
            tmSaat.Location = new Point(305, 132);
            tmSaat.Name = "tmSaat";
            tmSaat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            tmSaat.Size = new Size(156, 24);
            tmSaat.TabIndex = 10;
            // 
            // lblFiyat
            // 
            lblFiyat.Location = new Point(314, 185);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(85, 16);
            lblFiyat.TabIndex = 11;
            lblFiyat.Text = "Taban fiyat (₺)";
            // 
            // spnFiyat
            // 
            spnFiyat.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnFiyat.Location = new Point(314, 233);
            spnFiyat.Name = "spnFiyat";
            spnFiyat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnFiyat.Size = new Size(156, 24);
            spnFiyat.TabIndex = 12;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(325, 330);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(118, 36);
            btnKaydet.TabIndex = 13;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // SeferDuzenleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKaydet);
            Controls.Add(spnFiyat);
            Controls.Add(lblFiyat);
            Controls.Add(tmSaat);
            Controls.Add(lblSaat);
            Controls.Add(dtTarih);
            Controls.Add(lblTarih);
            Controls.Add(cmbOtobus);
            Controls.Add(lblOtobus);
            Controls.Add(cmbVaris);
            Controls.Add(lblVaris);
            Controls.Add(cmbKalkis);
            Controls.Add(lblKalkis);
            Name = "SeferDuzenleForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "SeferDuzenleForm";
            ((System.ComponentModel.ISupportInitialize)cmbKalkis.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbVaris.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridLookUpEdit1View).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbOtobus.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)tmSaat.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnFiyat.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblKalkis;
        private DevExpress.XtraEditors.LookUpEdit cmbKalkis;
        private DevExpress.XtraEditors.LabelControl lblVaris;
        private DevExpress.XtraEditors.GridLookUpEdit cmbVaris;
        private DevExpress.XtraGrid.Views.Grid.GridView gridLookUpEdit1View;
        private DevExpress.XtraEditors.LabelControl lblOtobus;
        private DevExpress.XtraEditors.LookUpEdit cmbOtobus;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.LabelControl lblSaat;
        private DevExpress.XtraEditors.TimeEdit tmSaat;
        private DevExpress.XtraEditors.LabelControl lblFiyat;
        private DevExpress.XtraEditors.SpinEdit spnFiyat;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
    }
}