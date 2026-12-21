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
        modelKutusu.Text = ayar.ApiModeli;
        yukleniyor = false;
        AnahtarDurumunuGoster();
        AlanlariAyarla();
    }

    private bool ApiSecili => kaynakSecici.SelectedIndex == 1;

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
                modelKutusu,
                anahtarKutusu,
                anahtarSilDugmesi,
            }
        )
            denetim.Enabled = ApiSecili;
        anahtarSilDugmesi.Enabled = ApiSecili && AnahtarKasasi.VarMi;

        bilgiEtiketi.Text = ApiSecili
            ? "İstem internetteki sağlayıcıya gider. Üyenin adı, telefonu ve sağlık notu gönderilmez; "
                + "yaşı, cinsiyeti, hedefi ve son ölçümü gider. Anahtar bu Windows kullanıcısına şifreli "
                + "saklanır, ücret ve kota sağlayıcıyla sizin aranızdadır."
            : $"Program bu bilgisayardaki Ollama ({Ayarlar.OllamaModeli}) ile hazırlanır; internet gerekmez, "
                + "bilgi bilgisayardan çıkmaz. Ekran kartı yoksa bir program birkaç dakika sürebilir.";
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
        return new YapayZekaAyari
        {
            Kaynak = ApiSecili ? MetinKaynagi.Api : MetinKaynagi.Ollama,
            Saglayici = (saglayiciSecici.SelectedItem as Secenek<string>)?.Deger ?? "ozel",
            ApiAdresi = adresKutusu.Text.Trim(),
            ApiModeli = modelKutusu.Text.Trim(),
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
        durumEtiketi.Text = "";
        AlanlariAyarla();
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
