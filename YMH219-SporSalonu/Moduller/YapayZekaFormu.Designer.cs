namespace YMH219_SporSalonu.Moduller;

partial class YapayZekaFormu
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
        kaynakEtiketi = new DevExpress.XtraEditors.LabelControl();
        kaynakSecici = new DevExpress.XtraEditors.RadioGroup();
        saglayiciEtiketi = new DevExpress.XtraEditors.LabelControl();
        saglayiciSecici = new DevExpress.XtraEditors.ComboBoxEdit();
        adresEtiketi = new DevExpress.XtraEditors.LabelControl();
        adresKutusu = new DevExpress.XtraEditors.TextEdit();
        modelEtiketi = new DevExpress.XtraEditors.LabelControl();
        modelKutusu = new DevExpress.XtraEditors.ComboBoxEdit();
        maliyetEtiketi = new DevExpress.XtraEditors.LabelControl();
        anahtarEtiketi = new DevExpress.XtraEditors.LabelControl();
        anahtarKutusu = new DevExpress.XtraEditors.TextEdit();
        anahtarSilDugmesi = new DevExpress.XtraEditors.SimpleButton();
        bilgiEtiketi = new DevExpress.XtraEditors.LabelControl();
        deneDugmesi = new DevExpress.XtraEditors.SimpleButton();
        ilerleme = new DevExpress.XtraEditors.MarqueeProgressBarControl();
        durumEtiketi = new DevExpress.XtraEditors.LabelControl();
        kaydetDugmesi = new DevExpress.XtraEditors.SimpleButton();
        vazgecDugmesi = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)kaynakSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)saglayiciSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)adresKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)modelKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)anahtarKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)ilerleme.Properties).BeginInit();
        SuspendLayout();
        // 
        // kaynakEtiketi
        // 
        kaynakEtiketi.Location = new Point(24, 20);
        kaynakEtiketi.Name = "kaynakEtiketi";
        kaynakEtiketi.Text = "Antrenman programını kim yazsın?";
        // 
        // kaynakSecici
        // 
        kaynakSecici.Location = new Point(24, 40);
        kaynakSecici.Name = "kaynakSecici";
        kaynakSecici.Size = new Size(430, 60);
        kaynakSecici.TabIndex = 0;
        kaynakSecici.Properties.Columns = 1;
        kaynakSecici.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Ollama · bu bilgisayar (internet gerekmez, varsayılan)"), new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "API · internet (kendi anahtarınızla bulut modeli)") });
        kaynakSecici.SelectedIndexChanged += KaynakSecici_SelectedIndexChanged;
        // 
        // saglayiciEtiketi
        // 
        saglayiciEtiketi.Location = new Point(24, 116);
        saglayiciEtiketi.Name = "saglayiciEtiketi";
        saglayiciEtiketi.Text = "Sağlayıcı";
        // 
        // saglayiciSecici
        // 
        saglayiciSecici.Location = new Point(24, 136);
        saglayiciSecici.Name = "saglayiciSecici";
        saglayiciSecici.Size = new Size(430, 22);
        saglayiciSecici.TabIndex = 1;
        saglayiciSecici.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        saglayiciSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        saglayiciSecici.SelectedIndexChanged += SaglayiciSecici_SelectedIndexChanged;
        // 
        // adresEtiketi
        // 
        adresEtiketi.Location = new Point(24, 172);
        adresEtiketi.Name = "adresEtiketi";
        adresEtiketi.Text = "Adres (OpenAI uyumlu, https)";
        // 
        // adresKutusu
        // 
        adresKutusu.Location = new Point(24, 192);
        adresKutusu.Name = "adresKutusu";
        adresKutusu.Size = new Size(430, 22);
        adresKutusu.TabIndex = 2;
        adresKutusu.Properties.MaxLength = 300;
        adresKutusu.Properties.NullValuePrompt = "https://…/v1";
        // 
        // modelEtiketi
        // 
        modelEtiketi.Location = new Point(24, 228);
        modelEtiketi.Name = "modelEtiketi";
        modelEtiketi.Text = "Model (listeden seçin ya da adını yazın)";
        // 
        // modelKutusu
        // 
        modelKutusu.Location = new Point(24, 248);
        modelKutusu.Name = "modelKutusu";
        modelKutusu.Size = new Size(430, 22);
        modelKutusu.TabIndex = 3;
        modelKutusu.Properties.MaxLength = 100;
        modelKutusu.Properties.AutoComplete = false;
        modelKutusu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        modelKutusu.Properties.DrawItem += ModelKutusu_DrawItem;
        modelKutusu.QueryPopUp += ModelKutusu_QueryPopUp;
        modelKutusu.EditValueChanged += ModelKutusu_EditValueChanged;
        // 
        // maliyetEtiketi
        // 
        maliyetEtiketi.Location = new Point(24, 279);
        maliyetEtiketi.Name = "maliyetEtiketi";
        maliyetEtiketi.Size = new Size(430, 32);
        maliyetEtiketi.AllowHtmlString = true;
        maliyetEtiketi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        // 
        // anahtarEtiketi
        // 
        anahtarEtiketi.Location = new Point(24, 318);
        anahtarEtiketi.Name = "anahtarEtiketi";
        anahtarEtiketi.Text = "API anahtarı";
        // 
        // anahtarKutusu
        // 
        anahtarKutusu.Location = new Point(24, 338);
        anahtarKutusu.Name = "anahtarKutusu";
        anahtarKutusu.Size = new Size(300, 22);
        anahtarKutusu.TabIndex = 4;
        anahtarKutusu.Properties.MaxLength = 500;
        anahtarKutusu.Properties.UseSystemPasswordChar = true;
        // 
        // anahtarSilDugmesi
        // 
        anahtarSilDugmesi.Location = new Point(334, 336);
        anahtarSilDugmesi.Name = "anahtarSilDugmesi";
        anahtarSilDugmesi.Size = new Size(120, 26);
        anahtarSilDugmesi.TabIndex = 5;
        anahtarSilDugmesi.Text = "Anahtarı sil";
        anahtarSilDugmesi.Click += AnahtarSilDugmesi_Click;
        // 
        // bilgiEtiketi
        // 
        bilgiEtiketi.Location = new Point(24, 371);
        bilgiEtiketi.Name = "bilgiEtiketi";
        bilgiEtiketi.Size = new Size(430, 48);
        bilgiEtiketi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        // 
        // deneDugmesi
        // 
        deneDugmesi.Location = new Point(24, 426);
        deneDugmesi.Name = "deneDugmesi";
        deneDugmesi.Size = new Size(160, 32);
        deneDugmesi.TabIndex = 6;
        deneDugmesi.Text = "Bağlantıyı dene";
        deneDugmesi.Click += DeneDugmesi_Click;
        // 
        // ilerleme
        // 
        ilerleme.Location = new Point(194, 436);
        ilerleme.Name = "ilerleme";
        ilerleme.Size = new Size(260, 12);
        ilerleme.Visible = false;
        // 
        // durumEtiketi
        // 
        durumEtiketi.Location = new Point(24, 465);
        durumEtiketi.Name = "durumEtiketi";
        durumEtiketi.Size = new Size(430, 52);
        durumEtiketi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        // 
        // kaydetDugmesi
        // 
        kaydetDugmesi.Location = new Point(248, 520);
        kaydetDugmesi.Name = "kaydetDugmesi";
        kaydetDugmesi.Size = new Size(100, 32);
        kaydetDugmesi.TabIndex = 7;
        kaydetDugmesi.Text = "Kaydet";
        kaydetDugmesi.Click += KaydetDugmesi_Click;
        // 
        // vazgecDugmesi
        // 
        vazgecDugmesi.Location = new Point(354, 520);
        vazgecDugmesi.Name = "vazgecDugmesi";
        vazgecDugmesi.Size = new Size(100, 32);
        vazgecDugmesi.TabIndex = 8;
        vazgecDugmesi.Text = "Vazgeç";
        vazgecDugmesi.DialogResult = DialogResult.Cancel;
        // 
        // YapayZekaFormu
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = vazgecDugmesi;
        ClientSize = new Size(478, 572);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "YapayZekaFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Yapay zekâ kaynağı";
        FormClosing += YapayZekaFormu_FormClosing;
        Controls.Add(kaynakEtiketi);
        Controls.Add(kaynakSecici);
        Controls.Add(saglayiciEtiketi);
        Controls.Add(saglayiciSecici);
        Controls.Add(adresEtiketi);
        Controls.Add(adresKutusu);
        Controls.Add(modelEtiketi);
        Controls.Add(modelKutusu);
        Controls.Add(maliyetEtiketi);
        Controls.Add(anahtarEtiketi);
        Controls.Add(anahtarKutusu);
        Controls.Add(anahtarSilDugmesi);
        Controls.Add(bilgiEtiketi);
        Controls.Add(deneDugmesi);
        Controls.Add(ilerleme);
        Controls.Add(durumEtiketi);
        Controls.Add(kaydetDugmesi);
        Controls.Add(vazgecDugmesi);
        ((System.ComponentModel.ISupportInitialize)kaynakSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)saglayiciSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)adresKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)modelKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)anahtarKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)ilerleme.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl kaynakEtiketi;
    private DevExpress.XtraEditors.RadioGroup kaynakSecici;
    private DevExpress.XtraEditors.LabelControl saglayiciEtiketi;
    private DevExpress.XtraEditors.ComboBoxEdit saglayiciSecici;
    private DevExpress.XtraEditors.LabelControl adresEtiketi;
    private DevExpress.XtraEditors.TextEdit adresKutusu;
    private DevExpress.XtraEditors.LabelControl modelEtiketi;
    private DevExpress.XtraEditors.ComboBoxEdit modelKutusu;
    private DevExpress.XtraEditors.LabelControl maliyetEtiketi;
    private DevExpress.XtraEditors.LabelControl anahtarEtiketi;
    private DevExpress.XtraEditors.TextEdit anahtarKutusu;
    private DevExpress.XtraEditors.SimpleButton anahtarSilDugmesi;
    private DevExpress.XtraEditors.LabelControl bilgiEtiketi;
    private DevExpress.XtraEditors.SimpleButton deneDugmesi;
    private DevExpress.XtraEditors.MarqueeProgressBarControl ilerleme;
    private DevExpress.XtraEditors.LabelControl durumEtiketi;
    private DevExpress.XtraEditors.SimpleButton kaydetDugmesi;
    private DevExpress.XtraEditors.SimpleButton vazgecDugmesi;
}
