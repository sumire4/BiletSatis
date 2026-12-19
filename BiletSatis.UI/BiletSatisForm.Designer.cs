using DevExpress.XtraEditors;

namespace BiletSatis.UI;

partial class BiletSatisForm
{
    private System.ComponentModel.IContainer components = null;
    private LabelControl lblBilgi;
    private PanelControl pnlKoltuklar;
    private LabelControl lblUcret;
    private TextEdit txtAd;
    private TextEdit txtSoyad;
    private TextEdit txtTc;
    private TextEdit txtTelefon;
    private ComboBoxEdit cmbCinsiyet;
    private LookUpEdit cmbIndirim;
    private SimpleButton btnSat;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblBilgi = new LabelControl();
        this.pnlKoltuklar = new PanelControl();
        this.lblUcret = new LabelControl();
        this.txtAd = new TextEdit();
        this.txtSoyad = new TextEdit();
        this.txtTc = new TextEdit();
        this.txtTelefon = new TextEdit();
        this.cmbCinsiyet = new ComboBoxEdit();
        this.cmbIndirim = new LookUpEdit();
        this.btnSat = new SimpleButton();

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(12)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F)); // Koltuk krokisi
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F)); // Form alanları
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));     // Üst bilgi
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));     // İçerik

        lblBilgi.Dock = DockStyle.Fill;
        lblBilgi.Appearance.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblBilgi.Appearance.Options.UseFont = true;
        root.SetColumnSpan(lblBilgi, 2);
        root.Controls.Add(lblBilgi, 0, 0);

        pnlKoltuklar.Dock = DockStyle.Fill;
        pnlKoltuklar.AutoScroll = true;
        pnlKoltuklar.Margin = new Padding(0, 8, 12, 0);
        root.Controls.Add(pnlKoltuklar, 0, 1);

        var formGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 8,
            Padding = new Padding(6)
        };
        formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
        formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        for (int i = 0; i < 6; i++)
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F)); // Ücret
        formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F)); // Buton

        void SatirEkle(int row, string etiket, Control editor)
        {
            var lbl = new LabelControl
            {
                Text = etiket,
                Anchor = AnchorStyles.Left,
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(110, 24)
            };
            editor.Dock = DockStyle.Fill;
            editor.Margin = new Padding(0, 6, 0, 6);
            formGrid.Controls.Add(lbl, 0, row);
            formGrid.Controls.Add(editor, 1, row);
        }

        SatirEkle(0, "Ad", txtAd);
        SatirEkle(1, "Soyad", txtSoyad);
        SatirEkle(2, "TC Kimlik No", txtTc);
        SatirEkle(3, "Telefon", txtTelefon);
        SatirEkle(4, "Cinsiyet", cmbCinsiyet);
        SatirEkle(5, "Bilet türü", cmbIndirim);

        lblUcret.Dock = DockStyle.Fill;
        lblUcret.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblUcret.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        formGrid.SetColumnSpan(lblUcret, 2);
        formGrid.Controls.Add(lblUcret, 0, 6);

        btnSat.Text = "Satışı Tamamla";
        btnSat.Height = 38;
        btnSat.Width = 180;
        btnSat.Anchor = AnchorStyles.None;
        btnSat.Click += btnSat_Click;
        formGrid.SetColumnSpan(btnSat, 2);
        formGrid.Controls.Add(btnSat, 0, 7);

        root.Controls.Add(formGrid, 1, 1);
        Controls.Add(root);

        ClientSize = new Size(920, 540);
        MinimumSize = new Size(760, 460);
        Text = "Bilet Satışı";
    }
}