namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Ölçüm listesindeki bir kartın ve gelişim grafiğindeki bir noktanın bilgileri.
/// </summary>
/// <remarks>
/// Veritabanı varlığı değildir; HTML şablonundaki ${...} alanları metin özelliklerine, grafik
/// <see cref="Tarih"/>, <see cref="KiloKg"/> ve <see cref="YagOrani"/> özelliklerine bağlanır.
/// </remarks>
public class OlcumKarti
{
    public int Id { get; set; }

    public DateTime Tarih { get; set; }

    public double KiloKg { get; set; }

    /// <summary>
    /// Yağ oranı ölçülmediyse <see langword="null"/>; grafikte o nokta boş kalır.
    /// </summary>
    public double? YagOrani { get; set; }

    /// <summary>
    /// Tarih ve ölçen, örneğin "12.11.2026 · Deniz Acar ölçtü".
    /// </summary>
    public string TarihMetni { get; set; } = "";

    /// <summary>
    /// Kilo, BMI ve bir önceki ölçüme göre değişim, örneğin "78,4 kg · BMI 24,6 · −1,2 kg".
    /// </summary>
    public string AnaMetin { get; set; } = "";

    /// <summary>
    /// Ölçülen öbür değerler, örneğin "Yağ %22,1 · Kas 31,4 kg · Bel 84 · Kalça 98 cm".
    /// </summary>
    public string AyrintiMetni { get; set; } = "";

    /// <summary>
    /// Antrenörün notu; yoksa boş.
    /// </summary>
    public string Not { get; set; } = "";
}
