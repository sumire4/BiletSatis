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
            pnlKoltuklar = new DevExpress.XtraEditors.XtraScrollableControl();
            lblBilgi = new DevExpress.XtraEditors.LabelControl();
            lblAd = new DevExpress.XtraEditors.LabelControl();
            txtAd = new DevExpress.XtraEditors.TextEdit();
            lblSoyad = new DevExpress.XtraEditors.LabelControl();
            txtSoyad = new DevExpress.XtraEditors.TextEdit();
            lblTc = new DevExpress.XtraEditors.LabelControl();
            txtTc = new DevExpress.XtraEditors.TextEdit();
            lblTelefon = new DevExpress.XtraEditors.LabelControl();
            txtTelefon = new DevExpress.XtraEditors.TextEdit();
            lblCinsiyet = new DevExpress.XtraEditors.LabelControl();
            cmbCinsiyet = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            lblTur = new DevExpress.XtraEditors.LabelControl();
            cmbIndirim = new DevExpress.XtraEditors.LookUpEdit();
            lblUcret = new DevExpress.XtraEditors.LabelControl();
            btnSat = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTc.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbIndirim.Properties).BeginInit();
            SuspendLayout();
            // 
            // pnlKoltuklar
            // 
            pnlKoltuklar.Location = new Point(0, 0);
            pnlKoltuklar.Name = "pnlKoltuklar";
            pnlKoltuklar.Size = new Size(94, 29);
            pnlKoltuklar.TabIndex = 0;
            // 
            // lblBilgi
            // 
            lblBilgi.Location = new Point(19, 13);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(75, 16);
            lblBilgi.TabIndex = 0;
            lblBilgi.Text = "labelControl1";
            // 
            // lblAd
            // 
            lblAd.Location = new Point(19, 35);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(15, 16);
            lblAd.TabIndex = 1;
            lblAd.Text = "Ad";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(205, 81);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(156, 22);
            txtAd.TabIndex = 2;
            // 
            // lblSoyad
            // 
            lblSoyad.Location = new Point(98, 84);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(35, 16);
            lblSoyad.TabIndex = 3;
            lblSoyad.Text = "Soyad";
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(205, 118);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(156, 22);
            txtSoyad.TabIndex = 4;
            // 
            // lblTc
            // 
            lblTc.Location = new Point(73, 210);
            lblTc.Name = "lblTc";
            lblTc.Size = new Size(72, 16);
            lblTc.TabIndex = 5;
            lblTc.Text = "TC Kimlik No";
            // 
            // txtTc
            // 
            txtTc.Location = new Point(205, 216);
            txtTc.Name = "txtTc";
            txtTc.Properties.MaxLength = 11;
            txtTc.Size = new Size(156, 22);
            txtTc.TabIndex = 6;
            // 
            // lblTelefon
            // 
            lblTelefon.Location = new Point(85, 265);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(43, 16);
            lblTelefon.TabIndex = 7;
            lblTelefon.Text = "Telefon";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(215, 262);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(156, 22);
            txtTelefon.TabIndex = 8;
            // 
            // lblCinsiyet
            // 
            lblCinsiyet.Location = new Point(85, 287);
            lblCinsiyet.Name = "lblCinsiyet";
            lblCinsiyet.Size = new Size(44, 16);
            lblCinsiyet.TabIndex = 9;
            lblCinsiyet.Text = "Cinsiyet";
            // 
            // cmbCinsiyet
            // 
            cmbCinsiyet.Location = new Point(205, 290);
            cmbCinsiyet.Name = "cmbCinsiyet";
            cmbCinsiyet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbCinsiyet.Size = new Size(156, 22);
            cmbCinsiyet.TabIndex = 10;
            // 
            // lblTur
            // 
            lblTur.Location = new Point(98, 340);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(51, 16);
            lblTur.TabIndex = 11;
            lblTur.Text = "Bilet türü";
            // 
            // cmbIndirim
            // 
            cmbIndirim.Location = new Point(205, 337);
            cmbIndirim.Name = "cmbIndirim";
            cmbIndirim.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbIndirim.Size = new Size(156, 22);
            cmbIndirim.TabIndex = 12;
            // 
            // lblUcret
            // 
            lblUcret.Location = new Point(85, 362);
            lblUcret.Name = "lblUcret";
            lblUcret.Size = new Size(75, 16);
            lblUcret.TabIndex = 13;
            lblUcret.Text = "labelControl1";
            // 
            // btnSat
            // 
            btnSat.Location = new Point(215, 383);
            btnSat.Name = "btnSat";
            btnSat.Size = new Size(118, 36);
            btnSat.TabIndex = 14;
            btnSat.Text = "Satışı Tamamla";
            btnSat.Click += btnSat_Click;
            // 
            // BiletSatisForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSat);
            Controls.Add(lblUcret);
            Controls.Add(cmbIndirim);
            Controls.Add(lblTur);
            Controls.Add(cmbCinsiyet);
            Controls.Add(lblCinsiyet);
            Controls.Add(txtTelefon);
            Controls.Add(lblTelefon);
            Controls.Add(txtTc);
            Controls.Add(lblTc);
            Controls.Add(txtSoyad);
            Controls.Add(lblSoyad);
            Controls.Add(txtAd);
            Controls.Add(lblAd);
            Controls.Add(lblBilgi);
            Controls.Add(pnlKoltuklar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "BiletSatisForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bilet Satışı";
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTc.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbIndirim.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.XtraScrollableControl pnlKoltuklar;
        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private DevExpress.XtraEditors.LabelControl lblAd;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.LabelControl lblSoyad;
        private DevExpress.XtraEditors.TextEdit txtSoyad;
        private DevExpress.XtraEditors.LabelControl lblTc;
        private DevExpress.XtraEditors.TextEdit txtTc;
        private DevExpress.XtraEditors.LabelControl lblTelefon;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraEditors.LabelControl lblCinsiyet;
        private DevExpress.XtraEditors.CheckedComboBoxEdit cmbCinsiyet;
        private DevExpress.XtraEditors.LabelControl lblTur;
        private DevExpress.XtraEditors.LookUpEdit cmbIndirim;
        private DevExpress.XtraEditors.LabelControl lblUcret;
        private DevExpress.XtraEditors.SimpleButton btnSat;
    }
}