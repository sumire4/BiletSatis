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
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            lblKullanici = new DevExpress.XtraEditors.LabelControl();
            txtKullanici = new DevExpress.XtraEditors.TextEdit();
            lblParola = new DevExpress.XtraEditors.LabelControl();
            txtParola = new DevExpress.XtraEditors.TextEdit();
            btnGiris = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtKullanici.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtParola.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(85, 159);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(100, 16);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Otobüs Bilet Satış";
            // 
            // lblKullanici
            // 
            lblKullanici.Location = new Point(85, 193);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(67, 16);
            lblKullanici.TabIndex = 1;
            lblKullanici.Text = "Kullanıcı adı";
            // 
            // txtKullanici
            // 
            txtKullanici.Location = new Point(254, 156);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Properties.NullValuePrompt = "Kullanıcı adı";
            txtKullanici.Size = new Size(156, 22);
            txtKullanici.TabIndex = 2;
            // 
            // lblParola
            // 
            lblParola.Location = new Point(85, 249);
            lblParola.Name = "lblParola";
            lblParola.Size = new Size(36, 16);
            lblParola.TabIndex = 3;
            lblParola.Text = "Parola";
            // 
            // txtParola
            // 
            txtParola.Location = new Point(236, 203);
            txtParola.Name = "txtParola";
            txtParola.Properties.PasswordChar = '*';
            txtParola.Size = new Size(156, 22);
            txtParola.TabIndex = 4;
            // 
            // btnGiris
            // 
            btnGiris.Location = new Point(254, 249);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(118, 36);
            btnGiris.TabIndex = 5;
            btnGiris.Text = "Giriş";
            btnGiris.Click += btnGiris_Click;
            // 
            // GirisForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGiris);
            Controls.Add(txtParola);
            Controls.Add(lblParola);
            Controls.Add(txtKullanici);
            Controls.Add(lblKullanici);
            Controls.Add(lblBaslik);
            Name = "GirisForm";
            Text = "GirisForm";
            ((System.ComponentModel.ISupportInitialize)txtKullanici.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtParola.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblKullanici;
        private DevExpress.XtraEditors.TextEdit txtKullanici;
        private DevExpress.XtraEditors.LabelControl lblParola;
        private DevExpress.XtraEditors.TextEdit txtParola;
        private DevExpress.XtraEditors.SimpleButton btnGiris;
    }
}