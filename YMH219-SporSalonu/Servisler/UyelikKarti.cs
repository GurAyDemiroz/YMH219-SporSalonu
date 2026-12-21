namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Üyelik listesindeki bir kartın gösterdiği bilgiler.
/// </summary>
/// <remarks>
/// Veritabanı varlığı değildir; üyelik, üye ve paketten ekrana hazır metinler üretilir.
/// HTML şablonundaki ${...} alanları bu sınıfın özelliklerine bağlanır.
/// </remarks>
public class UyelikKarti
{
    public int Id { get; set; }

    /// <summary>
    /// Üyenin adı ve numarası, örneğin "Ayşe Yılmaz · SS-0042".
    /// </summary>
    public string UyeMetni { get; set; } = "";

    /// <summary>
    /// Paket adı ve yenileme bilgisi, örneğin "3 Aylık · 2. yenileme".
    /// </summary>
    public string PaketMetni { get; set; } = "";

    /// <summary>
    /// Tarih aralığı, örneğin "01.10.2026 – 30.12.2026".
    /// </summary>
    public string TarihMetni { get; set; } = "";

    /// <summary>
    /// Kalan gün ve haklar, örneğin "10 gün kaldı · 4 giriş".
    /// </summary>
    public string KalanMetni { get; set; } = "";

    /// <summary>
    /// Satış anındaki fiyat, örneğin "4.800 ₺".
    /// </summary>
    public string FiyatMetni { get; set; } = "";

    /// <summary>
    /// Rozet yazısı: Bekliyor, Aktif, Donduruldu, Bitti, İptal.
    /// </summary>
    public string Durum { get; set; } = "";

    /// <summary>
    /// Rozetin CSS sınıfı (Ortak.css).
    /// </summary>
    public string DurumSinifi { get; set; } = "rozet-gri";

    /// <summary>
    /// Üyelik sürüyor mu (bekliyor, aktif ya da dondurulmuş); süzgeç bunu kullanır.
    /// </summary>
    public bool Suruyor { get; set; }

    /// <summary>
    /// Kartta Yenile düğmesi görünsün mü: iptal edilmemiş ve henüz yenilenmemiş (zincirin son halkası).
    /// </summary>
    public bool Yenilenebilir { get; set; }

    /// <summary>
    /// Kartta Dondur düğmesi görünsün mü: üyelik sürüyor, pakette kalan dondurma hakkı var ve açık dondurma yok.
    /// </summary>
    public bool Dondurulabilir { get; set; }

    /// <summary>
    /// Süren ya da ileride başlayacak dondurmanın kaydı; varsa kartta "Dondurmayı bitir" düğmesi görünür.
    /// </summary>
    public int? AcikDondurmaId { get; set; }
}
