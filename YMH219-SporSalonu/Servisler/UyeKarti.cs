namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Üye listesindeki bir kartın gösterdiği bilgiler.
/// </summary>
/// <remarks>
/// Veritabanı varlığı değildir; üye ve son üyeliğinden ekrana hazır metinler üretilir.
/// HTML şablonundaki ${...} alanları bu sınıfın özelliklerine bağlanır.
/// </remarks>
public class UyeKarti
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";

    /// <summary>
    /// Yuvarlak resim yerine gösterilen baş harfler, örneğin "AY".
    /// </summary>
    public string Bas { get; set; } = "";
    public string UyeNo { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string PaketAdi { get; set; } = "";

    /// <summary>
    /// Son üyeliğin bitişi ve kalan gün, örneğin "12.01.2027 · 23 gün kaldı".
    /// </summary>
    public string BitisBilgisi { get; set; } = "";

    /// <summary>
    /// Gösterilen üyeliğin bitiş tarihi; üyelik hiç satılmadıysa boş. Dışa aktarılan listenin "Bitiş" sütunu
    /// (Excel'de tarih hücresi).
    /// </summary>
    public DateTime? Bitis { get; set; }

    /// <summary>
    /// Rozet yazısı: Aktif, Donduruldu, Bekliyor, Süresi doldu, Üyeliksiz ya da Pasif.
    /// </summary>
    public string Durum { get; set; } = "";

    /// <summary>
    /// Rozetin CSS sınıfı (Ortak.css): rozet-yesil, rozet-mavi, rozet-kirmizi ya da rozet-gri.
    /// </summary>
    public string DurumSinifi { get; set; } = "rozet-gri";

    /// <summary>
    /// Kalan gün çubuğunun üstündeki yazı, örneğin "24 gün kaldı" ya da "Süresi doldu".
    /// </summary>
    public string KalanYazisi { get; set; } = "";

    /// <summary>
    /// Kalan gün çubuğunun dolgusunun sınıfları: genişlik adımı (g0–g10) ve renk, örneğin "dolgu g6".
    /// </summary>
    public string CubukSinifi { get; set; } = "dolgu g0";

    /// <summary>
    /// Kişi aktif mi; pasif üyenin kartında "Geri al" düğmesi görünür.
    /// </summary>
    public bool Aktif { get; set; }

    /// <summary>
    /// Kartın düğmesinde yazan işlem: aktif üyede "Pasife al", pasif üyede "Geri al".
    /// </summary>
    public string AktiflikIslemi => Aktif ? "Pasife al" : "Geri al";

    /// <summary>
    /// Aramada bakılan metin: ad, soyad, üye no ve telefon, küçük harfle ve boşluksuz telefonla.
    /// </summary>
    public string AramaMetni { get; set; } = "";
}
