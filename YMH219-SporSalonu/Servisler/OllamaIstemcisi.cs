using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Yerel Ollama sunucusuna (varsayılan http://localhost:11434) istem gönderir.
/// </summary>
/// <remarks>
/// Adres, model ve zaman aşımı appsettings.json'dan okunur. İstek /api/generate uç noktasına
/// stream kapalı gönderilir; cevap tek parça gelir. Sunucu kapalıysa, model yüklü değilse ya da
/// süre dolarsa <see cref="MetinUretilemediException"/> atılır, uygulama çökmez.
/// </remarks>
public class OllamaIstemcisi : IMetinUretici
{
    /// <summary>
    /// Bütün istekler tek HttpClient'ı paylaşır (her istekte yenisini açmak soket tüketir).
    /// Süre sınırı istek başına <see cref="CancellationTokenSource.CancelAfter(TimeSpan)"/> ile konur.
    /// </summary>
    private static readonly HttpClient http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };

    private readonly string adres;
    private readonly TimeSpan zamanAsimi;

    public OllamaIstemcisi()
        : this(Ayarlar.OllamaAdresi, Ayarlar.OllamaModeli, Ayarlar.OllamaZamanAsimi) { }

    /// <param name="adres">Ollama sunucusunun adresi, örneğin http://localhost:11434.</param>
    /// <param name="model">Kullanılacak model, örneğin gemma4:e4b-it-qat.</param>
    /// <param name="zamanAsimi">Cevap için en çok beklenecek süre.</param>
    public OllamaIstemcisi(string adres, string model, TimeSpan zamanAsimi)
    {
        this.adres = adres.TrimEnd('/');
        ModelAdi = model;
        this.zamanAsimi = zamanAsimi;
    }

    public string ModelAdi { get; }

    /// <summary>
    /// Ollama aynı bilgisayarda çalışır (adres başka bir makineyi gösterse de salonun kendi ağıdır).
    /// </summary>
    public bool Yerel => true;

    public async Task<string> UretAsync(string istem, object? jsonSemasi, CancellationToken iptal)
    {
        Dictionary<string, object> govde = new Dictionary<string, object>
        {
            ["model"] = ModelAdi,
            ["prompt"] = istem,
            ["stream"] = false,
            // gemma4 gibi düşünen modeller kapatılmazsa cevaptan önce uzun bir düşünce metni üretir.
            ["think"] = false,
            ["options"] = new Dictionary<string, object> { ["temperature"] = 0.4 },
        };
        if (jsonSemasi != null)
            govde["format"] = jsonSemasi;

        using CancellationTokenSource sure = CancellationTokenSource.CreateLinkedTokenSource(iptal);
        sure.CancelAfter(zamanAsimi);
        try
        {
            using HttpResponseMessage cevap = await http.PostAsJsonAsync(
                adres + "/api/generate",
                govde,
                sure.Token
            );
            string metin = await cevap.Content.ReadAsStringAsync(sure.Token);
            if (!cevap.IsSuccessStatusCode)
                throw new MetinUretilemediException(HataMesaji(cevap.StatusCode, metin));

            using JsonDocument belge = JsonDocument.Parse(metin);
            return belge.RootElement.GetProperty("response").GetString() ?? "";
        }
        catch (OperationCanceledException) when (!iptal.IsCancellationRequested)
        {
            throw new MetinUretilemediException(
                $"Ollama {zamanAsimi.TotalSeconds:0} saniye içinde cevap vermedi. "
                    + "Model ilk kez yükleniyorsa bir kez daha deneyin; bilgisayar yavaşsa "
                    + "appsettings.json'daki OllamaZamanAsimiSn değerini büyütün."
            );
        }
        catch (HttpRequestException hata)
        {
            throw new MetinUretilemediException(
                $"Ollama'ya bağlanılamadı ({adres}). Ollama açık mı? "
                    + "Başlat menüsünden Ollama'yı açıp yeniden deneyin.",
                hata
            );
        }
        catch (Exception hata) when (hata is JsonException or KeyNotFoundException)
        {
            throw new MetinUretilemediException(
                "Ollama'dan beklenmeyen bir cevap geldi. Adresin bir Ollama sunucusu olduğundan emin olun.",
                hata
            );
        }
    }

    /// <summary>
    /// Ollama'nın hata cevabını kullanıcının anlayacağı Türkçe cümleye çevirir.
    /// </summary>
    private string HataMesaji(HttpStatusCode durum, string govde)
    {
        string ayrinti = govde;
        try
        {
            using JsonDocument belge = JsonDocument.Parse(govde);
            if (belge.RootElement.TryGetProperty("error", out JsonElement hata))
                ayrinti = hata.GetString() ?? govde;
        }
        catch (JsonException) { }

        if (durum == HttpStatusCode.NotFound)
            return $"{ModelAdi} modeli Ollama'da yüklü değil. Komut isteminde "
                + $"\"ollama pull {ModelAdi}\" yazıp indirin ya da appsettings.json'da OllamaModeli'ni değiştirin.";
        return $"Ollama hata verdi ({(int)durum}): {ayrinti}";
    }
}
