using System.Text.Json;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Modelin JSON cevabını program satırlarına ve antrenör notuna ayırır.
/// </summary>
/// <remarks>
/// Beklenen biçim <see cref="Sema"/>'dadır; Ollama'ya bu şema verildiği için cevap çoğunlukla ona uyar.
/// Uymazsa (bozuk JSON, eksik alan) satır üretilmez ve program düz metin olarak saklanır; hata atılmaz.
/// </remarks>
public static class ProgramAyristirici
{
    /// <summary>
    /// Ollama'nın "format" alanına verilen JSON şeması: günler → egzersizler, sonda kısa bir not.
    /// </summary>
    public static readonly object Sema = new
    {
        type = "object",
        properties = new
        {
            gunler = new
            {
                type = "array",
                minItems = 1,
                items = new
                {
                    type = "object",
                    properties = new
                    {
                        gun = new { type = "integer" },
                        odak = new { type = "string" },
                        egzersizler = new
                        {
                            type = "array",
                            minItems = 3,
                            items = new
                            {
                                type = "object",
                                properties = new
                                {
                                    ad = new { type = "string" },
                                    set = new { type = "integer" },
                                    tekrar = new { type = "string" },
                                    agirlikKg = new { type = new[] { "number", "null" } },
                                    dinlenmeSn = new { type = "integer" },
                                },
                                required = new[]
                                {
                                    "ad",
                                    "set",
                                    "tekrar",
                                    "agirlikKg",
                                    "dinlenmeSn",
                                },
                            },
                        },
                    },
                    required = new[] { "gun", "odak", "egzersizler" },
                },
            },
            not = new { type = "string" },
        },
        required = new[] { "gunler", "not" },
    };

    /// <summary>
    /// Cevaptan program satırlarını çıkarır.
    /// </summary>
    /// <returns>Gün ve sıraya göre satırlar; cevap şemaya uymuyorsa boş liste.</returns>
    public static List<ProgramSatiri> Satirlar(string cevap)
    {
        List<ProgramSatiri> satirlar = new List<ProgramSatiri>();
        try
        {
            using JsonDocument belge = JsonDocument.Parse(cevap);
            int gunSirasi = 0;
            foreach (JsonElement gun in belge.RootElement.GetProperty("gunler").EnumerateArray())
            {
                gunSirasi++;
                int sira = 0;
                foreach (JsonElement e in gun.GetProperty("egzersizler").EnumerateArray())
                {
                    string ad = (e.GetProperty("ad").GetString() ?? "").Trim();
                    if (ad == "")
                        continue;
                    JsonElement agirlik = e.GetProperty("agirlikKg");
                    satirlar.Add(
                        new ProgramSatiri
                        {
                            Gun = gunSirasi,
                            Sira = ++sira,
                            Egzersiz = Kisalt(ad, 120),
                            Set = Math.Clamp(e.GetProperty("set").GetInt32(), 1, 20),
                            Tekrar = Kisalt(e.GetProperty("tekrar").ToString(), 40),
                            AgirlikKg =
                                agirlik.ValueKind == JsonValueKind.Number && agirlik.GetDouble() > 0
                                    ? Math.Round(agirlik.GetDouble(), 1)
                                    : null,
                            DinlenmeSn = Math.Clamp(e.GetProperty("dinlenmeSn").GetInt32(), 0, 600),
                        }
                    );
                }
            }
        }
        catch (Exception hata)
            when (hata
                    is JsonException
                        or KeyNotFoundException
                        or InvalidOperationException
                        or FormatException
            )
        {
            return new List<ProgramSatiri>();
        }
        return satirlar;
    }

    /// <summary>
    /// Cevaptaki "not" alanını ve her günün odak başlığını okunur bir metne çevirir.
    /// </summary>
    /// <returns>Cevap şemaya uymuyorsa cevabın kendisi (düz metin program).</returns>
    public static string Aciklama(string cevap)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(cevap);
            List<string> parcalar = new List<string>();
            int gunSirasi = 0;
            foreach (JsonElement gun in belge.RootElement.GetProperty("gunler").EnumerateArray())
            {
                gunSirasi++;
                if (
                    gun.TryGetProperty("odak", out JsonElement odak) && odak.GetString() is string o
                )
                    parcalar.Add($"{gunSirasi}. gün: {o}");
            }
            if (belge.RootElement.TryGetProperty("not", out JsonElement not))
                parcalar.Add(not.GetString() ?? "");
            return string.Join(Environment.NewLine, parcalar.Where(p => p != ""));
        }
        catch (Exception hata)
            when (hata is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return cevap;
        }
    }

    private static string Kisalt(string metin, int uzunluk)
    {
        metin = metin.Trim();
        return metin.Length <= uzunluk ? metin : metin[..uzunluk];
    }
}
