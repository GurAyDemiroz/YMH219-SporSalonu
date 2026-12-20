using System.Text.Json;

namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// Kullanıcının görünüş tercihleri: vurgu rengi ve açık/koyu tema. Uygulama kapanıp açılınca korunur.
/// </summary>
/// <remarks>
/// Windows kullanıcısının yerel uygulama verisi klasöründe (%LOCALAPPDATA%\SporSalonu\tercihler.json)
/// saklanır: program klasörüne yazma izni olmayabilir, tercih de bilgisayarı kullanan kişiye aittir.
/// Dosya yoksa ya da bozuksa varsayılanlar (neon yeşil, açık tema) kullanılır.
/// </remarks>
public class Tercihler
{
    /// <summary>
    /// Vurgu renginin kodu, örneğin "yesil".
    /// </summary>
    public string Renk { get; set; } = Vurgu.VarsayilanKod;

    /// <summary>
    /// Koyu tema seçili mi.
    /// </summary>
    public bool Koyu { get; set; }

    private static readonly string dosyaYolu = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SporSalonu",
        "tercihler.json"
    );

    /// <summary>
    /// Kayıtlı tercihleri okur; okunamazsa varsayılanları döndürür.
    /// </summary>
    public static Tercihler Oku()
    {
        try
        {
            if (File.Exists(dosyaYolu))
                return JsonSerializer.Deserialize<Tercihler>(File.ReadAllText(dosyaYolu))
                    ?? new Tercihler();
        }
        catch (Exception ex)
            when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            // Bozuk ya da okunamayan dosya uygulamayı durdurmaz; varsayılanla açılır.
        }
        return new Tercihler();
    }

    /// <summary>
    /// Şu anki vurgu rengini ve temayı dosyaya yazar.
    /// </summary>
    public static void Kaydet()
    {
        Tercihler tercihler = new Tercihler { Renk = Vurgu.Secili.Kod, Koyu = Tema.Koyu };
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dosyaYolu)!);
            File.WriteAllText(dosyaYolu, JsonSerializer.Serialize(tercihler));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Yazılamazsa seçim bu oturumda geçerli kalır, yalnız bir sonraki açılışa taşınmaz.
        }
    }
}
