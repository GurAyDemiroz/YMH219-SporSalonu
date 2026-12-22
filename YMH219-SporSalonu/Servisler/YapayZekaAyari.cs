using System.Text.Json;
using System.Text.Json.Serialization;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Antrenman programını hangi modelin yazacağı.
/// </summary>
public enum MetinKaynagi
{
    /// <summary>Bu bilgisayardaki Ollama (varsayılan, internet gerekmez).</summary>
    Ollama,

    /// <summary>İnternetteki OpenAI uyumlu bir API (anahtar gerekir).</summary>
    Api,
}

/// <summary>
/// Hazır API sağlayıcısı: seçilince adres ve model kutuları bununla dolar.
/// </summary>
/// <param name="Kod">Ayar dosyasında saklanan kısa ad.</param>
/// <param name="Ad">Ekranda görünen ad.</param>
/// <param name="Adres">OpenAI uyumlu taban adres; "Özel"de boş.</param>
/// <param name="Model">Önerilen model; kullanıcı değiştirebilir.</param>
/// <param name="Modeller">Model kutusunda listelenen modeller; "Özel"de boş.</param>
public record ApiSaglayici(
    string Kod,
    string Ad,
    string Adres,
    string Model,
    params ModelSecenegi[] Modeller
);

/// <summary>
/// Kullanıcının yapay zekâ seçimi: kaynak, sağlayıcı, adres ve model. Anahtar burada DEĞİL,
/// <see cref="AnahtarKasasi"/>'nda şifreli durur.
/// </summary>
/// <remarks>
/// %LOCALAPPDATA%\SporSalonu\yapay-zeka.json dosyasında saklanır. Görünüş tercihlerinden
/// (tercihler.json) ayrı dosyadır: biri kaydedilirken öbürü silinmesin.
/// </remarks>
public class YapayZekaAyari
{
    /// <summary>
    /// Model adlarının ve fiyatların sağlayıcı sayfalarından alındığı gün.
    /// </summary>
    private static readonly DateTime fiyatTarihi = new DateTime(2026, 12, 22);

    /// <summary>
    /// Hazır sağlayıcılar. Adresler, model adları ve fiyatlar sağlayıcıların belgelerinden alındı
    /// (ai.google.dev/gemini-api/docs/pricing, developers.openai.com/api/docs/pricing); model adı zamanla
    /// değişirse kullanıcı ayarlardan yenisini yazar.
    /// </summary>
    /// <remarks>
    /// Çıkış tokenı düşünme ve cevabın toplamıdır. Gemini modelleri 23.12.2026'da 3 günlük gerçek bir programla
    /// ölçüldü (1.137, 2.311 ve 2.835); OpenAI modelleri denenmedi, onlarda 3.000 tahmindir.
    /// </remarks>
    public static readonly IReadOnlyList<ApiSaglayici> Saglayicilar = new List<ApiSaglayici>
    {
        new ApiSaglayici(
            "gemini",
            "Google Gemini",
            "https://generativelanguage.googleapis.com/v1beta/openai",
            "gemini-3.8-flash",
            new ModelSecenegi(
                "gemini-3.5-flash-lite",
                "En ucuz ve hızlı, Türkçesi zayıf",
                true,
                1100,
                new ModelFiyati(fiyatTarihi, 0.30, 2.50)
            ),
            new ModelSecenegi(
                "gemini-3.8-flash",
                "Dengeli, önerilen",
                true,
                2400,
                new ModelFiyati(fiyatTarihi, 0.75, 3.75),
                new ModelFiyati(new DateTime(2027, 1, 1), 1.50, 7.50)
            ),
            new ModelSecenegi(
                "gemini-helium",
                "En ayrıntılı düşünen, yavaş",
                true,
                2900,
                new ModelFiyati(fiyatTarihi, 1.50, 7.50)
            )
        ),
        new ApiSaglayici(
            "openai",
            "OpenAI",
            "https://api.openai.com/v1",
            "gpt-6-luna",
            new ModelSecenegi(
                "gpt-6-luna",
                "En ucuz, önerilen",
                false,
                3000,
                new ModelFiyati(fiyatTarihi, 0.10, 0.50)
            ),
            new ModelSecenegi(
                "gpt-6.1-terra",
                "Dengeli, hızlı",
                false,
                3000,
                new ModelFiyati(fiyatTarihi, 1.00, 5.00)
            ),
            new ModelSecenegi(
                "gpt-6.2-sol",
                "En güçlü, daha pahalı",
                false,
                3000,
                new ModelFiyati(fiyatTarihi, 2.00, 10.00)
            )
        ),
        new ApiSaglayici("ozel", "Özel (OpenAI uyumlu)", "", ""),
    };

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MetinKaynagi Kaynak { get; set; } = MetinKaynagi.Ollama;

    /// <summary>
    /// Seçili hazır sağlayıcının kodu (gemini, openai, ozel).
    /// </summary>
    public string Saglayici { get; set; } = "gemini";

    public string ApiAdresi { get; set; } = Saglayicilar[0].Adres;

    public string ApiModeli { get; set; } = Saglayicilar[0].Model;

    /// <summary>
    /// Listeden seçilen Ollama modeli; boşsa appsettings.json'daki <see cref="Ayarlar.OllamaModeli"/>.
    /// </summary>
    public string OllamaModeli { get; set; } = "";

    /// <summary>
    /// Ollama seçiliyken kullanılacak model.
    /// </summary>
    public string GecerliOllamaModeli()
    {
        return string.IsNullOrWhiteSpace(OllamaModeli) ? Ayarlar.OllamaModeli : OllamaModeli;
    }

    /// <summary>
    /// Koddan sağlayıcıyı bulur; bilinmiyorsa "Özel".
    /// </summary>
    public static ApiSaglayici SaglayiciBul(string? kod)
    {
        return Saglayicilar.FirstOrDefault(s => s.Kod == kod) ?? Saglayicilar[^1];
    }

    /// <summary>
    /// Sağlayıcının listesinde bu adda bir model varsa onu verir; elle yazılmış başka bir adda null.
    /// </summary>
    public static ModelSecenegi? ModelBul(string? saglayiciKodu, string model)
    {
        return SaglayiciBul(saglayiciKodu)
            .Modeller.FirstOrDefault(m =>
                m.Ad.Equals(model.Trim(), StringComparison.OrdinalIgnoreCase)
            );
    }

    private static readonly string dosyaYolu = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SporSalonu",
        "yapay-zeka.json"
    );

    /// <summary>
    /// Kayıtlı seçimi okur; dosya yoksa ya da bozuksa varsayılan (Ollama).
    /// </summary>
    public static YapayZekaAyari Oku()
    {
        try
        {
            if (File.Exists(dosyaYolu))
                return JsonSerializer.Deserialize<YapayZekaAyari>(File.ReadAllText(dosyaYolu))
                    ?? new YapayZekaAyari();
        }
        catch (Exception ex)
            when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            // Bozuk dosya uygulamayı durdurmaz; varsayılan kaynakla (Ollama) açılır.
        }
        return new YapayZekaAyari();
    }

    /// <summary>
    /// Seçimi dosyaya yazar.
    /// </summary>
    /// <exception cref="IOException">Dosya yazılamadıysa.</exception>
    public void Kaydet()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(dosyaYolu)!);
        File.WriteAllText(
            dosyaYolu,
            JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true })
        );
    }
}
