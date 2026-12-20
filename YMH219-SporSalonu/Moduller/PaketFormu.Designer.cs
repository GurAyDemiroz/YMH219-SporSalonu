namespace YMH219_SporSalonu.Moduller;

partial class PaketFormu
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
        adEtiketi = new DevExpress.XtraEditors.LabelControl();
        adKutusu = new DevExpress.XtraEditors.TextEdit();
        sureEtiketi = new DevExpress.XtraEditors.LabelControl();
        sureSecici = new DevExpress.XtraEditors.SpinEdit();
        fiyatEtiketi = new DevExpress.XtraEditors.LabelControl();
        fiyatSecici = new DevExpress.XtraEditors.SpinEdit();
        girisHakkiEtiketi = new DevExpress.XtraEditors.LabelControl();
        girisHakkiSecici = new DevExpress.XtraEditors.SpinEdit();
        ptSeansEtiketi = new DevExpress.XtraEditors.LabelControl();
        ptSeansSecici = new DevExpress.XtraEditors.SpinEdit();
        dondurmaEtiketi = new DevExpress.XtraEditors.LabelControl();
        dondurmaSecici = new DevExpress.XtraEditors.SpinEdit();
        sinirsizKutusu = new DevExpress.XtraEditors.CheckEdit();
        bilgiEtiketi = new DevExpress.XtraEditors.LabelControl();
        kaydetDugmesi = new DevExpress.XtraEditors.SimpleButton();
        vazgecDugmesi = new DevExpress.XtraEditors.SimpleButton();
        hataGosterici = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)adKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)sureSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)fiyatSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)girisHakkiSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)sinirsizKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)ptSeansSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dondurmaSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hataGosterici).BeginInit();
        SuspendLayout();
        // 
        // adEtiketi
        // 
        adEtiketi.Location = new Point(24, 20);
        adEtiketi.Name = "adEtiketi";
        adEtiketi.Text = "Paket adı";
        // 
        // adKutusu
        // 
        adKutusu.Location = new Point(24, 40);
        adKutusu.Name = "adKutusu";
        adKutusu.Size = new Size(472, 22);
        adKutusu.TabIndex = 0;
        adKutusu.Properties.NullValuePrompt = "Örneğin 3 Aylık";
        // 
        // sureEtiketi
        // 
        sureEtiketi.Location = new Point(24, 82);
        sureEtiketi.Name = "sureEtiketi";
        sureEtiketi.Text = "Süre (gün)";
        // 
        // sureSecici
        // 
        sureSecici.Location = new Point(24, 102);
        sureSecici.Name = "sureSecici";
        sureSecici.Size = new Size(220, 22);
        sureSecici.TabIndex = 1;
        sureSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
        sureSecici.Properties.IsFloatValue = false;
        sureSecici.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
        sureSecici.Properties.MaxValue = new decimal(new int[] { 730, 0, 0, 0 });
        // 
        // fiyatEtiketi
        // 
        fiyatEtiketi.Location = new Point(276, 82);
        fiyatEtiketi.Name = "fiyatEtiketi";
        fiyatEtiketi.Text = "Fiyat (₺)";
        // 
        // fiyatSecici
        // 
        fiyatSecici.Location = new Point(276, 102);
        fiyatSecici.Name = "fiyatSecici";
        fiyatSecici.Size = new Size(220, 22);
        fiyatSecici.TabIndex = 2;
        fiyatSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
        fiyatSecici.Properties.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        fiyatSecici.Properties.MaxValue = new decimal(new int[] { 100000, 0, 0, 0 });
        fiyatSecici.Properties.IsFloatValue = false;
        // 
        // girisHakkiEtiketi
        // 
        girisHakkiEtiketi.Location = new Point(24, 144);
        girisHakkiEtiketi.Name = "girisHakkiEtiketi";
        girisHakkiEtiketi.Text = "Giriş hakkı";
        // 
        // girisHakkiSecici
        // 
        girisHakkiSecici.Location = new Point(24, 164);
        girisHakkiSecici.Name = "girisHakkiSecici";
        girisHakkiSecici.Size = new Size(100, 22);
        girisHakkiSecici.TabIndex = 3;
        girisHakkiSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
        girisHakkiSecici.Properties.IsFloatValue = false;
        girisHakkiSecici.Properties.MaxValue = new decimal(new int[] { 500, 0, 0, 0 });
        // 
        // sinirsizKutusu
        // 
        sinirsizKutusu.Location = new Point(136, 165);
        sinirsizKutusu.Name = "sinirsizKutusu";
        sinirsizKutusu.Size = new Size(120, 20);
        sinirsizKutusu.TabIndex = 4;
        sinirsizKutusu.Properties.Caption = "Sınırsız";
        sinirsizKutusu.CheckedChanged += SinirsizKutusu_CheckedChanged;
        // 
        // ptSeansEtiketi
        // 
        ptSeansEtiketi.Location = new Point(276, 144);
        ptSeansEtiketi.Name = "ptSeansEtiketi";
        ptSeansEtiketi.Text = "Özel ders (PT) seansı";
        // 
        // ptSeansSecici
        // 
        ptSeansSecici.Location = new Point(276, 164);
        ptSeansSecici.Name = "ptSeansSecici";
        ptSeansSecici.Size = new Size(220, 22);
        ptSeansSecici.TabIndex = 5;
        ptSeansSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
        ptSeansSecici.Properties.IsFloatValue = false;
        ptSeansSecici.Properties.MaxValue = new decimal(new int[] { 100, 0, 0, 0 });
        // 
        // dondurmaEtiketi
        // 
        dondurmaEtiketi.Location = new Point(24, 206);
        dondurmaEtiketi.Name = "dondurmaEtiketi";
        dondurmaEtiketi.Text = "Dondurma hakkı (gün)";
        // 
        // dondurmaSecici
        // 
        dondurmaSecici.Location = new Point(24, 226);
        dondurmaSecici.Name = "dondurmaSecici";
        dondurmaSecici.Size = new Size(220, 22);
        dondurmaSecici.TabIndex = 6;
        dondurmaSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
        dondurmaSecici.Properties.IsFloatValue = false;
        dondurmaSecici.Properties.MaxValue = new decimal(new int[] { 365, 0, 0, 0 });
        // 
        // bilgiEtiketi
        // 
        bilgiEtiketi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        bilgiEtiketi.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        bilgiEtiketi.Appearance.Options.UseForeColor = true;
        bilgiEtiketi.Location = new Point(24, 270);
        bilgiEtiketi.Name = "bilgiEtiketi";
        bilgiEtiketi.Size = new Size(472, 30);
        bilgiEtiketi.Text = "Fiyat değişikliği yalnız yeni satışlara uygulanır; satılmış üyelikler satış anındaki fiyatı korur.";
        // 
        // kaydetDugmesi
        // 
        kaydetDugmesi.Location = new Point(254, 320);
        kaydetDugmesi.Name = "kaydetDugmesi";
        kaydetDugmesi.Size = new Size(110, 32);
        kaydetDugmesi.TabIndex = 7;
        kaydetDugmesi.Text = "Kaydet";
        kaydetDugmesi.Click += KaydetDugmesi_Click;
        // 
        // vazgecDugmesi
        // 
        vazgecDugmesi.DialogResult = DialogResult.Cancel;
        vazgecDugmesi.Location = new Point(386, 320);
        vazgecDugmesi.Name = "vazgecDugmesi";
        vazgecDugmesi.Size = new Size(110, 32);
        vazgecDugmesi.TabIndex = 8;
        vazgecDugmesi.Text = "Vazgeç";
        // 
        // hataGosterici
        // 
        hataGosterici.ContainerControl = this;
        // 
        // PaketFormu
        // 
        AcceptButton = kaydetDugmesi;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = vazgecDugmesi;
        ClientSize = new Size(520, 372);
        Controls.Add(kaydetDugmesi);
        Controls.Add(vazgecDugmesi);
        Controls.Add(adEtiketi);
        Controls.Add(adKutusu);
        Controls.Add(sureEtiketi);
        Controls.Add(sureSecici);
        Controls.Add(fiyatEtiketi);
        Controls.Add(fiyatSecici);
        Controls.Add(girisHakkiEtiketi);
        Controls.Add(girisHakkiSecici);
        Controls.Add(sinirsizKutusu);
        Controls.Add(ptSeansEtiketi);
        Controls.Add(ptSeansSecici);
        Controls.Add(dondurmaEtiketi);
        Controls.Add(dondurmaSecici);
        Controls.Add(bilgiEtiketi);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PaketFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Paket";
        ((System.ComponentModel.ISupportInitialize)adKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)sureSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)fiyatSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)girisHakkiSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)sinirsizKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)ptSeansSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dondurmaSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)hataGosterici).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl adEtiketi;
    private DevExpress.XtraEditors.TextEdit adKutusu;
    private DevExpress.XtraEditors.LabelControl sureEtiketi;
    private DevExpress.XtraEditors.SpinEdit sureSecici;
    private DevExpress.XtraEditors.LabelControl fiyatEtiketi;
    private DevExpress.XtraEditors.SpinEdit fiyatSecici;
    private DevExpress.XtraEditors.LabelControl girisHakkiEtiketi;
    private DevExpress.XtraEditors.SpinEdit girisHakkiSecici;
    private DevExpress.XtraEditors.CheckEdit sinirsizKutusu;
    private DevExpress.XtraEditors.LabelControl ptSeansEtiketi;
    private DevExpress.XtraEditors.SpinEdit ptSeansSecici;
    private DevExpress.XtraEditors.LabelControl dondurmaEtiketi;
    private DevExpress.XtraEditors.SpinEdit dondurmaSecici;
    private DevExpress.XtraEditors.LabelControl bilgiEtiketi;
    private DevExpress.XtraEditors.SimpleButton kaydetDugmesi;
    private DevExpress.XtraEditors.SimpleButton vazgecDugmesi;
    private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider hataGosterici;
}
