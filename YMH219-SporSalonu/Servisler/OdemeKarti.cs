namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Ödeme listesindeki bir kartın gösterdiği bilgiler.
/// </summary>
/// <remarks>
/// Veritabanı varlığı değildir; ödeme, üyelik, üye ve paketten ekrana hazır metinler üretilir.
/// HTML şablonundaki ${...} alanları bu sınıfın özelliklerine bağlanır.
/// </remarks>
public class OdemeKarti
{
    public int Id { get; set; }

    /// <summary>
    /// Ödemede kartın simgesi (Segoe MDL2 Assets), iadede geri ok.
    /// </summary>
    public string Simge { get; set; } = "";

    /// <summary>
    /// Üyenin adı ve numarası, örneğin "Ayşe Yılmaz · SS-0042".
    /// </summary>
    public string UyeMetni { get; set; } = "";

    /// <summary>
    /// Makbuz numarası, paket ve açıklama, örneğin "M-000123 · 3 Aylık · 2. taksit".
    /// </summary>
    public string AyrintiMetni { get; set; } = "";

    /// <summary>
    /// Tarih, saat ve yöntem, örneğin "20.12.2026 14:05 · Kart".
    /// </summary>
    public string TarihMetni { get; set; } = "";

    /// <summary>
    /// İşaretli tutar: ödemede "+4.800 ₺", iadede "−1.200 ₺".
    /// </summary>
    public string TutarMetni { get; set; } = "";

    /// <summary>
    /// İşaretsiz tutar; dönem özetinde toplamak için.
    /// </summary>
    public decimal Tutar { get; set; }

    /// <summary>
    /// Rozet yazısı: Ödeme ya da İade.
    /// </summary>
    public string Tur { get; set; } = "";

    /// <summary>
    /// İade mi; simge ve rozet rengi buna göre seçilir.
    /// </summary>
    public bool Iade { get; set; }
}
