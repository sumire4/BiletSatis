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
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)txtKullanici.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtParola.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Appearance.BackColor = SystemColors.ButtonFace;
            lblBaslik.Appearance.Font = new Font("Yu Gothic UI", 18F, FontStyle.Bold);
            lblBaslik.Appearance.ForeColor = Color.Red;
            lblBaslik.Appearance.Options.UseBackColor = true;
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Appearance.Options.UseForeColor = true;
            lblBaslik.Location = new Point(133, 228);
            lblBaslik.Margin = new Padding(3, 2, 3, 2);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(198, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Personel Girişi";
            // 
            // lblKullanici
            // 
            lblKullanici.Location = new Point(93, 294);
            lblKullanici.Margin = new Padding(3, 2, 3, 2);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(67, 16);
            lblKullanici.TabIndex = 1;
            lblKullanici.Text = "Kullanıcı adı";
            // 
            // txtKullanici
            // 
            txtKullanici.Location = new Point(166, 291);
            txtKullanici.Margin = new Padding(3, 2, 3, 2);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Properties.NullValuePrompt = "Kullanıcı adı";
            txtKullanici.Size = new Size(136, 22);
            txtKullanici.TabIndex = 2;
            // 
            // lblParola
            // 
            lblParola.Location = new Point(119, 336);
            lblParola.Margin = new Padding(3, 2, 3, 2);
            lblParola.Name = "lblParola";
            lblParola.Size = new Size(36, 16);
            lblParola.TabIndex = 3;
            lblParola.Text = "Parola";
            // 
            // txtParola
            // 
            txtParola.Location = new Point(166, 330);
            txtParola.Margin = new Padding(3, 2, 3, 2);
            txtParola.Name = "txtParola";
            txtParola.Properties.PasswordChar = '*';
            txtParola.Size = new Size(136, 22);
            txtParola.TabIndex = 4;
            // 
            // btnGiris
            // 
            btnGiris.Appearance.Font = new Font("Tahoma", 7.8F, FontStyle.Bold);
            btnGiris.Appearance.ForeColor = Color.White;
            btnGiris.Appearance.Options.UseFont = true;
            btnGiris.Appearance.Options.UseForeColor = true;
            btnGiris.Location = new Point(157, 376);
            btnGiris.Margin = new Padding(3, 2, 3, 2);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(103, 29);
            btnGiris.TabIndex = 5;
            btnGiris.Text = "İLERLE";
            btnGiris.Click += btnGiris_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Gemini_Generated_Image_734b6243c068a98e;
            pictureBox1.Location = new Point(119, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(222, 211);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // GirisForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(483, 627);
            Controls.Add(pictureBox1);
            Controls.Add(btnGiris);
            Controls.Add(txtParola);
            Controls.Add(lblParola);
            Controls.Add(lblKullanici);
            Controls.Add(lblBaslik);
            Controls.Add(txtKullanici);
            Margin = new Padding(3, 2, 3, 2);
            Name = "GirisForm";
            Text = "GirisForm";
            ((System.ComponentModel.ISupportInitialize)txtKullanici.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtParola.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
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
        private PictureBox pictureBox1;
    }
}