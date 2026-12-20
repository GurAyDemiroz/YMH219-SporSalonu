using Microsoft.Extensions.Configuration;

namespace YMH219_SporSalonu;

/// <summary>
/// appsettings.json dosyasındaki ayarları okur.
/// </summary>
/// <remarks>
/// Dosya yoksa appsettings.ornek.json dosyasındaki varsayılan değerler kullanılır.
/// </remarks>
public static class Ayarlar
{
    private static readonly IConfigurationRoot ayarlar = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.ornek.json", optional: true)
        .AddJsonFile("appsettings.json", optional: true)
        .Build();

    /// <summary>
    /// SQLite veritabanı dosyasının tam yolu. Göreli yol, uygulamanın klasörüne göre çözülür.
    /// </summary>
    public static string VeritabaniYolu
    {
        get
        {
            string yol = ayarlar["VeritabaniYolu"] ?? "sporsalonu.db";
            if (!Path.IsPathRooted(yol))
                yol = Path.Combine(AppContext.BaseDirectory, yol);
            return yol;
        }
    }

    /// <summary>
    /// Veritabanı boşken örnek verinin oluşturulup oluşturulmayacağı. Ayar yoksa <see langword="true"/>.
    /// </summary>
    public static bool OrnekVeriOlustur =>
        !bool.TryParse(ayarlar["OrnekVeriOlustur"], out bool deger) || deger;

    /// <summary>
    /// Makbuzun başlığında yazan salon adı. Ayar yoksa "Spor Salonu".
    /// </summary>
    public static string SalonAdi => ayarlar["SalonAdi"] ?? "Spor Salonu";

    public static string OllamaAdresi => ayarlar["OllamaAdresi"] ?? "http://localhost:11434";
    public static string OllamaModeli => ayarlar["OllamaModeli"] ?? "gemma4:e4b";
}
