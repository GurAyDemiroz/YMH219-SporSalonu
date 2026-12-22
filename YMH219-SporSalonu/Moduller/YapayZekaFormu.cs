using System.ComponentModel;
using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Antrenman programını yazacak modeli seçme penceresi: yerel Ollama ya da kullanıcının anahtarıyla bir API.
/// </summary>
/// <remarks>
/// Ayarlar ekranından ve program formundan açılır; yalnız <see cref="Yetki.ProgramIsleri"/> olan roller
/// (Yönetici, Antrenör) kaydedebilir. Anahtar kutusu kayıtlı anahtarı hiçbir zaman göstermez: boş bırakılırsa
/// kayıtlı anahtar kalır, yazılırsa yenisi şifrelenip saklanır. "Bağlantıyı dene" kaydetmeden, kutulardaki
/// değerlerle dener.
/// </remarks>
public partial class YapayZekaFormu : XtraForm
{
    /// <summary>
    /// Pencere kapanırsa süren denemeyi keser.
    /// </summary>
    private readonly CancellationTokenSource iptal = new CancellationTokenSource();

    private bool yukleniyor;

    /// <summary>
    /// Seçili olmayan kaynağın modeli: Ollama ile API arasında geçince iki kutu değeri yer değiştirir.
    /// </summary>
    private string oburModel = "";

    /// <summary>
    /// Model listesinin bir satırı.
    /// </summary>
    private record ModelSatiri(string Ad, string Aciklama, string Maliyet)
    {
        public override string ToString()
        {
            return Ad;
        }
    }

    public YapayZekaFormu()
    {
        InitializeComponent();
        Pencere.Hazirla(this);
        Tema.IkincilYaziyaBoya(bilgiEtiketi);
        Vurgu.DugmeyiBoya(kaydetDugmesi);
        foreach (ApiSaglayici saglayici in YapayZekaAyari.Saglayicilar)
            saglayiciSecici.Properties.Items.Add(new Secenek<string>(saglayici.Kod, saglayici.Ad));

        YapayZekaAyari ayar = YapayZekaAyari.Oku();
        yukleniyor = true;
        kaynakSecici.SelectedIndex = ayar.Kaynak == MetinKaynagi.Api ? 1 : 0;
        saglayiciSecici.SelectedIndex = YapayZekaAyari
            .Saglayicilar.ToList()
            .FindIndex(s => s.Kod == YapayZekaAyari.SaglayiciBul(ayar.Saglayici).Kod);
        adresKutusu.Text = ayar.ApiAdresi;
        modelKutusu.Text = ApiSecili ? ayar.ApiModeli : ayar.GecerliOllamaModeli();
        oburModel = ApiSecili ? ayar.GecerliOllamaModeli() : ayar.ApiModeli;
        yukleniyor = false;
        AnahtarDurumunuGoster();
        AlanlariAyarla();
        ModelleriListele();
    }

    private bool ApiSecili => kaynakSecici.SelectedIndex == 1;

    private string SaglayiciKodu =>
        (saglayiciSecici.SelectedItem as Secenek<string>)?.Deger ?? "ozel";

    /// <summary>
    /// API alanlarını yalnız API seçiliyken açar ve gizlilik cümlesini kaynağa göre yazar.
    /// </summary>
    private void AlanlariAyarla()
    {
        foreach (
            Control denetim in new Control[]
            {
                saglayiciSecici,
                adresKutusu,
                anahtarKutusu,
                anahtarSilDugmesi,
            }
        )
            denetim.Enabled = ApiSecili;
        anahtarSilDugmesi.Enabled = ApiSecili && AnahtarKasasi.VarMi;

        bilgiEtiketi.Text = ApiSecili
            ? "İstem internetteki sağlayıcıya gider. Üyenin adı, telefonu ve sağlık notu gönderilmez; "
                + "yaşı, cinsiyeti, hedefi ve son ölçümü gider. Anahtar bu Windows kullanıcısına şifreli "
                + "saklanır."
            : "İnternet gerekmez, bilgi bilgisayardan çıkmaz. Ekran kartı yoksa bir program birkaç "
                + "dakika sürebilir.";
    }

    /// <summary>
    /// Model listesini kaynağa göre doldurur: API'de sağlayıcının önerilen modelleri, Ollama'da yüklü olanlar.
    /// </summary>
    private void ModelleriListele()
    {
        modelKutusu.Properties.Items.Clear();
        MaliyetiGoster();
        if (!ApiSecili)
        {
            OllamaModelleriniListele();
            return;
        }
        foreach (ModelSecenegi model in YapayZekaAyari.SaglayiciBul(SaglayiciKodu).Modeller)
            modelKutusu.Properties.Items.Add(
                new ModelSatiri(
                    model.Ad,
                    model.Aciklama + (model.UcretsizKatman ? " · ücretsiz katmanı var" : ""),
                    model.KisaMaliyet(DateTime.Today)
                )
            );
    }

    /// <summary>
    /// Bu bilgisayardaki Ollama'nın modellerini listeye ekler; Ollama yoksa nereden kurulacağını söyler.
    /// </summary>
    private async void OllamaModelleriniListele()
    {
        try
        {
            List<(string Ad, long Boyut)> modeller = await OllamaIstemcisi.YukluModellerAsync(
                Ayarlar.OllamaAdresi,
                iptal.Token
            );
            // Cevap beklenirken API'ye geçilmiş ya da liste ikinci kez istenmiş olabilir.
            if (ApiSecili || IsDisposed)
                return;
            modelKutusu.Properties.Items.Clear();
            foreach ((string ad, long boyut) in modeller)
                modelKutusu.Properties.Items.Add(
                    new ModelSatiri(ad, $"Bu bilgisayarda yüklü · {boyut / 1e9:0.0} GB", "ücretsiz")
                );
            if (modeller.Count == 0)
                durumEtiketi.Text =
                    "Ollama açık ama yüklü model yok. Komut isteminde "
                    + $"\"ollama pull {Ayarlar.OllamaModeli}\" yazıp indirin.";
        }
        catch (OperationCanceledException)
        {
            // Pencere kapandı.
        }
        catch (MetinUretilemediException hata)
        {
            if (!ApiSecili && !IsDisposed)
                durumEtiketi.Text = hata.Message;
        }
    }

    /// <summary>
    /// Kutudaki modelin program başına tahmini maliyetini yazar.
    /// </summary>
    private void MaliyetiGoster()
    {
        string cumle;
        if (!ApiSecili)
            cumle =
                Vurgula("Ücretsiz")
                + ", bu bilgisayarda çalışır. Listede Ollama'da yüklü modeller var.";
        else if (YapayZekaAyari.ModelBul(SaglayiciKodu, modelKutusu.Text) is ModelSecenegi model)
            cumle = model
                .MaliyetCumlesi(DateTime.Today)
                .Replace(model.Tutar(DateTime.Today), Vurgula(model.Tutar(DateTime.Today)));
        else
            cumle = "Bu modelin maliyeti bilinmiyor; sağlayıcının fiyat sayfasına bakın.";
        maliyetEtiketi.Text = cumle;
    }

    /// <summary>
    /// Yazıyı seçili vurgu renginde kalın gösteren etiket biçimi.
    /// </summary>
    private static string Vurgula(string yazi)
    {
        return $"<b><color={Vurgu.YaziTonu}>{yazi}</color></b>";
    }

    /// <summary>
    /// Kutuyu boşaltır; kayıtlı anahtar varsa bunu kutunun içinde soluk yazıyla söyler.
    /// </summary>
    private void AnahtarDurumunuGoster()
    {
        anahtarKutusu.Text = "";
        anahtarKutusu.Properties.NullValuePrompt = AnahtarKasasi.VarMi
            ? "Kayıtlı anahtar var (değiştirmek için yenisini yazın)"
            : "Sağlayıcıdan aldığınız anahtarı yapıştırın";
    }

    /// <summary>
    /// Kutulardaki değerlerden (kaydetmeden) bir ayar nesnesi kurar.
    /// </summary>
    private YapayZekaAyari FormdakiAyar()
    {
        string ollamaModeli = ApiSecili ? oburModel : modelKutusu.Text.Trim();
        return new YapayZekaAyari
        {
            Kaynak = ApiSecili ? MetinKaynagi.Api : MetinKaynagi.Ollama,
            Saglayici = SaglayiciKodu,
            ApiAdresi = adresKutusu.Text.Trim(),
            ApiModeli = ApiSecili ? modelKutusu.Text.Trim() : oburModel,
            // appsettings.json'daki model seçiliyse boş yazılır; dosya değişince ayar da onu izler.
            OllamaModeli = ollamaModeli == Ayarlar.OllamaModeli ? "" : ollamaModeli,
        };
    }

    /// <summary>
    /// Kutuya yazılan anahtar; boşsa kayıtlı olan.
    /// </summary>
    private string Anahtar()
    {
        string yazilan = anahtarKutusu.Text.Trim();
        return yazilan.Length > 0 ? yazilan : AnahtarKasasi.Oku();
    }

    /// <summary>
    /// API seçiliyse adresi, modeli ve anahtarı denetler; sorun varsa durum satırına yazıp false döndürür.
    /// </summary>
    private bool ApiAlanlariGecerli()
    {
        if (!ApiSecili)
            return true;
        string hata = "";
        if (!ApiIstemcisi.AdresUygunMu(adresKutusu.Text, out hata))
            adresKutusu.Focus();
        else if (modelKutusu.Text.Trim().Length == 0)
        {
            hata = "Model adını yazın (sağlayıcının belgesindeki ad, örneğin gemini-3.8-flash).";
            modelKutusu.Focus();
        }
        else if (Anahtar().Length == 0)
        {
            hata = "API anahtarını girin.";
            anahtarKutusu.Focus();
        }
        durumEtiketi.Text = hata;
        return hata.Length == 0;
    }

    private void KaynakSecici_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (yukleniyor)
            return;
        durumEtiketi.Text = "";
        (modelKutusu.Text, oburModel) = (oburModel, modelKutusu.Text.Trim());
        AlanlariAyarla();
        ModelleriListele();
    }

    private void ModelKutusu_EditValueChanged(object? sender, EventArgs e)
    {
        MaliyetiGoster();
    }

    /// <summary>
    /// Liste açılırken satır yüksekliğini iki satır yazıya göre ayarlar (yazı boyutu Ayarlar'dan değişebilir).
    /// </summary>
    private void ModelKutusu_QueryPopUp(object? sender, CancelEventArgs e)
    {
        modelKutusu.Properties.DropDownItemHeight = modelKutusu.Font.Height * 2 + 12;
    }

    /// <summary>
    /// Model satırını çizer: solda ad ve altında açıklama, sağda tahmini maliyet.
    /// </summary>
    private void ModelKutusu_DrawItem(object? sender, ListBoxDrawItemEventArgs e)
    {
        if (e.Item is not ModelSatiri satir)
            return;
        e.Appearance.DrawBackground(e.Cache, e.Bounds);
        Rectangle alan = Rectangle.Inflate(e.Bounds, -8, -5);
        Rectangle ust = new Rectangle(alan.X, alan.Y, alan.Width, alan.Height / 2);
        Rectangle alt = new Rectangle(alan.X, ust.Bottom, alan.Width, alan.Height - ust.Height);
        using StringFormat sol = new StringFormat(StringFormatFlags.NoWrap)
        {
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
        };
        using StringFormat sag = new StringFormat(sol) { Alignment = StringAlignment.Far };
        using Font kalin = new Font(e.Appearance.Font, FontStyle.Bold);
        Color yazi = e.Appearance.GetForeColor();
        e.Cache.DrawString(satir.Ad, kalin, e.Cache.GetSolidBrush(yazi), ust, sol);
        Color vurgu = ColorTranslator.FromHtml(Vurgu.YaziTonu);
        e.Cache.DrawString(satir.Maliyet, kalin, e.Cache.GetSolidBrush(vurgu), ust, sag);
        Color soluk = Tema.IkincilYaziRengi;
        e.Cache.DrawString(
            satir.Aciklama,
            e.Appearance.Font,
            e.Cache.GetSolidBrush(soluk),
            alt,
            sol
        );
        e.Handled = true;
    }

    /// <summary>
    /// Hazır sağlayıcı seçilince adres ve model önerisiyle dolar; "Özel"de kutular boşalır.
    /// </summary>
    private void SaglayiciSecici_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (yukleniyor || saglayiciSecici.SelectedItem is not Secenek<string> secim)
            return;
        ApiSaglayici saglayici = YapayZekaAyari.SaglayiciBul(secim.Deger);
        adresKutusu.Text = saglayici.Adres;
        modelKutusu.Text = saglayici.Model;
        ModelleriListele();
        durumEtiketi.Text = "";
    }

    private void AnahtarSilDugmesi_Click(object? sender, EventArgs e)
    {
        if (
            XtraMessageBox.Show(
                this,
                "Kayıtlı API anahtarı bu bilgisayardan silinsin mi?",
                "Anahtarı sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) != DialogResult.Yes
        )
            return;
        try
        {
            AnahtarKasasi.Sil();
            durumEtiketi.Text = "Anahtar silindi.";
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            durumEtiketi.Text = "Anahtar dosyası silinemedi: " + hata.Message;
        }
        AnahtarDurumunuGoster();
        AlanlariAyarla();
    }

    /// <summary>
    /// Kutulardaki değerlerle kısa bir istem gönderir; sonucu durum satırına yazar.
    /// </summary>
    private async void DeneDugmesi_Click(object? sender, EventArgs e)
    {
        if (!ApiAlanlariGecerli())
            return;
        IMetinUretici uretici = MetinUreticiSecici.Olustur(FormdakiAyar(), Anahtar());
        DurumuAyarla(calisiyor: true);
        durumEtiketi.Text = $"{uretici.ModelAdi} deneniyor…";
        try
        {
            durumEtiketi.Text = await MetinUreticiSecici.DeneAsync(uretici, iptal.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (MetinUretilemediException hata)
        {
            durumEtiketi.Text = hata.Message;
        }
        DurumuAyarla(calisiyor: false);
    }

    private void KaydetDugmesi_Click(object? sender, EventArgs e)
    {
        if (!Yetki.ProgramIsleri)
        {
            durumEtiketi.Text = "Yapay zekâ ayarını yalnız Yönetici ve Antrenör değiştirebilir.";
            return;
        }
        if (!ApiAlanlariGecerli())
            return;
        try
        {
            FormdakiAyar().Kaydet();
            if (ApiSecili && anahtarKutusu.Text.Trim().Length > 0)
                AnahtarKasasi.Kaydet(anahtarKutusu.Text);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            durumEtiketi.Text = "Ayar kaydedilemedi: " + hata.Message;
            return;
        }
        DialogResult = DialogResult.OK;
    }

    /// <summary>
    /// Deneme sürerken düğmeleri kapatır, ilerleme çubuğunu gösterir.
    /// </summary>
    private void DurumuAyarla(bool calisiyor)
    {
        deneDugmesi.Enabled = !calisiyor;
        kaydetDugmesi.Enabled = !calisiyor;
        kaynakSecici.Enabled = !calisiyor;
        ilerleme.Visible = calisiyor;
        UseWaitCursor = calisiyor;
    }

    private void YapayZekaFormu_FormClosing(object? sender, FormClosingEventArgs e)
    {
        iptal.Cancel();
    }
}
