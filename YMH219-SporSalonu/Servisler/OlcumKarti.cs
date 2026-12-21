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
    /// Yağ oranı, örneğin "%22,1"; ölçülmediyse "—". Kartın sağındaki değer ızgarasında gösterilir.
    /// </summary>
    public string YagMetni { get; set; } = OlcumYok;

    /// <summary>
    /// Kas kütlesi, örneğin "31,4 kg"; ölçülmediyse "—".
    /// </summary>
    public string KasMetni { get; set; } = OlcumYok;

    /// <summary>
    /// Bel çevresi, örneğin "84 cm"; ölçülmediyse "—".
    /// </summary>
    public string BelMetni { get; set; } = OlcumYok;

    /// <summary>
    /// Kalça çevresi; ölçülmediyse "—".
    /// </summary>
    public string KalcaMetni { get; set; } = OlcumYok;

    /// <summary>
    /// Göğüs çevresi; ölçülmediyse "—".
    /// </summary>
    public string GogusMetni { get; set; } = OlcumYok;

    /// <summary>
    /// Kol çevresi; ölçülmediyse "—".
    /// </summary>
    public string KolMetni { get; set; } = OlcumYok;

    /// <summary>
    /// Ölçülmemiş değerin yerine yazılan işaret.
    /// </summary>
    public const string OlcumYok = "—";

    /// <summary>
    /// Antrenörün notu; yoksa boş.
    /// </summary>
    public string Not { get; set; } = "";
}
