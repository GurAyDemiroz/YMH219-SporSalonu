namespace YMH219_SporSalonu.Moduller;

partial class PersonelFormu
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
        soyadEtiketi = new DevExpress.XtraEditors.LabelControl();
        soyadKutusu = new DevExpress.XtraEditors.TextEdit();
        rolEtiketi = new DevExpress.XtraEditors.LabelControl();
        rolSecici = new DevExpress.XtraEditors.ComboBoxEdit();
        aktifKutusu = new DevExpress.XtraEditors.CheckEdit();
        telefonEtiketi = new DevExpress.XtraEditors.LabelControl();
        telefonKutusu = new DevExpress.XtraEditors.TextEdit();
        uzmanlikEtiketi = new DevExpress.XtraEditors.LabelControl();
        uzmanlikKutusu = new DevExpress.XtraEditors.TextEdit();
        ucretEtiketi = new DevExpress.XtraEditors.LabelControl();
        ucretSecici = new DevExpress.XtraEditors.SpinEdit();
        hesapKutusu = new DevExpress.XtraEditors.CheckEdit();
        pinEtiketi = new DevExpress.XtraEditors.LabelControl();
        pinKutusu = new DevExpress.XtraEditors.TextEdit();
        pinBilgisi = new DevExpress.XtraEditors.LabelControl();
        bilgiEtiketi = new DevExpress.XtraEditors.LabelControl();
        kaydetDugmesi = new DevExpress.XtraEditors.SimpleButton();
        vazgecDugmesi = new DevExpress.XtraEditors.SimpleButton();
        hataGosterici = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)adKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)soyadKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)rolSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)aktifKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)telefonKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)uzmanlikKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)ucretSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hesapKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pinKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hataGosterici).BeginInit();
        SuspendLayout();
        // 
        // adEtiketi
        // 
        adEtiketi.Location = new Point(24, 20);
        adEtiketi.Name = "adEtiketi";
        adEtiketi.Text = "Ad";
        // 
        // adKutusu
        // 
        adKutusu.Location = new Point(24, 40);
        adKutusu.Name = "adKutusu";
        adKutusu.Size = new Size(220, 22);
        adKutusu.TabIndex = 0;
        adKutusu.Properties.NullValuePrompt = "Örneğin Ayşe";
        // 
        // soyadEtiketi
        // 
        soyadEtiketi.Location = new Point(276, 20);
        soyadEtiketi.Name = "soyadEtiketi";
        soyadEtiketi.Text = "Soyad";
        // 
        // soyadKutusu
        // 
        soyadKutusu.Location = new Point(276, 40);
        soyadKutusu.Name = "soyadKutusu";
        soyadKutusu.Size = new Size(220, 22);
        soyadKutusu.TabIndex = 1;
        soyadKutusu.Properties.NullValuePrompt = "Örneğin Kaya";
        // 
        // rolEtiketi
        // 
        rolEtiketi.Location = new Point(24, 82);
        rolEtiketi.Name = "rolEtiketi";
        rolEtiketi.Text = "Rol";
        // 
        // rolSecici
        // 
        rolSecici.Location = new Point(24, 102);
        rolSecici.Name = "rolSecici";
        rolSecici.Size = new Size(220, 22);
        rolSecici.TabIndex = 2;
        rolSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        rolSecici.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        rolSecici.SelectedIndexChanged += RolSecici_SelectedIndexChanged;
        // 
        // aktifKutusu
        // 
        aktifKutusu.Location = new Point(276, 103);
        aktifKutusu.Name = "aktifKutusu";
        aktifKutusu.Size = new Size(220, 20);
        aktifKutusu.TabIndex = 3;
        aktifKutusu.Properties.Caption = "Aktif";
        // 
        // telefonEtiketi
        // 
        telefonEtiketi.Location = new Point(24, 144);
        telefonEtiketi.Name = "telefonEtiketi";
        telefonEtiketi.Text = "Cep telefonu (antrenör)";
        // 
        // telefonKutusu
        // 
        telefonKutusu.Location = new Point(24, 164);
        telefonKutusu.Name = "telefonKutusu";
        telefonKutusu.Size = new Size(220, 22);
        telefonKutusu.TabIndex = 4;
        telefonKutusu.Properties.NullValuePrompt = "05xx xxx xx xx";
        // 
        // uzmanlikEtiketi
        // 
        uzmanlikEtiketi.Location = new Point(276, 144);
        uzmanlikEtiketi.Name = "uzmanlikEtiketi";
        uzmanlikEtiketi.Text = "Uzmanlık (antrenör)";
        // 
        // uzmanlikKutusu
        // 
        uzmanlikKutusu.Location = new Point(276, 164);
        uzmanlikKutusu.Name = "uzmanlikKutusu";
        uzmanlikKutusu.Size = new Size(220, 22);
        uzmanlikKutusu.TabIndex = 5;
        uzmanlikKutusu.Properties.NullValuePrompt = "Örneğin Pilates";
        // 
        // ucretEtiketi
        // 
        ucretEtiketi.Location = new Point(24, 206);
        ucretEtiketi.Name = "ucretEtiketi";
        ucretEtiketi.Text = "Saat ücreti (₺, antrenör)";
        // 
        // ucretSecici
        // 
        ucretSecici.Location = new Point(24, 226);
        ucretSecici.Name = "ucretSecici";
        ucretSecici.Size = new Size(220, 22);
        ucretSecici.TabIndex = 6;
        ucretSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
        ucretSecici.Properties.Increment = new decimal(new int[] { 50, 0, 0, 0 });
        ucretSecici.Properties.MaxValue = new decimal(new int[] { 10000, 0, 0, 0 });
        ucretSecici.Properties.IsFloatValue = false;
        // 
        // hesapKutusu
        // 
        hesapKutusu.Location = new Point(276, 227);
        hesapKutusu.Name = "hesapKutusu";
        hesapKutusu.Size = new Size(220, 20);
        hesapKutusu.TabIndex = 7;
        hesapKutusu.Properties.Caption = "Giriş hesabı (PIN ile girer)";
        hesapKutusu.CheckedChanged += HesapKutusu_CheckedChanged;
        // 
        // pinEtiketi
        // 
        pinEtiketi.Location = new Point(24, 268);
        pinEtiketi.Name = "pinEtiketi";
        pinEtiketi.Text = "Yeni PIN (6 rakam, isteğe bağlı)";
        // 
        // pinKutusu
        // 
        pinKutusu.Location = new Point(24, 288);
        pinKutusu.Name = "pinKutusu";
        pinKutusu.Size = new Size(220, 22);
        pinKutusu.TabIndex = 8;
        pinKutusu.Properties.MaxLength = 6;
        pinKutusu.Properties.UseSystemPasswordChar = true;
        pinKutusu.Properties.NullValuePrompt = "Boş bırakabilirsiniz";
        // 
        // pinBilgisi
        // 
        pinBilgisi.Location = new Point(276, 291);
        pinBilgisi.Name = "pinBilgisi";
        pinBilgisi.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        pinBilgisi.Text = "";
        // 
        // bilgiEtiketi
        // 
        bilgiEtiketi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        bilgiEtiketi.Location = new Point(24, 330);
        bilgiEtiketi.Name = "bilgiEtiketi";
        bilgiEtiketi.Size = new Size(472, 30);
        bilgiEtiketi.Text = "Pasif personel giriş ekranında görünmez. PIN düz saklanmaz, yalnız özeti tutulur; son aktif yönetici pasife alınamaz.";
        // 
        // kaydetDugmesi
        // 
        kaydetDugmesi.Location = new Point(254, 376);
        kaydetDugmesi.Name = "kaydetDugmesi";
        kaydetDugmesi.Size = new Size(110, 32);
        kaydetDugmesi.TabIndex = 9;
        kaydetDugmesi.Text = "Kaydet";
        kaydetDugmesi.Click += KaydetDugmesi_Click;
        // 
        // vazgecDugmesi
        // 
        vazgecDugmesi.DialogResult = DialogResult.Cancel;
        vazgecDugmesi.Location = new Point(386, 376);
        vazgecDugmesi.Name = "vazgecDugmesi";
        vazgecDugmesi.Size = new Size(110, 32);
        vazgecDugmesi.TabIndex = 10;
        vazgecDugmesi.Text = "Vazgeç";
        // 
        // hataGosterici
        // 
        hataGosterici.ContainerControl = this;
        // 
        // PersonelFormu
        // 
        AcceptButton = kaydetDugmesi;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = vazgecDugmesi;
        ClientSize = new Size(520, 428);
        Controls.Add(kaydetDugmesi);
        Controls.Add(vazgecDugmesi);
        Controls.Add(adEtiketi);
        Controls.Add(adKutusu);
        Controls.Add(soyadEtiketi);
        Controls.Add(soyadKutusu);
        Controls.Add(rolEtiketi);
        Controls.Add(rolSecici);
        Controls.Add(aktifKutusu);
        Controls.Add(telefonEtiketi);
        Controls.Add(telefonKutusu);
        Controls.Add(uzmanlikEtiketi);
        Controls.Add(uzmanlikKutusu);
        Controls.Add(ucretEtiketi);
        Controls.Add(ucretSecici);
        Controls.Add(hesapKutusu);
        Controls.Add(pinEtiketi);
        Controls.Add(pinKutusu);
        Controls.Add(pinBilgisi);
        Controls.Add(bilgiEtiketi);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PersonelFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Personel";
        ((System.ComponentModel.ISupportInitialize)adKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)soyadKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)rolSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)aktifKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)telefonKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)uzmanlikKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)ucretSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)hesapKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)pinKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)hataGosterici).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl adEtiketi;
    private DevExpress.XtraEditors.TextEdit adKutusu;
    private DevExpress.XtraEditors.LabelControl soyadEtiketi;
    private DevExpress.XtraEditors.TextEdit soyadKutusu;
    private DevExpress.XtraEditors.LabelControl rolEtiketi;
    private DevExpress.XtraEditors.ComboBoxEdit rolSecici;
    private DevExpress.XtraEditors.CheckEdit aktifKutusu;
    private DevExpress.XtraEditors.LabelControl telefonEtiketi;
    private DevExpress.XtraEditors.TextEdit telefonKutusu;
    private DevExpress.XtraEditors.LabelControl uzmanlikEtiketi;
    private DevExpress.XtraEditors.TextEdit uzmanlikKutusu;
    private DevExpress.XtraEditors.LabelControl ucretEtiketi;
    private DevExpress.XtraEditors.SpinEdit ucretSecici;
    private DevExpress.XtraEditors.CheckEdit hesapKutusu;
    private DevExpress.XtraEditors.LabelControl pinEtiketi;
    private DevExpress.XtraEditors.TextEdit pinKutusu;
    private DevExpress.XtraEditors.LabelControl pinBilgisi;
    private DevExpress.XtraEditors.LabelControl bilgiEtiketi;
    private DevExpress.XtraEditors.SimpleButton kaydetDugmesi;
    private DevExpress.XtraEditors.SimpleButton vazgecDugmesi;
    private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider hataGosterici;
}
