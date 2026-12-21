using System.Reflection;
using DevExpress.Utils.Html;

namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// Ekranların HTML ve CSS şablonlarını uygulamanın içine gömülü dosyalardan okur.
/// </summary>
/// <remarks>
/// Şablonlar Arayuz/Sablonlar klasöründedir; her ekranın bir .html ve bir .css dosyası vardır.
/// Ortak.css bütün ekranlarda geçerli olan renk ve yazı biçimlerini tutar, her ekranın stiline eklenir.
/// CSS'teki vurgu yer tutucuları <see cref="Vurgu"/> ile seçili renge çevrilir. Yüklenen şablonlar
/// hatırlanır; renk ya da tema değişince <see cref="StilleriYenile"/> hepsinin stilini yeniden kurar.
/// </remarks>
public static class Sablon
{
    private static readonly Assembly derleme = typeof(Sablon).Assembly;

    private static readonly Dictionary<HtmlTemplate, string> yuklenenler =
        new Dictionary<HtmlTemplate, string>();

    /// <summary>
    /// Gömülü bir şablon dosyasının metnini döndürür.
    /// </summary>
    /// <param name="dosyaAdi">Uzantısıyla birlikte dosya adı, örneğin AnaMenu.html.</param>
    /// <returns>Dosyanın içeriği.</returns>
    public static string Oku(string dosyaAdi)
    {
        using Stream? akis = derleme.GetManifestResourceStream("Sablonlar." + dosyaAdi);
        if (akis == null)
            throw new FileNotFoundException("Şablon bulunamadı: " + dosyaAdi);
        using StreamReader okuyucu = new StreamReader(akis);
        return okuyucu.ReadToEnd();
    }

    /// <summary>
    /// Bir ekranın HTML ve CSS dosyalarını verilen şablona yükler.
    /// </summary>
    /// <param name="sablon">HtmlContentControl ya da ItemsView'in HtmlTemplate özelliği.</param>
    /// <param name="ad">Uzantısız şablon adı, örneğin AnaMenu.</param>
    public static void Yukle(HtmlTemplate sablon, string ad)
    {
        sablon.Template = Oku(ad + ".html");
        StilYukle(sablon, ad);
    }

    /// <summary>
    /// Yalnız stili yükler: Ortak.css ve ekranın kendi CSS'i, vurgu rengi yerine konmuş ve px değerleri
    /// seçili yazı boyutuyla büyütülmüş olarak (sol menüde yalnız yazılar büyür, boşluklar daralır).
    /// </summary>
    /// <param name="sablon">Stili kurulacak şablon.</param>
    /// <param name="ad">Uzantısız şablon adı.</param>
    public static void StilYukle(HtmlTemplate sablon, string ad)
    {
        yuklenenler[sablon] = ad;
        string css = Vurgu.CssUygula(Oku("Ortak.css") + Environment.NewLine + Oku(ad + ".css"));
        sablon.Styles =
            ad == "AnaMenu"
                ? YaziBoyutu.MenuCssOlcekle(css, YaziBoyutu.Oran)
                : YaziBoyutu.CssOlcekle(css, YaziBoyutu.Oran);
    }

    /// <summary>
    /// Stiller yenilendikten sonra tetiklenir. Stil değişince motor öğelere koddan verilen sınıfları
    /// sıfırlar (örneğin menüdeki seçili satır); bunu kullanan ekran işaretini yeniden koyar.
    /// </summary>
    public static event Action? StillerYenilendi;

    /// <summary>
    /// Daha önce yüklenen bütün şablonların stilini seçili vurgu rengi, tema ve yazı boyutuyla yeniden kurar.
    /// </summary>
    public static void StilleriYenile()
    {
        foreach (KeyValuePair<HtmlTemplate, string> kayit in yuklenenler.ToList())
            StilYukle(kayit.Key, kayit.Value);
        StillerYenilendi?.Invoke();
    }
}
