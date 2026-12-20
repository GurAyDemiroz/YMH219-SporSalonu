namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Paket listesindeki bir kartın gösterdiği bilgiler.
/// </summary>
/// <remarks>
/// Veritabanı varlığı değildir; paket ve satış sayılarından ekrana hazır metinler üretilir.
/// HTML şablonundaki ${...} alanları bu sınıfın özelliklerine bağlanır.
/// </remarks>
public class PaketKarti
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";

    /// <summary>
    /// Paketin hakları tek satırda, örneğin "90 gün · sınırsız giriş · 15 gün dondurma".
    /// </summary>
    public string Ozellikler { get; set; } = "";

    /// <summary>
    /// Satış fiyatı, örneğin "4.800 ₺".
    /// </summary>
    public string FiyatMetni { get; set; } = "";

    /// <summary>
    /// Fiyatın güne düşen payı, örneğin "53 ₺ / gün"; paketleri karşılaştırmayı kolaylaştırır.
    /// </summary>
    public string GunlukMetni { get; set; } = "";

    /// <summary>
    /// Süren (aktif ya da dondurulmuş) ve toplam satış, örneğin "42 süren üyelik · 310 satış".
    /// </summary>
    public string SatisBilgisi { get; set; } = "";

    /// <summary>
    /// Süren üyelik sayısı; satıştan kaldırırken uyarı göstermek için.
    /// </summary>
    public int SurenUyelik { get; set; }

    /// <summary>
    /// Paket satışta mı.
    /// </summary>
    public bool Aktif { get; set; }

    /// <summary>
    /// Rozet yazısı: "Satışta" ya da "Satış dışı".
    /// </summary>
    public string Durum => Aktif ? "Satışta" : "Satış dışı";

    /// <summary>
    /// Rozetin CSS sınıfı (Ortak.css).
    /// </summary>
    public string DurumSinifi => Aktif ? "rozet-yesil" : "rozet-gri";

    /// <summary>
    /// Kartın düğmesinde yazan işlem: satıştaki pakette "Satıştan kaldır", öbüründe "Satışa al".
    /// </summary>
    public string AktiflikIslemi => Aktif ? "Satıştan kaldır" : "Satışa al";
}
