namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Personel listesindeki bir kartın gösterdiği bilgiler.
/// </summary>
/// <remarks>
/// Kart ya bir kullanıcıdan (giriş hesabı, varsa bağlı antrenör kaydıyla) ya da hesabı olmayan
/// bir antrenörden üretilir. HTML şablonundaki ${...} alanları bu sınıfın özelliklerine bağlanır.
/// </remarks>
public class PersonelKarti
{
    public int? KullaniciId { get; set; }
    public int? AntrenorId { get; set; }

    /// <summary>
    /// Listede yerinde güncelleme için tekil anahtar: "k12" (kullanıcı) ya da "a3" (yalnız antrenör).
    /// </summary>
    public string Anahtar => KullaniciId != null ? $"k{KullaniciId}" : $"a{AntrenorId}";

    public string AdSoyad { get; set; } = "";

    /// <summary>
    /// Avatar dairesindeki baş harfler.
    /// </summary>
    public string Bas { get; set; } = "";

    public string RolAdi { get; set; } = "";

    /// <summary>
    /// Rolün altındaki ayrıntı, örneğin "0532 … · Fitness · 450 ₺ / saat".
    /// </summary>
    public string Ayrinti { get; set; } = "";

    /// <summary>
    /// Giriş durumu: "PIN belirlendi", "PIN ilk girişte belirlenecek" ya da "Giriş hesabı yok".
    /// </summary>
    public string GirisBilgisi { get; set; } = "";

    public bool PinVar { get; set; }
    public bool Aktif { get; set; }

    /// <summary>
    /// Oturumdaki kullanıcının kendi kartı mı (listede "siz" diye işaretlenir).
    /// </summary>
    public bool Ben { get; set; }

    public string Durum => Aktif ? "Aktif" : "Pasif";
    public string NoktaSinifi => Aktif ? "nokta-yesil" : "nokta-gri";
    public string AktiflikIslemi => Aktif ? "Pasife al" : "Aktif yap";
}
