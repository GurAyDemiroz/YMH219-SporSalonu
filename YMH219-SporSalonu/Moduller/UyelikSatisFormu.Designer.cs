namespace YMH219_SporSalonu.Moduller;

partial class UyelikSatisFormu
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
        paketEtiketi = new DevExpress.XtraEditors.LabelControl();
        paketSecici = new DevExpress.XtraEditors.ComboBoxEdit();
        baslangicEtiketi = new DevExpress.XtraEditors.LabelControl();
        baslangicSecici = new DevExpress.XtraEditors.DateEdit();
        ozetEtiketi = new DevExpress.XtraEditors.LabelControl();
        kaydetDugmesi = new DevExpress.XtraEditors.SimpleButton();
        vazgecDugmesi = new DevExpress.XtraEditors.SimpleButton();
        hataGosterici = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)uyeSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)paketSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)baslangicSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)baslangicSecici.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hataGosterici).BeginInit();
        SuspendLayout();
        // 
        // uyeEtiketi
        // 
        uyeEtiketi.Location = new Point(24, 20);
        uyeEtiketi.Name = "uyeEtiketi";
        uyeEtiketi.Text = "Üye (adını yazmaya başlayın)";
        // 
        // uyeSecici
        // 
        uyeSecici.Location = new Point(24, 40);
        uyeSecici.Name = "uyeSecici";
        uyeSecici.Size = new Size(472, 22);
        uyeSecici.TabIndex = 0;
        uyeSecici.Properties.AutoComplete = true;
        uyeSecici.Properties.CaseSensitiveSearch = false;
        uyeSecici.Properties.NullValuePrompt = "Örneğin Ayşe Yılmaz";
        uyeSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        // 
        // paketEtiketi
        // 
        paketEtiketi.Location = new Point(24, 82);
        paketEtiketi.Name = "paketEtiketi";
        paketEtiketi.Text = "Paket";
        // 
        // paketSecici
        // 
        paketSecici.Location = new Point(24, 102);
        paketSecici.Name = "paketSecici";
        paketSecici.Size = new Size(280, 22);
        paketSecici.TabIndex = 1;
        paketSecici.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        paketSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        paketSecici.SelectedIndexChanged += Secim_Degisti;
        // 
        // baslangicEtiketi
        // 
        baslangicEtiketi.Location = new Point(328, 82);
        baslangicEtiketi.Name = "baslangicEtiketi";
        baslangicEtiketi.Text = "Başlangıç";
        // 
        // baslangicSecici
        // 
        baslangicSecici.Location = new Point(328, 102);
        baslangicSecici.Name = "baslangicSecici";
        baslangicSecici.Size = new Size(168, 22);
        baslangicSecici.TabIndex = 2;
        baslangicSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        baslangicSecici.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        baslangicSecici.DateTimeChanged += Secim_Degisti;
        // 
        // ozetEtiketi
        // 
        ozetEtiketi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        ozetEtiketi.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        ozetEtiketi.Appearance.Options.UseForeColor = true;
        ozetEtiketi.Location = new Point(24, 146);
        ozetEtiketi.Name = "ozetEtiketi";
        ozetEtiketi.Size = new Size(472, 34);
        // 
        // kaydetDugmesi
        // 
        kaydetDugmesi.Location = new Point(254, 200);
        kaydetDugmesi.Name = "kaydetDugmesi";
        kaydetDugmesi.Size = new Size(110, 32);
        kaydetDugmesi.TabIndex = 3;
        kaydetDugmesi.Text = "Satışı kaydet";
        kaydetDugmesi.Click += KaydetDugmesi_Click;
        // 
        // vazgecDugmesi
        // 
        vazgecDugmesi.DialogResult = DialogResult.Cancel;
        vazgecDugmesi.Location = new Point(386, 200);
        vazgecDugmesi.Name = "vazgecDugmesi";
        vazgecDugmesi.Size = new Size(110, 32);
        vazgecDugmesi.TabIndex = 4;
        vazgecDugmesi.Text = "Vazgeç";
        // 
        // hataGosterici
        // 
        hataGosterici.ContainerControl = this;
        // 
        // UyelikSatisFormu
        // 
        AcceptButton = kaydetDugmesi;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = vazgecDugmesi;
        ClientSize = new Size(520, 252);
        Controls.Add(kaydetDugmesi);
        Controls.Add(vazgecDugmesi);
        Controls.Add(uyeEtiketi);
        Controls.Add(uyeSecici);
        Controls.Add(paketEtiketi);
        Controls.Add(paketSecici);
        Controls.Add(baslangicEtiketi);
        Controls.Add(baslangicSecici);
        Controls.Add(ozetEtiketi);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "UyelikSatisFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Yeni üyelik";
        ((System.ComponentModel.ISupportInitialize)uyeSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)paketSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)baslangicSecici.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)baslangicSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)hataGosterici).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl uyeEtiketi;
    private DevExpress.XtraEditors.ComboBoxEdit uyeSecici;
    private DevExpress.XtraEditors.LabelControl paketEtiketi;
    private DevExpress.XtraEditors.ComboBoxEdit paketSecici;
    private DevExpress.XtraEditors.LabelControl baslangicEtiketi;
    private DevExpress.XtraEditors.DateEdit baslangicSecici;
    private DevExpress.XtraEditors.LabelControl ozetEtiketi;
    private DevExpress.XtraEditors.SimpleButton kaydetDugmesi;
    private DevExpress.XtraEditors.SimpleButton vazgecDugmesi;
    private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider hataGosterici;
}
