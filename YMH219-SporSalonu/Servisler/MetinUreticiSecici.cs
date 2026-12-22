namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Kullanıcının seçtiği kaynağa göre doğru <see cref="IMetinUretici"/>'yi kurar.
/// </summary>
/// <remarks>
/// Kaynak seçimi yalnız burada yapılır; program servisi ve formlar hangi sınıfın geldiğini bilmez.
/// Seçilen kaynak çalışmazsa öbürüne sessizce geçilmez: hata kullanıcıya gösterilir, değiştirmek ona kalır.
/// </remarks>
public static class MetinUreticiSecici
{
    /// <summary>
    /// API cevabı için en çok beklenecek süre. Bulut modelleri birkaç saniyede cevap verir; ama "Özel" adres
    /// ekran kartı olmayan bir sunucudaki yerel model de olabilir (VM'deki Ollama /v1 ucunda 120 sn yetmedi).
    /// </summary>
    public static readonly TimeSpan ApiZamanAsimi = TimeSpan.FromSeconds(300);

    /// <summary>
    /// Kayıtlı ayara göre üreticiyi kurar.
    /// </summary>
    public static IMetinUretici Olustur()
    {
        return Olustur(YapayZekaAyari.Oku(), AnahtarKasasi.Oku());
    }

    /// <summary>
    /// Verilen ayar ve anahtarla üreticiyi kurar ("Bağlantıyı dene" kaydetmeden önce bunu kullanır).
    /// </summary>
    public static IMetinUretici Olustur(YapayZekaAyari ayar, string anahtar)
    {
        if (ayar.Kaynak == MetinKaynagi.Api)
            return new ApiIstemcisi(ayar.ApiAdresi, ayar.ApiModeli, anahtar, ApiZamanAsimi);
        return new OllamaIstemcisi(
            Ayarlar.OllamaAdresi,
            ayar.GecerliOllamaModeli(),
            Ayarlar.OllamaZamanAsimi
        );
    }

    /// <summary>
    /// Kaynağın ekranda görünen kısa tanımı, örneğin "Ollama (bu bilgisayar) · gemma4:e4b-it-qat".
    /// </summary>
    public static string Tanim(YapayZekaAyari ayar)
    {
        if (ayar.Kaynak == MetinKaynagi.Api)
            return $"API (internet) · {YapayZekaAyari.SaglayiciBul(ayar.Saglayici).Ad} · {ayar.ApiModeli}";
        return $"Ollama (bu bilgisayar) · {ayar.GecerliOllamaModeli()}";
    }

    /// <summary>
    /// Kısa bir istemle seçili kaynağın cevap verip vermediğini dener.
    /// </summary>
    /// <returns>Kullanıcıya gösterilecek başarı cümlesi.</returns>
    /// <exception cref="MetinUretilemediException">Bağlantı kurulamadıysa; mesajı Türkçe.</exception>
    public static async Task<string> DeneAsync(IMetinUretici uretici, CancellationToken iptal)
    {
        string cevap = await uretici.UretAsync(
            "Yalnız \"tamam\" yaz, başka bir şey yazma.",
            null,
            iptal
        );
        string kisa = cevap.Trim();
        if (kisa.Length > 40)
            kisa = kisa[..40] + "…";
        return $"Bağlantı çalışıyor: {uretici.ModelAdi} cevap verdi (\"{kisa}\").";
    }
}
