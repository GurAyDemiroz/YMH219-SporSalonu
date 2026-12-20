namespace YMH219_SporSalonu.Moduller;

partial class UyeFormu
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
        uyeNoEtiketi = new DevExpress.XtraEditors.LabelControl();
        uyeNoKutusu = new DevExpress.XtraEditors.TextEdit();
        adEtiketi = new DevExpress.XtraEditors.LabelControl();
        adKutusu = new DevExpress.XtraEditors.TextEdit();
        soyadEtiketi = new DevExpress.XtraEditors.LabelControl();
        soyadKutusu = new DevExpress.XtraEditors.TextEdit();
        telefonEtiketi = new DevExpress.XtraEditors.LabelControl();
        telefonKutusu = new DevExpress.XtraEditors.TextEdit();
        epostaEtiketi = new DevExpress.XtraEditors.LabelControl();
        epostaKutusu = new DevExpress.XtraEditors.TextEdit();
        dogumTarihiEtiketi = new DevExpress.XtraEditors.LabelControl();
        dogumTarihiSecici = new DevExpress.XtraEditors.DateEdit();
        cinsiyetEtiketi = new DevExpress.XtraEditors.LabelControl();
        cinsiyetSecici = new DevExpress.XtraEditors.ComboBoxEdit();
        hedefEtiketi = new DevExpress.XtraEditors.LabelControl();
        hedefSecici = new DevExpress.XtraEditors.ComboBoxEdit();
        antrenorEtiketi = new DevExpress.XtraEditors.LabelControl();
        antrenorSecici = new DevExpress.XtraEditors.ComboBoxEdit();
        acilKisiEtiketi = new DevExpress.XtraEditors.LabelControl();
        acilKisiKutusu = new DevExpress.XtraEditors.TextEdit();
        acilTelefonEtiketi = new DevExpress.XtraEditors.LabelControl();
        acilTelefonKutusu = new DevExpress.XtraEditors.TextEdit();
        saglikNotuEtiketi = new DevExpress.XtraEditors.LabelControl();
        saglikNotuKutusu = new DevExpress.XtraEditors.MemoEdit();
        kaydetDugmesi = new DevExpress.XtraEditors.SimpleButton();
        vazgecDugmesi = new DevExpress.XtraEditors.SimpleButton();
        hataGosterici = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)uyeNoKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)adKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)soyadKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)telefonKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)epostaKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dogumTarihiSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dogumTarihiSecici.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cinsiyetSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hedefSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)antrenorSecici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)acilKisiKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)acilTelefonKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)saglikNotuKutusu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hataGosterici).BeginInit();
        SuspendLayout();
        // 
        // uyeNoEtiketi
        // 
        uyeNoEtiketi.Location = new Point(24, 20);
        uyeNoEtiketi.Name = "uyeNoEtiketi";
        uyeNoEtiketi.Text = "Üye no";
        // 
        // uyeNoKutusu
        // 
        uyeNoKutusu.Location = new Point(24, 40);
        uyeNoKutusu.Name = "uyeNoKutusu";
        uyeNoKutusu.Size = new Size(280, 22);
        uyeNoKutusu.TabIndex = 0;
        uyeNoKutusu.Properties.ReadOnly = true;
        uyeNoKutusu.TabStop = false;
        // 
        // adEtiketi
        // 
        adEtiketi.Location = new Point(24, 82);
        adEtiketi.Name = "adEtiketi";
        adEtiketi.Text = "Ad";
        // 
        // adKutusu
        // 
        adKutusu.Location = new Point(24, 102);
        adKutusu.Name = "adKutusu";
        adKutusu.Size = new Size(280, 22);
        adKutusu.TabIndex = 1;
        // 
        // soyadEtiketi
        // 
        soyadEtiketi.Location = new Point(328, 82);
        soyadEtiketi.Name = "soyadEtiketi";
        soyadEtiketi.Text = "Soyad";
        // 
        // soyadKutusu
        // 
        soyadKutusu.Location = new Point(328, 102);
        soyadKutusu.Name = "soyadKutusu";
        soyadKutusu.Size = new Size(280, 22);
        soyadKutusu.TabIndex = 2;
        // 
        // telefonEtiketi
        // 
        telefonEtiketi.Location = new Point(24, 144);
        telefonEtiketi.Name = "telefonEtiketi";
        telefonEtiketi.Text = "Cep telefonu";
        // 
        // telefonKutusu
        // 
        telefonKutusu.Location = new Point(24, 164);
        telefonKutusu.Name = "telefonKutusu";
        telefonKutusu.Size = new Size(280, 22);
        telefonKutusu.TabIndex = 3;
        telefonKutusu.Properties.NullValuePrompt = "05xx xxx xx xx";
        // 
        // epostaEtiketi
        // 
        epostaEtiketi.Location = new Point(328, 144);
        epostaEtiketi.Name = "epostaEtiketi";
        epostaEtiketi.Text = "E-posta";
        // 
        // epostaKutusu
        // 
        epostaKutusu.Location = new Point(328, 164);
        epostaKutusu.Name = "epostaKutusu";
        epostaKutusu.Size = new Size(280, 22);
        epostaKutusu.TabIndex = 4;
        // 
        // dogumTarihiEtiketi
        // 
        dogumTarihiEtiketi.Location = new Point(24, 206);
        dogumTarihiEtiketi.Name = "dogumTarihiEtiketi";
        dogumTarihiEtiketi.Text = "Doğum tarihi";
        // 
        // dogumTarihiSecici
        // 
        dogumTarihiSecici.Location = new Point(24, 226);
        dogumTarihiSecici.Name = "dogumTarihiSecici";
        dogumTarihiSecici.Size = new Size(280, 22);
        dogumTarihiSecici.TabIndex = 5;
        dogumTarihiSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dogumTarihiSecici.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        // 
        // cinsiyetEtiketi
        // 
        cinsiyetEtiketi.Location = new Point(328, 206);
        cinsiyetEtiketi.Name = "cinsiyetEtiketi";
        cinsiyetEtiketi.Text = "Cinsiyet";
        // 
        // cinsiyetSecici
        // 
        cinsiyetSecici.Location = new Point(328, 226);
        cinsiyetSecici.Name = "cinsiyetSecici";
        cinsiyetSecici.Size = new Size(280, 22);
        cinsiyetSecici.TabIndex = 6;
        cinsiyetSecici.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cinsiyetSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        // 
        // hedefEtiketi
        // 
        hedefEtiketi.Location = new Point(24, 268);
        hedefEtiketi.Name = "hedefEtiketi";
        hedefEtiketi.Text = "Hedef";
        // 
        // hedefSecici
        // 
        hedefSecici.Location = new Point(24, 288);
        hedefSecici.Name = "hedefSecici";
        hedefSecici.Size = new Size(280, 22);
        hedefSecici.TabIndex = 7;
        hedefSecici.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        hedefSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        // 
        // antrenorEtiketi
        // 
        antrenorEtiketi.Location = new Point(328, 268);
        antrenorEtiketi.Name = "antrenorEtiketi";
        antrenorEtiketi.Text = "Antrenör";
        // 
        // antrenorSecici
        // 
        antrenorSecici.Location = new Point(328, 288);
        antrenorSecici.Name = "antrenorSecici";
        antrenorSecici.Size = new Size(280, 22);
        antrenorSecici.TabIndex = 8;
        antrenorSecici.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        antrenorSecici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        // 
        // acilKisiEtiketi
        // 
        acilKisiEtiketi.Location = new Point(24, 330);
        acilKisiEtiketi.Name = "acilKisiEtiketi";
        acilKisiEtiketi.Text = "Acil durumda aranacak kişi";
        // 
        // acilKisiKutusu
        // 
        acilKisiKutusu.Location = new Point(24, 350);
        acilKisiKutusu.Name = "acilKisiKutusu";
        acilKisiKutusu.Size = new Size(280, 22);
        acilKisiKutusu.TabIndex = 9;
        // 
        // acilTelefonEtiketi
        // 
        acilTelefonEtiketi.Location = new Point(328, 330);
        acilTelefonEtiketi.Name = "acilTelefonEtiketi";
        acilTelefonEtiketi.Text = "Acil telefon";
        // 
        // acilTelefonKutusu
        // 
        acilTelefonKutusu.Location = new Point(328, 350);
        acilTelefonKutusu.Name = "acilTelefonKutusu";
        acilTelefonKutusu.Size = new Size(280, 22);
        acilTelefonKutusu.TabIndex = 10;
        acilTelefonKutusu.Properties.NullValuePrompt = "05xx xxx xx xx";
        // 
        // saglikNotuEtiketi
        // 
        saglikNotuEtiketi.Location = new Point(24, 392);
        saglikNotuEtiketi.Name = "saglikNotuEtiketi";
        saglikNotuEtiketi.Text = "Sağlık notu (antrenör görür)";
        // 
        // saglikNotuKutusu
        // 
        saglikNotuKutusu.Location = new Point(24, 412);
        saglikNotuKutusu.Name = "saglikNotuKutusu";
        saglikNotuKutusu.Size = new Size(584, 64);
        saglikNotuKutusu.TabIndex = 11;
        // 
        // kaydetDugmesi
        // 
        kaydetDugmesi.Location = new Point(366, 496);
        kaydetDugmesi.Name = "kaydetDugmesi";
        kaydetDugmesi.Size = new Size(110, 32);
        kaydetDugmesi.TabIndex = 12;
        kaydetDugmesi.Text = "Kaydet";
        kaydetDugmesi.Click += KaydetDugmesi_Click;
        // 
        // vazgecDugmesi
        // 
        vazgecDugmesi.DialogResult = DialogResult.Cancel;
        vazgecDugmesi.Location = new Point(498, 496);
        vazgecDugmesi.Name = "vazgecDugmesi";
        vazgecDugmesi.Size = new Size(110, 32);
        vazgecDugmesi.TabIndex = 13;
        vazgecDugmesi.Text = "Vazgeç";
        // 
        // hataGosterici
        // 
        hataGosterici.ContainerControl = this;
        // 
        // UyeFormu
        // 
        AcceptButton = kaydetDugmesi;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = vazgecDugmesi;
        ClientSize = new Size(632, 548);
        Controls.Add(kaydetDugmesi);
        Controls.Add(vazgecDugmesi);
        Controls.Add(uyeNoEtiketi);
        Controls.Add(uyeNoKutusu);
        Controls.Add(adEtiketi);
        Controls.Add(adKutusu);
        Controls.Add(soyadEtiketi);
        Controls.Add(soyadKutusu);
        Controls.Add(telefonEtiketi);
        Controls.Add(telefonKutusu);
        Controls.Add(epostaEtiketi);
        Controls.Add(epostaKutusu);
        Controls.Add(dogumTarihiEtiketi);
        Controls.Add(dogumTarihiSecici);
        Controls.Add(cinsiyetEtiketi);
        Controls.Add(cinsiyetSecici);
        Controls.Add(hedefEtiketi);
        Controls.Add(hedefSecici);
        Controls.Add(antrenorEtiketi);
        Controls.Add(antrenorSecici);
        Controls.Add(acilKisiEtiketi);
        Controls.Add(acilKisiKutusu);
        Controls.Add(acilTelefonEtiketi);
        Controls.Add(acilTelefonKutusu);
        Controls.Add(saglikNotuEtiketi);
        Controls.Add(saglikNotuKutusu);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "UyeFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Üye";
        ((System.ComponentModel.ISupportInitialize)uyeNoKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)adKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)soyadKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)telefonKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)epostaKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dogumTarihiSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dogumTarihiSecici.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cinsiyetSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)hedefSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)antrenorSecici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)acilKisiKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)acilTelefonKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)saglikNotuKutusu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)hataGosterici).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl uyeNoEtiketi;
    private DevExpress.XtraEditors.TextEdit uyeNoKutusu;
    private DevExpress.XtraEditors.LabelControl adEtiketi;
    private DevExpress.XtraEditors.TextEdit adKutusu;
    private DevExpress.XtraEditors.LabelControl soyadEtiketi;
    private DevExpress.XtraEditors.TextEdit soyadKutusu;
    private DevExpress.XtraEditors.LabelControl telefonEtiketi;
    private DevExpress.XtraEditors.TextEdit telefonKutusu;
    private DevExpress.XtraEditors.LabelControl epostaEtiketi;
    private DevExpress.XtraEditors.TextEdit epostaKutusu;
    private DevExpress.XtraEditors.LabelControl dogumTarihiEtiketi;
    private DevExpress.XtraEditors.DateEdit dogumTarihiSecici;
    private DevExpress.XtraEditors.LabelControl cinsiyetEtiketi;
    private DevExpress.XtraEditors.ComboBoxEdit cinsiyetSecici;
    private DevExpress.XtraEditors.LabelControl hedefEtiketi;
    private DevExpress.XtraEditors.ComboBoxEdit hedefSecici;
    private DevExpress.XtraEditors.LabelControl antrenorEtiketi;
    private DevExpress.XtraEditors.ComboBoxEdit antrenorSecici;
    private DevExpress.XtraEditors.LabelControl acilKisiEtiketi;
    private DevExpress.XtraEditors.TextEdit acilKisiKutusu;
    private DevExpress.XtraEditors.LabelControl acilTelefonEtiketi;
    private DevExpress.XtraEditors.TextEdit acilTelefonKutusu;
    private DevExpress.XtraEditors.LabelControl saglikNotuEtiketi;
    private DevExpress.XtraEditors.MemoEdit saglikNotuKutusu;
    private DevExpress.XtraEditors.SimpleButton kaydetDugmesi;
    private DevExpress.XtraEditors.SimpleButton vazgecDugmesi;
    private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider hataGosterici;
}
