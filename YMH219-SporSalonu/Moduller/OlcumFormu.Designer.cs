namespace YMH219_SporSalonu.Moduller;

partial class OlcumFormu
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
        sonEtiketi = new DevExpress.XtraEditors.LabelControl();
        tarihEtiketi = new DevExpress.XtraEditors.LabelControl();
        tarihKutusu = new DevExpress.XtraEditors.DateEdit();
        kiloEtiketi = new DevExpress.XtraEditors.LabelControl();
        kiloKutusu = new DevExpress.XtraEditors.TextEdit();
        boyEtiketi = new DevExpress.XtraEditors.LabelControl();
        boyKutusu = new DevExpress.XtraEditors.TextEdit();
        yagEtiketi = new DevExpress.XtraEditors.LabelControl();
        yagKutusu = new DevExpress.XtraEditors.TextEdit();
        kasEtiketi = new DevExpress.XtraEditors.LabelControl();
        kasKutusu = new DevExpress.XtraEditors.TextEdit();
        belEtiketi = new DevExpress.XtraEditors.LabelControl();
        belKutusu = new DevExpress.XtraEditors.TextEdit();
        kalcaEtiketi = new DevExpress.XtraEditors.LabelControl();
        kalcaKutusu = new DevExpress.XtraEditors.TextEdit();
        gogusEtiketi = new DevExpress.XtraEditors.LabelControl();
        gogusKutusu = new DevExpress.XtraEditors.TextEdit();
        kolEtiketi = new DevExpress.XtraEditors.LabelControl();
        kolKutusu = new DevExpress.XtraEditors.TextEdit();
        notEtiketi = new DevExpress.XtraEditors.LabelControl();
        notKutusu = new DevExpress.XtraEditors.MemoEdit();
        ozetEtiketi = new DevExpress.XtraEditors.LabelControl();
        kaydetDugmesi = new DevExpress.XtraEditors.SimpleButton();
        vazgecDugmesi = new DevExpress.XtraEditors.SimpleButton();
        hataGosterici = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)tarihKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)tarihKutusu.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)kiloKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)boyKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)yagKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)kasKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)belKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)kalcaKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gogusKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)kolKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)notKutusu.Properties).BeginInit();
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
        // sonEtiketi
        // 
        sonEtiketi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        sonEtiketi.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        sonEtiketi.Appearance.Options.UseForeColor = true;
        sonEtiketi.Location = new Point(24, 46);
        sonEtiketi.Name = "sonEtiketi";
        sonEtiketi.Size = new Size(472, 17);
        // 
        // tarihEtiketi
        // 
        tarihEtiketi.Text = "Tarih";
        tarihEtiketi.Location = new Point(24, 76);
        tarihEtiketi.Name = "tarihEtiketi";
        // 
        // tarihKutusu
        // 
        tarihKutusu.TabIndex = 0;
        tarihKutusu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        tarihKutusu.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        tarihKutusu.Location = new Point(24, 96);
        tarihKutusu.Name = "tarihKutusu";
        tarihKutusu.Size = new Size(140, 22);
        // 
        // kiloEtiketi
        // 
        kiloEtiketi.Text = "Kilo (kg)";
        kiloEtiketi.Location = new Point(184, 76);
        kiloEtiketi.Name = "kiloEtiketi";
        // 
        // kiloKutusu
        // 
        kiloKutusu.TabIndex = 1;
        kiloKutusu.EditValueChanged += Deger_Degisti;
        kiloKutusu.Location = new Point(184, 96);
        kiloKutusu.Name = "kiloKutusu";
        kiloKutusu.Size = new Size(100, 22);
        // 
        // boyEtiketi
        // 
        boyEtiketi.Text = "Boy (cm)";
        boyEtiketi.Location = new Point(304, 76);
        boyEtiketi.Name = "boyEtiketi";
        // 
        // boyKutusu
        // 
        boyKutusu.TabIndex = 2;
        boyKutusu.EditValueChanged += Deger_Degisti;
        boyKutusu.Location = new Point(304, 96);
        boyKutusu.Name = "boyKutusu";
        boyKutusu.Size = new Size(100, 22);
        // 
        // yagEtiketi
        // 
        yagEtiketi.Text = "Yağ oranı (%)";
        yagEtiketi.Location = new Point(24, 132);
        yagEtiketi.Name = "yagEtiketi";
        // 
        // yagKutusu
        // 
        yagKutusu.TabIndex = 3;
        yagKutusu.EditValueChanged += Deger_Degisti;
        yagKutusu.Location = new Point(24, 152);
        yagKutusu.Name = "yagKutusu";
        yagKutusu.Size = new Size(100, 22);
        // 
        // kasEtiketi
        // 
        kasEtiketi.Text = "Kas kütlesi (kg)";
        kasEtiketi.Location = new Point(144, 132);
        kasEtiketi.Name = "kasEtiketi";
        // 
        // kasKutusu
        // 
        kasKutusu.TabIndex = 4;
        kasKutusu.EditValueChanged += Deger_Degisti;
        kasKutusu.Location = new Point(144, 152);
        kasKutusu.Name = "kasKutusu";
        kasKutusu.Size = new Size(100, 22);
        // 
        // belEtiketi
        // 
        belEtiketi.Text = "Bel (cm)";
        belEtiketi.Location = new Point(24, 188);
        belEtiketi.Name = "belEtiketi";
        // 
        // belKutusu
        // 
        belKutusu.TabIndex = 5;
        belKutusu.EditValueChanged += Deger_Degisti;
        belKutusu.Location = new Point(24, 208);
        belKutusu.Name = "belKutusu";
        belKutusu.Size = new Size(100, 22);
        // 
        // kalcaEtiketi
        // 
        kalcaEtiketi.Text = "Kalça (cm)";
        kalcaEtiketi.Location = new Point(144, 188);
        kalcaEtiketi.Name = "kalcaEtiketi";
        // 
        // kalcaKutusu
        // 
        kalcaKutusu.TabIndex = 6;
        kalcaKutusu.EditValueChanged += Deger_Degisti;
        kalcaKutusu.Location = new Point(144, 208);
        kalcaKutusu.Name = "kalcaKutusu";
        kalcaKutusu.Size = new Size(100, 22);
        // 
        // gogusEtiketi
        // 
        gogusEtiketi.Text = "Göğüs (cm)";
        gogusEtiketi.Location = new Point(264, 188);
        gogusEtiketi.Name = "gogusEtiketi";
        // 
        // gogusKutusu
        // 
        gogusKutusu.TabIndex = 7;
        gogusKutusu.EditValueChanged += Deger_Degisti;
        gogusKutusu.Location = new Point(264, 208);
        gogusKutusu.Name = "gogusKutusu";
        gogusKutusu.Size = new Size(100, 22);
        // 
        // kolEtiketi
        // 
        kolEtiketi.Text = "Kol (cm)";
        kolEtiketi.Location = new Point(384, 188);
        kolEtiketi.Name = "kolEtiketi";
        // 
        // kolKutusu
        // 
        kolKutusu.TabIndex = 8;
        kolKutusu.EditValueChanged += Deger_Degisti;
        kolKutusu.Location = new Point(384, 208);
        kolKutusu.Name = "kolKutusu";
        kolKutusu.Size = new Size(112, 22);
        // 
        // notEtiketi
        // 
        notEtiketi.Text = "Not (isteğe bağlı)";
        notEtiketi.Location = new Point(24, 244);
        notEtiketi.Name = "notEtiketi";
        // 
        // notKutusu
        // 
        notKutusu.TabIndex = 9;
        notKutusu.Properties.MaxLength = 300;
        notKutusu.Properties.NullValuePrompt = "Örneğin sabah aç karnına ölçüldü";
        notKutusu.Location = new Point(24, 264);
        notKutusu.Name = "notKutusu";
        notKutusu.Size = new Size(472, 52);
        // 
        // ozetEtiketi
        // 
        ozetEtiketi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        ozetEtiketi.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        ozetEtiketi.Appearance.Options.UseForeColor = true;
        ozetEtiketi.Location = new Point(24, 330);
        ozetEtiketi.Name = "ozetEtiketi";
        ozetEtiketi.Size = new Size(472, 34);
        // 
        // kaydetDugmesi
        // 
        kaydetDugmesi.TabIndex = 10;
        kaydetDugmesi.Text = "Kaydet";
        kaydetDugmesi.Click += KaydetDugmesi_Click;
        kaydetDugmesi.Location = new Point(254, 378);
        kaydetDugmesi.Name = "kaydetDugmesi";
        kaydetDugmesi.Size = new Size(110, 32);
        // 
        // vazgecDugmesi
        // 
        vazgecDugmesi.DialogResult = DialogResult.Cancel;
        vazgecDugmesi.TabIndex = 11;
        vazgecDugmesi.Text = "Vazgeç";
        vazgecDugmesi.Location = new Point(386, 378);
        vazgecDugmesi.Name = "vazgecDugmesi";
        vazgecDugmesi.Size = new Size(110, 32);
        // 
        // hataGosterici
        // 
        hataGosterici.ContainerControl = this;
        // 
        // OlcumFormu
        // 
        AcceptButton = kaydetDugmesi;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = vazgecDugmesi;
        ClientSize = new Size(520, 430);
        Controls.Add(uyeEtiketi);
        Controls.Add(sonEtiketi);
        Controls.Add(tarihEtiketi);
        Controls.Add(tarihKutusu);
        Controls.Add(kiloEtiketi);
        Controls.Add(kiloKutusu);
        Controls.Add(boyEtiketi);
        Controls.Add(boyKutusu);
        Controls.Add(yagEtiketi);
        Controls.Add(yagKutusu);
        Controls.Add(kasEtiketi);
        Controls.Add(kasKutusu);
        Controls.Add(belEtiketi);
        Controls.Add(belKutusu);
        Controls.Add(kalcaEtiketi);
        Controls.Add(kalcaKutusu);
        Controls.Add(gogusEtiketi);
        Controls.Add(gogusKutusu);
        Controls.Add(kolEtiketi);
        Controls.Add(kolKutusu);
        Controls.Add(notEtiketi);
        Controls.Add(notKutusu);
        Controls.Add(ozetEtiketi);
        Controls.Add(kaydetDugmesi);
        Controls.Add(vazgecDugmesi);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "OlcumFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Yeni ölçüm";
        ((System.ComponentModel.ISupportInitialize)tarihKutusu.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)tarihKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)kiloKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)boyKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)yagKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)kasKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)belKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)kalcaKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)gogusKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)kolKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)notKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)hataGosterici).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl uyeEtiketi;
    private DevExpress.XtraEditors.LabelControl sonEtiketi;
    private DevExpress.XtraEditors.LabelControl tarihEtiketi;
    private DevExpress.XtraEditors.DateEdit tarihKutusu;
    private DevExpress.XtraEditors.LabelControl kiloEtiketi;
    private DevExpress.XtraEditors.TextEdit kiloKutusu;
    private DevExpress.XtraEditors.LabelControl boyEtiketi;
    private DevExpress.XtraEditors.TextEdit boyKutusu;
    private DevExpress.XtraEditors.LabelControl yagEtiketi;
    private DevExpress.XtraEditors.TextEdit yagKutusu;
    private DevExpress.XtraEditors.LabelControl kasEtiketi;
    private DevExpress.XtraEditors.TextEdit kasKutusu;
    private DevExpress.XtraEditors.LabelControl belEtiketi;
    private DevExpress.XtraEditors.TextEdit belKutusu;
    private DevExpress.XtraEditors.LabelControl kalcaEtiketi;
    private DevExpress.XtraEditors.TextEdit kalcaKutusu;
    private DevExpress.XtraEditors.LabelControl gogusEtiketi;
    private DevExpress.XtraEditors.TextEdit gogusKutusu;
    private DevExpress.XtraEditors.LabelControl kolEtiketi;
    private DevExpress.XtraEditors.TextEdit kolKutusu;
    private DevExpress.XtraEditors.LabelControl notEtiketi;
    private DevExpress.XtraEditors.MemoEdit notKutusu;
    private DevExpress.XtraEditors.LabelControl ozetEtiketi;
    private DevExpress.XtraEditors.SimpleButton kaydetDugmesi;
    private DevExpress.XtraEditors.SimpleButton vazgecDugmesi;
    private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider hataGosterici;
}
