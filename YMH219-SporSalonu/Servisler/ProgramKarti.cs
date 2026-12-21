namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Program listesindeki bir kartın gösterdiği bilgiler.
/// </summary>
/// <remarks>
/// Veritabanı varlığı değildir; program ve üyeden ekrana hazır metinler üretilir.
/// HTML şablonundaki ${...} alanları bu sınıfın özelliklerine bağlanır.
/// </remarks>
public class ProgramKarti
{
    public int Id { get; set; }

    /// <summary>
    /// Üyenin baş harfleri, örneğin "AY".
    /// </summary>
    public string BasHarfler { get; set; } = "";

    /// <summary>
    /// Üyenin adı ve numarası, örneğin "Ayşe Yılmaz · SS-0042".
    /// </summary>
    public string UyeMetni { get; set; } = "";

    /// <summary>
    /// Hedef, seviye, gün ve egzersiz sayısı, örneğin "Kilo verme · Orta · haftada 3 gün · 15 egzersiz".
    /// </summary>
    public string AyrintiMetni { get; set; } = "";

    /// <summary>
    /// Üretildiği an ve model, örneğin "20 Aralık 2026 16:05 · gemma4:e4b-it-qat".
    /// </summary>
    public string TarihMetni { get; set; } = "";

    public bool Onaylandi { get; set; }

    /// <summary>
    /// "Onaylı" ya da "Taslak".
    /// </summary>
    public string DurumMetni { get; set; } = "";
}
