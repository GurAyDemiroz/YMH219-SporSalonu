namespace YMH219_SporSalonu.Moduller;

partial class OdemeFormu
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
        uyelikEtiketi = new DevExpress.XtraEditors.LabelControl();
        uyelikSecici = new DevExpress.XtraEditors.ComboBoxEdit();
        tutarEtiketi = new DevExpress.XtraEditors.LabelControl();
        tutarSecici = new DevExpress.XtraEditors.SpinEdit();
        yontemEtiketi = new DevExpress.XtraEditors.LabelControl();
        yontemSecici = new DevExpress.XtraEditors.ComboBoxEdit();
        aciklamaEtiketi = new DevExpress.XtraEditors.LabelControl();
        aciklamaKutusu = new DevExpress.XtraEditors.TextEdit();
        kalanEtiketi = new DevExpress.XtraEditors.LabelControl();
        kaydetDugmesi = new DevExpress.XtraEditors.SimpleButton();
        vazgecDugmesi = new DevExpress.XtraEditors.SimpleButton();
        hataGosterici = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)uyelikSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)tutarSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)yontemSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)aciklamaKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hataGosterici).BeginInit();
        SuspendLayout();
        // 
        // uyelikEtiketi
        // 
        uyelikEtiketi.Location = new Point(24, 20);
        uyelikEtiketi.Name = "uyelikEtiketi";
        uyelikEtiketi.Text = "Borcu olan üyelik (üyenin adını yazmaya başlayın)";
        // 
        // uyelikSecici
        // 
        uyelikSecici.Location = new Point(24, 40);
        uyelikSecici.Name = "uyelikSecici";
        uyelikSecici.Size = new Size(472, 22);
        uyelikSecici.TabIndex = 0;
        uyelikSecici.Properties.AutoComplete = true;
        uyelikSecici.Properties.CaseSensitiveSearch = false;
        uyelikSecici.Properties.NullValuePrompt = "Örneğin Ayşe Yılmaz";
        uyelikSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        uyelikSecici.SelectedIndexChanged += UyelikSecici_SelectedIndexChanged;
        // 
        // tutarEtiketi
        // 
        tutarEtiketi.Location = new Point(24, 82);
        tutarEtiketi.Name = "tutarEtiketi";
        tutarEtiketi.Text = "Tutar (₺)";
        // 
        // tutarSecici
        // 
        tutarSecici.Location = new Point(24, 102);
        tutarSecici.Name = "tutarSecici";
        tutarSecici.Size = new Size(220, 22);
        tutarSecici.TabIndex = 1;
        tutarSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
        tutarSecici.Properties.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        tutarSecici.Properties.MaxValue = new decimal(new int[] { 100000, 0, 0, 0 });
        tutarSecici.Properties.IsFloatValue = false;
        tutarSecici.EditValueChanged += TutarSecici_EditValueChanged;
        // 
        // yontemEtiketi
        // 
        yontemEtiketi.Location = new Point(276, 82);
        yontemEtiketi.Name = "yontemEtiketi";
        yontemEtiketi.Text = "Yöntem";
        // 
        // yontemSecici
        // 
        yontemSecici.Location = new Point(276, 102);
        yontemSecici.Name = "yontemSecici";
        yontemSecici.Size = new Size(220, 22);
        yontemSecici.TabIndex = 2;
        yontemSecici.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        yontemSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        // 
        // aciklamaEtiketi
        // 
        aciklamaEtiketi.Location = new Point(24, 144);
        aciklamaEtiketi.Name = "aciklamaEtiketi";
        aciklamaEtiketi.Text = "Açıklama (isteğe bağlı)";
        // 
        // aciklamaKutusu
        // 
        aciklamaKutusu.Location = new Point(24, 164);
        aciklamaKutusu.Name = "aciklamaKutusu";
        aciklamaKutusu.Size = new Size(472, 22);
        aciklamaKutusu.TabIndex = 3;
        aciklamaKutusu.Properties.NullValuePrompt = "Örneğin 2. taksit";
        // 
        // kalanEtiketi
        // 
        kalanEtiketi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        kalanEtiketi.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        kalanEtiketi.Appearance.Options.UseForeColor = true;
        kalanEtiketi.Location = new Point(24, 206);
        kalanEtiketi.Name = "kalanEtiketi";
        kalanEtiketi.Size = new Size(472, 20);
        // 
        // kaydetDugmesi
        // 
        kaydetDugmesi.Location = new Point(254, 244);
        kaydetDugmesi.Name = "kaydetDugmesi";
        kaydetDugmesi.Size = new Size(110, 32);
        kaydetDugmesi.TabIndex = 4;
        kaydetDugmesi.Text = "Ödemeyi al";
        kaydetDugmesi.Click += KaydetDugmesi_Click;
        // 
        // vazgecDugmesi
        // 
        vazgecDugmesi.DialogResult = DialogResult.Cancel;
        vazgecDugmesi.Location = new Point(386, 244);
        vazgecDugmesi.Name = "vazgecDugmesi";
        vazgecDugmesi.Size = new Size(110, 32);
        vazgecDugmesi.TabIndex = 5;
        vazgecDugmesi.Text = "Vazgeç";
        // 
        // hataGosterici
        // 
        hataGosterici.ContainerControl = this;
        // 
        // OdemeFormu
        // 
        AcceptButton = kaydetDugmesi;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = vazgecDugmesi;
        ClientSize = new Size(520, 296);
        Controls.Add(kaydetDugmesi);
        Controls.Add(vazgecDugmesi);
        Controls.Add(uyelikEtiketi);
        Controls.Add(uyelikSecici);
        Controls.Add(tutarEtiketi);
        Controls.Add(tutarSecici);
        Controls.Add(yontemEtiketi);
        Controls.Add(yontemSecici);
        Controls.Add(aciklamaEtiketi);
        Controls.Add(aciklamaKutusu);
        Controls.Add(kalanEtiketi);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "OdemeFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ödeme al";
        ((System.ComponentModel.ISupportInitialize)uyelikSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)tutarSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)yontemSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)aciklamaKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)hataGosterici).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl uyelikEtiketi;
    private DevExpress.XtraEditors.ComboBoxEdit uyelikSecici;
    private DevExpress.XtraEditors.LabelControl tutarEtiketi;
    private DevExpress.XtraEditors.SpinEdit tutarSecici;
    private DevExpress.XtraEditors.LabelControl yontemEtiketi;
    private DevExpress.XtraEditors.ComboBoxEdit yontemSecici;
    private DevExpress.XtraEditors.LabelControl aciklamaEtiketi;
    private DevExpress.XtraEditors.TextEdit aciklamaKutusu;
    private DevExpress.XtraEditors.LabelControl kalanEtiketi;
    private DevExpress.XtraEditors.SimpleButton kaydetDugmesi;
    private DevExpress.XtraEditors.SimpleButton vazgecDugmesi;
    private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider hataGosterici;
}
