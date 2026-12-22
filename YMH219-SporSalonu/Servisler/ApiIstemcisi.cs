using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// OpenAI uyumlu bir bulut API'sine (/chat/completions) istem gönderir.
/// </summary>
/// <remarks>
/// OpenAI, Gemini'nin OpenAI uyumlu ucu ve aynı biçimi konuşan öbür sağlayıcılar bu tek sınıfla çalışır;
/// ayrı kütüphane gerekmez. Anahtar her istekte "Authorization: Bearer" başlığıyla gider, hiçbir yere
/// yazılmaz ve hata mesajlarına konmaz. JSON şeması response_format alanıyla istenir; sağlayıcı bunu
/// desteklemiyorsa istek bir kez şemasız yinelenir ve cevap düz metin olarak kalır.
/// </remarks>
public class ApiIstemcisi : IMetinUretici
{
    /// <summary>
    /// Bütün istekler tek HttpClient'ı paylaşır; süre sınırı istek başına konur.
    /// </summary>
    private static readonly HttpClient http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };

    private readonly string adres;
    private readonly string anahtar;
    private readonly TimeSpan zamanAsimi;

    /// <param name="adres">API'nin taban adresi, örneğin https://api.openai.com/v1 (sonuna /chat/completions eklenir).</param>
    /// <param name="model">Sağlayıcıdaki model adı.</param>
    /// <param name="anahtar">API anahtarı; boşsa istek gönderilmeden hata verilir.</param>
    /// <param name="zamanAsimi">Cevap için en çok beklenecek süre.</param>
    public ApiIstemcisi(string adres, string model, string anahtar, TimeSpan zamanAsimi)
    {
        this.adres = adres.Trim().TrimEnd('/');
        ModelAdi = model.Trim();
        this.anahtar = anahtar.Trim();
        this.zamanAsimi = zamanAsimi;
    }

    public string ModelAdi { get; }

    /// <summary>
    /// Bulut API'si: istem internete, başka bir şirketin sunucusuna gider.
    /// </summary>
    public bool Yerel => false;

    public async Task<string> UretAsync(string istem, object? jsonSemasi, CancellationToken iptal)
    {
        if (anahtar.Length == 0)
            throw new MetinUretilemediException(
                "API anahtarı girilmemiş. Ayarlar > Yapay zekâ bölümünden anahtarı girin."
            );
        if (!AdresUygunMu(adres, out string adresHatasi))
            throw new MetinUretilemediException(adresHatasi);

        using CancellationTokenSource sure = CancellationTokenSource.CreateLinkedTokenSource(iptal);
        sure.CancelAfter(zamanAsimi);
        try
        {
            object? sema = jsonSemasi;
            bool sicaklik = true;
            (HttpStatusCode durum, string metin) = await GonderAsync(
                istem,
                sema,
                sicaklik,
                sure.Token
            );
            while (durum == HttpStatusCode.BadRequest)
            {
                // Bazı düşünen modeller (OpenAI) temperature'ı kabul etmez: onsuz yinelenir.
                if (sicaklik && metin.Contains("temperature", StringComparison.OrdinalIgnoreCase))
                    sicaklik = false;
                // Şemayı tanımayan sağlayıcı: şemasız yinelenir, cevap düz metin kalır.
                else if (sema != null)
                    sema = null;
                else
                    break;
                (durum, metin) = await GonderAsync(istem, sema, sicaklik, sure.Token);
            }
            if (durum != HttpStatusCode.OK)
                throw new MetinUretilemediException(HataMesaji(durum, metin));

            using JsonDocument belge = JsonDocument.Parse(metin);
            return belge
                .RootElement.GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString()
                ?? "";
        }
        catch (OperationCanceledException) when (!iptal.IsCancellationRequested)
        {
            throw new MetinUretilemediException(
                $"API {zamanAsimi.TotalSeconds:0} saniye içinde cevap vermedi. İnternet bağlantınızı "
                    + "denetleyip yeniden deneyin."
            );
        }
        catch (HttpRequestException hata)
        {
            throw new MetinUretilemediException(
                $"API'ye bağlanılamadı ({adres}). İnternet bağlantısını ve adresi denetleyin; "
                    + "bağlantı yoksa Ayarlar'dan yerel Ollama'ya geçebilirsiniz.",
                hata
            );
        }
        catch (Exception hata)
            when (hata
                    is JsonException
                        or KeyNotFoundException
                        or IndexOutOfRangeException
                        or InvalidOperationException
            )
        {
            throw new MetinUretilemediException(
                "API'den beklenmeyen bir cevap geldi. Adresin OpenAI uyumlu bir /chat/completions "
                    + "ucu olduğundan emin olun.",
                hata
            );
        }
    }

    /// <summary>
    /// Adres https olmalı; şifresiz http yalnız aynı bilgisayardaki sunucu (localhost) için kabul edilir,
    /// çünkü anahtar istekle birlikte gider.
    /// </summary>
    public static bool AdresUygunMu(string adres, out string hata)
    {
        hata = "";
        if (
            !Uri.TryCreate(adres.Trim(), UriKind.Absolute, out Uri? uri)
            || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
        )
        {
            hata = "API adresi geçerli bir internet adresi değil (https://… biçiminde olmalı).";
            return false;
        }
        if (uri.Scheme == Uri.UriSchemeHttp && !uri.IsLoopback)
        {
            hata =
                "API adresi https ile başlamalı. Şifresiz http yalnız bu bilgisayardaki sunucu "
                + "(localhost) için kullanılabilir; anahtar şifresiz gitmesin.";
            return false;
        }
        return true;
    }

    /// <summary>
    /// İsteği gönderir, durum kodunu ve gövdeyi döndürür.
    /// </summary>
    private async Task<(HttpStatusCode, string)> GonderAsync(
        string istem,
        object? jsonSemasi,
        bool sicaklik,
        CancellationToken iptal
    )
    {
        Dictionary<string, object> govde = new Dictionary<string, object>
        {
            ["model"] = ModelAdi,
            ["messages"] = new[] { new { role = "user", content = istem } },
        };
        if (sicaklik)
            govde["temperature"] = 0.4;
        if (jsonSemasi != null)
            govde["response_format"] = new
            {
                type = "json_schema",
                json_schema = new { name = "antrenman_programi", schema = jsonSemasi },
            };

        using HttpRequestMessage istek = new HttpRequestMessage(
            HttpMethod.Post,
            adres + "/chat/completions"
        )
        {
            // Gövde uzunluğu belli gönderilir (Content-Length); parça parça gönderimi okuyamayan sunucular var.
            Content = new StringContent(
                JsonSerializer.Serialize(govde),
                Encoding.UTF8,
                "application/json"
            ),
        };
        istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", anahtar);
        using HttpResponseMessage cevap = await http.SendAsync(istek, iptal);
        return (cevap.StatusCode, await cevap.Content.ReadAsStringAsync(iptal));
    }

    /// <summary>
    /// Sağlayıcının hata cevabını Türkçe cümleye çevirir. Anahtar mesaja hiçbir zaman konmaz.
    /// </summary>
    private string HataMesaji(HttpStatusCode durum, string govde)
    {
        string ayrinti = "";
        try
        {
            using JsonDocument belge = JsonDocument.Parse(govde);
            JsonElement kok =
                belge.RootElement.ValueKind == JsonValueKind.Array
                    ? belge.RootElement[0]
                    : belge.RootElement;
            if (
                kok.TryGetProperty("error", out JsonElement hata)
                && hata.ValueKind == JsonValueKind.Object
                && hata.TryGetProperty("message", out JsonElement mesaj)
            )
                ayrinti = mesaj.GetString() ?? "";
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException) { }
        // Bazı sağlayıcılar yanlış anahtarı hata metninde yineler; metin kısaltılır ve anahtar silinir.
        if (anahtar.Length > 0)
            ayrinti = ayrinti.Replace(anahtar, "***");
        if (ayrinti.Length > 200)
            ayrinti = ayrinti[..200] + "…";

        return (int)durum switch
        {
            401 or 403 =>
                "API anahtarı geçersiz ya da bu modele izni yok. Ayarlar > Yapay zekâ bölümünde "
                    + "anahtarı denetleyin.",
            404 =>
                $"{ModelAdi} modeli bu sağlayıcıda bulunamadı. Ayarlar'da model adını denetleyin.",
            429 =>
                "API kotası doldu ya da çok sık istek gönderildi. Biraz bekleyip yeniden deneyin "
                    + "ya da Ayarlar'dan yerel Ollama'ya geçin.",
            >= 500 =>
                $"API sağlayıcısında geçici bir sorun var ({(int)durum}). Biraz sonra yeniden deneyin.",
            _ => $"API isteği reddetti ({(int)durum})"
                + (ayrinti.Length > 0 ? $": {ayrinti}" : "."),
        };
    }
}
