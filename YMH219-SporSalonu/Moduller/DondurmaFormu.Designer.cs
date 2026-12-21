namespace YMH219_SporSalonu.Moduller;

partial class DondurmaFormu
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
        hakEtiketi = new DevExpress.XtraEditors.LabelControl();
        baslangicEtiketi = new DevExpress.XtraEditors.LabelControl();
        baslangicSecici = new DevExpress.XtraEditors.DateEdit();
        gunEtiketi = new DevExpress.XtraEditors.LabelControl();
        gunSecici = new DevExpress.XtraEditors.SpinEdit();
        nedenEtiketi = new DevExpress.XtraEditors.LabelControl();
        nedenSecici = new DevExpress.XtraEditors.ComboBoxEdit();
        belgeKutusu = new DevExpress.XtraEditors.CheckEdit();
        aciklamaEtiketi = new DevExpress.XtraEditors.LabelControl();
        aciklamaKutusu = new DevExpress.XtraEditors.MemoEdit();
        ozetEtiketi = new DevExpress.XtraEditors.LabelControl();
        kaydetDugmesi = new DevExpress.XtraEditors.SimpleButton();
        vazgecDugmesi = new DevExpress.XtraEditors.SimpleButton();
        hataGosterici = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)baslangicSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)baslangicSecici.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gunSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nedenSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)belgeKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)aciklamaKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hataGosterici).BeginInit();
        SuspendLayout();
        // 
        // uyeEtiketi
        // 
        uyeEtiketi.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        uyeEtiketi.Appearance.Options.UseFont = true;
        uyeEtiketi.Text = "Üye";
        uyeEtiketi.Location = new Point(24, 20);
        uyeEtiketi.Name = "uyeEtiketi";
        // 
        // hakEtiketi
        // 
        hakEtiketi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        hakEtiketi.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        hakEtiketi.Appearance.Options.UseForeColor = true;
        hakEtiketi.Location = new Point(24, 46);
        hakEtiketi.Name = "hakEtiketi";
        hakEtiketi.Size = new Size(472, 34);
        // 
        // baslangicEtiketi
        // 
        baslangicEtiketi.Text = "İlk gün";
        baslangicEtiketi.Location = new Point(24, 94);
        baslangicEtiketi.Name = "baslangicEtiketi";
        // 
        // baslangicSecici
        // 
        baslangicSecici.TabIndex = 0;
        baslangicSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        baslangicSecici.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        baslangicSecici.DateTimeChanged += Secim_Degisti;
        baslangicSecici.Location = new Point(24, 114);
        baslangicSecici.Name = "baslangicSecici";
        baslangicSecici.Size = new Size(168, 22);
        // 
        // gunEtiketi
        // 
        gunEtiketi.Text = "Gün sayısı";
        gunEtiketi.Location = new Point(216, 94);
        gunEtiketi.Name = "gunEtiketi";
        // 
        // gunSecici
        // 
        gunSecici.TabIndex = 1;
        gunSecici.Properties.IsFloatValue = false;
        gunSecici.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
        gunSecici.Properties.MaxValue = new decimal(new int[] { 365, 0, 0, 0 });
        gunSecici.Properties.Mask.EditMask = "N0";
        gunSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
        gunSecici.EditValueChanged += Secim_Degisti;
        gunSecici.Location = new Point(216, 114);
        gunSecici.Name = "gunSecici";
        gunSecici.Size = new Size(100, 22);
        // 
        // nedenEtiketi
        // 
        nedenEtiketi.Text = "Neden";
        nedenEtiketi.Location = new Point(340, 94);
        nedenEtiketi.Name = "nedenEtiketi";
        // 
        // nedenSecici
        // 
        nedenSecici.TabIndex = 2;
        nedenSecici.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        nedenSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        nedenSecici.Location = new Point(340, 114);
        nedenSecici.Name = "nedenSecici";
        nedenSecici.Size = new Size(156, 22);
        // 
        // belgeKutusu
        // 
        belgeKutusu.TabIndex = 3;
        belgeKutusu.Properties.Caption = "Rapor ya da belge getirildi";
        belgeKutusu.Location = new Point(24, 150);
        belgeKutusu.Name = "belgeKutusu";
        belgeKutusu.Size = new Size(472, 22);
        // 
        // aciklamaEtiketi
        // 
        aciklamaEtiketi.Text = "Açıklama (isteğe bağlı)";
        aciklamaEtiketi.Location = new Point(24, 184);
        aciklamaEtiketi.Name = "aciklamaEtiketi";
        // 
        // aciklamaKutusu
        // 
        aciklamaKutusu.TabIndex = 4;
        aciklamaKutusu.Properties.MaxLength = 200;
        aciklamaKutusu.Properties.NullValuePrompt = "Örneğin diz ameliyatı, doktor raporu 2 hafta";
        aciklamaKutusu.Location = new Point(24, 204);
        aciklamaKutusu.Name = "aciklamaKutusu";
        aciklamaKutusu.Size = new Size(472, 56);
        // 
        // ozetEtiketi
        // 
        ozetEtiketi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        ozetEtiketi.Location = new Point(24, 276);
        ozetEtiketi.Name = "ozetEtiketi";
        ozetEtiketi.Size = new Size(472, 34);
        // 
        // kaydetDugmesi
        // 
        kaydetDugmesi.TabIndex = 5;
        kaydetDugmesi.Text = "Dondur";
        kaydetDugmesi.Click += KaydetDugmesi_Click;
        kaydetDugmesi.Location = new Point(254, 326);
        kaydetDugmesi.Name = "kaydetDugmesi";
        kaydetDugmesi.Size = new Size(110, 32);
        // 
        // vazgecDugmesi
        // 
        vazgecDugmesi.DialogResult = DialogResult.Cancel;
        vazgecDugmesi.TabIndex = 6;
        vazgecDugmesi.Text = "Vazgeç";
        vazgecDugmesi.Location = new Point(386, 326);
        vazgecDugmesi.Name = "vazgecDugmesi";
        vazgecDugmesi.Size = new Size(110, 32);
        // 
        // hataGosterici
        // 
        hataGosterici.ContainerControl = this;
        // 
        // DondurmaFormu
        // 
        AcceptButton = kaydetDugmesi;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = vazgecDugmesi;
        ClientSize = new Size(520, 378);
        Controls.Add(uyeEtiketi);
        Controls.Add(hakEtiketi);
        Controls.Add(baslangicEtiketi);
        Controls.Add(baslangicSecici);
        Controls.Add(gunEtiketi);
        Controls.Add(gunSecici);
        Controls.Add(nedenEtiketi);
        Controls.Add(nedenSecici);
        Controls.Add(belgeKutusu);
        Controls.Add(aciklamaEtiketi);
        Controls.Add(aciklamaKutusu);
        Controls.Add(ozetEtiketi);
        Controls.Add(kaydetDugmesi);
        Controls.Add(vazgecDugmesi);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "DondurmaFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Üyeliği dondur";
        ((System.ComponentModel.ISupportInitialize)baslangicSecici.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)baslangicSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)gunSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)nedenSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)belgeKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)aciklamaKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)hataGosterici).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl uyeEtiketi;
    private DevExpress.XtraEditors.LabelControl hakEtiketi;
    private DevExpress.XtraEditors.LabelControl baslangicEtiketi;
    private DevExpress.XtraEditors.DateEdit baslangicSecici;
    private DevExpress.XtraEditors.LabelControl gunEtiketi;
    private DevExpress.XtraEditors.SpinEdit gunSecici;
    private DevExpress.XtraEditors.LabelControl nedenEtiketi;
    private DevExpress.XtraEditors.ComboBoxEdit nedenSecici;
    private DevExpress.XtraEditors.CheckEdit belgeKutusu;
    private DevExpress.XtraEditors.LabelControl aciklamaEtiketi;
    private DevExpress.XtraEditors.MemoEdit aciklamaKutusu;
    private DevExpress.XtraEditors.LabelControl ozetEtiketi;
    private DevExpress.XtraEditors.SimpleButton kaydetDugmesi;
    private DevExpress.XtraEditors.SimpleButton vazgecDugmesi;
    private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider hataGosterici;
}
