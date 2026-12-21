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
public record ApiSaglayici(string Kod, string Ad, string Adres, string Model);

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
    /// Hazır sağlayıcılar. Adres ve model adları 20.12.2026'da sağlayıcıların belgelerinden alındı;
    /// model adı zamanla değişirse kullanıcı ayarlardan yenisini yazar.
    /// </summary>
    public static readonly IReadOnlyList<ApiSaglayici> Saglayicilar = new List<ApiSaglayici>
    {
        new ApiSaglayici(
            "gemini",
            "Google Gemini",
            "https://generativelanguage.googleapis.com/v1beta/openai",
            "gemini-3.8-flash"
        ),
        new ApiSaglayici("openai", "OpenAI", "https://api.openai.com/v1", "gpt-5.4-mini"),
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
    /// Koddan sağlayıcıyı bulur; bilinmiyorsa "Özel".
    /// </summary>
    public static ApiSaglayici SaglayiciBul(string? kod)
    {
        return Saglayicilar.FirstOrDefault(s => s.Kod == kod) ?? Saglayicilar[^1];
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
