namespace YMH219_SporSalonu.Moduller;

partial class ProgramFormu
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
        components = new System.ComponentModel.Container();
        uyeEtiketi = new DevExpress.XtraEditors.LabelControl();
        uyeSecici = new DevExpress.XtraEditors.ComboBoxEdit();
        seviyeEtiketi = new DevExpress.XtraEditors.LabelControl();
        seviyeSecici = new DevExpress.XtraEditors.ComboBoxEdit();
        gunEtiketi = new DevExpress.XtraEditors.LabelControl();
        gunSecici = new DevExpress.XtraEditors.SpinEdit();
        notEtiketi = new DevExpress.XtraEditors.LabelControl();
        notKutusu = new DevExpress.XtraEditors.MemoEdit();
        bilgiEtiketi = new DevExpress.XtraEditors.LabelControl();
        kaynakBaglantisi = new DevExpress.XtraEditors.HyperlinkLabelControl();
        hazirlaDugmesi = new DevExpress.XtraEditors.SimpleButton();
        ilerleme = new DevExpress.XtraEditors.MarqueeProgressBarControl();
        durumEtiketi = new DevExpress.XtraEditors.LabelControl();
        programEtiketi = new DevExpress.XtraEditors.LabelControl();
        programKutusu = new DevExpress.XtraEditors.MemoEdit();
        onayKutusu = new DevExpress.XtraEditors.CheckEdit();
        yazdirDugmesi = new DevExpress.XtraEditors.SimpleButton();
        kapatDugmesi = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)uyeSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)seviyeSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gunSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)notKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)ilerleme.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)programKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)onayKutusu.Properties).BeginInit();
        SuspendLayout();
        // 
        // uyeEtiketi
        // 
        uyeEtiketi.Location = new Point(24, 20);
        uyeEtiketi.Name = "uyeEtiketi";
        uyeEtiketi.Text = "Üye";
        // 
        // uyeSecici
        // 
        uyeSecici.Location = new Point(24, 40);
        uyeSecici.Name = "uyeSecici";
        uyeSecici.Size = new Size(300, 22);
        uyeSecici.TabIndex = 0;
        uyeSecici.Properties.AutoComplete = true;
        uyeSecici.Properties.CaseSensitiveSearch = false;
        uyeSecici.Properties.NullValuePrompt = "Örneğin Ayşe Yılmaz";
        uyeSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        // 
        // seviyeEtiketi
        // 
        seviyeEtiketi.Location = new Point(24, 80);
        seviyeEtiketi.Name = "seviyeEtiketi";
        seviyeEtiketi.Text = "Seviye";
        // 
        // seviyeSecici
        // 
        seviyeSecici.Location = new Point(24, 100);
        seviyeSecici.Name = "seviyeSecici";
        seviyeSecici.Size = new Size(140, 22);
        seviyeSecici.TabIndex = 1;
        seviyeSecici.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        seviyeSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        // 
        // gunEtiketi
        // 
        gunEtiketi.Location = new Point(184, 80);
        gunEtiketi.Name = "gunEtiketi";
        gunEtiketi.Text = "Haftada gün";
        // 
        // gunSecici
        // 
        gunSecici.Location = new Point(184, 100);
        gunSecici.Name = "gunSecici";
        gunSecici.Size = new Size(140, 22);
        gunSecici.TabIndex = 2;
        gunSecici.Properties.IsFloatValue = false;
        gunSecici.Properties.MinValue = new decimal(new int[] { 2, 0, 0, 0 });
        gunSecici.Properties.MaxValue = new decimal(new int[] { 6, 0, 0, 0 });
        gunSecici.Properties.Mask.EditMask = "N0";
        gunSecici.EditValue = new decimal(new int[] { 3, 0, 0, 0 });
        gunSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
        // 
        // notEtiketi
        // 
        notEtiketi.Location = new Point(24, 140);
        notEtiketi.Name = "notEtiketi";
        notEtiketi.Text = "Antrenörün isteği (isteğe bağlı)";
        // 
        // notKutusu
        // 
        notKutusu.Location = new Point(24, 160);
        notKutusu.Name = "notKutusu";
        notKutusu.Size = new Size(300, 96);
        notKutusu.TabIndex = 3;
        notKutusu.Properties.MaxLength = 300;
        notKutusu.Properties.NullValuePrompt = "Örneğin dizinde eski sakatlık var, koşu bandı yerine bisiklet";
        // 
        // bilgiEtiketi
        // 
        bilgiEtiketi.Location = new Point(24, 268);
        bilgiEtiketi.Name = "bilgiEtiketi";
        bilgiEtiketi.Size = new Size(300, 72);
        bilgiEtiketi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        bilgiEtiketi.Text = "Kaynak ve modele giden bilgiler burada yazar.";
        // 
        // kaynakBaglantisi
        // 
        kaynakBaglantisi.Location = new Point(24, 346);
        kaynakBaglantisi.Name = "kaynakBaglantisi";
        kaynakBaglantisi.TabIndex = 8;
        kaynakBaglantisi.Text = "<href>Kaynağı değiştir…</href>";
        kaynakBaglantisi.HyperlinkClick += KaynakBaglantisi_HyperlinkClick;
        // 
        // hazirlaDugmesi
        // 
        hazirlaDugmesi.Location = new Point(24, 370);
        hazirlaDugmesi.Name = "hazirlaDugmesi";
        hazirlaDugmesi.Size = new Size(300, 34);
        hazirlaDugmesi.TabIndex = 4;
        hazirlaDugmesi.Text = "Programı hazırla";
        hazirlaDugmesi.Click += HazirlaDugmesi_Click;
        // 
        // ilerleme
        // 
        ilerleme.Location = new Point(24, 414);
        ilerleme.Name = "ilerleme";
        ilerleme.Size = new Size(300, 12);
        ilerleme.Visible = false;
        // 
        // durumEtiketi
        // 
        durumEtiketi.Location = new Point(24, 432);
        durumEtiketi.Name = "durumEtiketi";
        durumEtiketi.Size = new Size(300, 76);
        durumEtiketi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        // 
        // programEtiketi
        // 
        programEtiketi.Location = new Point(348, 20);
        programEtiketi.Name = "programEtiketi";
        programEtiketi.Text = "Program";
        // 
        // programKutusu
        // 
        programKutusu.Location = new Point(348, 40);
        programKutusu.Name = "programKutusu";
        programKutusu.Size = new Size(600, 468);
        programKutusu.TabIndex = 5;
        programKutusu.Properties.ReadOnly = true;
        programKutusu.Properties.ScrollBars = ScrollBars.Vertical;
        programKutusu.Properties.NullValuePrompt = "Hazırlanan program burada görünür.";
        // 
        // onayKutusu
        // 
        onayKutusu.Location = new Point(348, 524);
        onayKutusu.Name = "onayKutusu";
        onayKutusu.Size = new Size(300, 22);
        onayKutusu.TabIndex = 6;
        onayKutusu.Properties.Caption = "Programı gözden geçirdim, onaylıyorum";
        onayKutusu.Enabled = false;
        onayKutusu.CheckedChanged += OnayKutusu_CheckedChanged;
        // 
        // yazdirDugmesi
        // 
        yazdirDugmesi.Location = new Point(736, 518);
        yazdirDugmesi.Name = "yazdirDugmesi";
        yazdirDugmesi.Size = new Size(100, 32);
        yazdirDugmesi.TabIndex = 8;
        yazdirDugmesi.Text = "Yazdır";
        yazdirDugmesi.Enabled = false;
        yazdirDugmesi.Click += YazdirDugmesi_Click;
        // 
        // kapatDugmesi
        // 
        kapatDugmesi.Location = new Point(848, 518);
        kapatDugmesi.Name = "kapatDugmesi";
        kapatDugmesi.Size = new Size(100, 32);
        kapatDugmesi.TabIndex = 7;
        kapatDugmesi.Text = "Kapat";
        kapatDugmesi.DialogResult = DialogResult.Cancel;
        // 
        // ProgramFormu
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = kapatDugmesi;
        ClientSize = new Size(972, 566);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ProgramFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Antrenman programı";
        FormClosing += ProgramFormu_FormClosing;
        Controls.Add(uyeEtiketi);
        Controls.Add(uyeSecici);
        Controls.Add(seviyeEtiketi);
        Controls.Add(seviyeSecici);
        Controls.Add(gunEtiketi);
        Controls.Add(gunSecici);
        Controls.Add(notEtiketi);
        Controls.Add(notKutusu);
        Controls.Add(bilgiEtiketi);
        Controls.Add(kaynakBaglantisi);
        Controls.Add(hazirlaDugmesi);
        Controls.Add(ilerleme);
        Controls.Add(durumEtiketi);
        Controls.Add(programEtiketi);
        Controls.Add(programKutusu);
        Controls.Add(onayKutusu);
        Controls.Add(yazdirDugmesi);
        Controls.Add(kapatDugmesi);
        ((System.ComponentModel.ISupportInitialize)uyeSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)seviyeSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)gunSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)notKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)ilerleme.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)programKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)onayKutusu.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl uyeEtiketi;
    private DevExpress.XtraEditors.ComboBoxEdit uyeSecici;
    private DevExpress.XtraEditors.LabelControl seviyeEtiketi;
    private DevExpress.XtraEditors.ComboBoxEdit seviyeSecici;
    private DevExpress.XtraEditors.LabelControl gunEtiketi;
    private DevExpress.XtraEditors.SpinEdit gunSecici;
    private DevExpress.XtraEditors.LabelControl notEtiketi;
    private DevExpress.XtraEditors.MemoEdit notKutusu;
    private DevExpress.XtraEditors.LabelControl bilgiEtiketi;
    private DevExpress.XtraEditors.HyperlinkLabelControl kaynakBaglantisi;
    private DevExpress.XtraEditors.SimpleButton hazirlaDugmesi;
    private DevExpress.XtraEditors.MarqueeProgressBarControl ilerleme;
    private DevExpress.XtraEditors.LabelControl durumEtiketi;
    private DevExpress.XtraEditors.LabelControl programEtiketi;
    private DevExpress.XtraEditors.MemoEdit programKutusu;
    private DevExpress.XtraEditors.CheckEdit onayKutusu;
    private DevExpress.XtraEditors.SimpleButton yazdirDugmesi;
    private DevExpress.XtraEditors.SimpleButton kapatDugmesi;
}
