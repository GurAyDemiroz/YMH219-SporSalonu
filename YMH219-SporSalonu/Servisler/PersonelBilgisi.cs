using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Personel formunun düzenlediği bilgiler: bir kullanıcı (giriş hesabı) ve rolü antrenörse bağlı antrenör kaydı.
/// </summary>
/// <remarks>
/// Veritabanı varlığı değildir. Bir kişi iki tabloda olabildiği için (Kullanicilar ve Antrenorler)
/// form ikisini birden bu sınıfla görür; PersonelServisi kaydederken alanları iki tabloya dağıtır.
/// </remarks>
public class PersonelBilgisi
{
    /// <summary>
    /// Giriş hesabının kaydı; hesabı olmayan antrenörde ve yeni personelde <see langword="null"/>.
    /// </summary>
    public int? KullaniciId { get; set; }

    /// <summary>
    /// Bağlı antrenör kaydı; rolü antrenör olmayanlarda genellikle <see langword="null"/>.
    /// </summary>
    public int? AntrenorId { get; set; }

    public string Ad { get; set; } = "";
    public string Soyad { get; set; } = "";
    public KullaniciRolu Rol { get; set; } = KullaniciRolu.Resepsiyon;

    /// <summary>
    /// Antrenör için zorunlu (antrenör kaydının telefonu); öbür rollerde saklanmaz.
    /// </summary>
    public string Telefon { get; set; } = "";

    public string? Uzmanlik { get; set; }
    public decimal SaatUcreti { get; set; }

    /// <summary>
    /// PIN ile programa girebilir mi. Yönetici ve resepsiyonda her zaman evet; antrenörde isteğe bağlı.
    /// </summary>
    public bool GirisHesabi { get; set; } = true;

    /// <summary>
    /// Yönetici yeni PIN verdiyse 6 hane; boşsa PIN değişmez (yeni kullanıcı ilk girişte kendisi belirler).
    /// </summary>
    public string? YeniPin { get; set; }

    /// <summary>
    /// Hesabın PIN'i belirlenmiş mi (formda bilgi olarak gösterilir).
    /// </summary>
    public bool PinVar { get; set; }

    public bool Aktif { get; set; } = true;

    public string AdSoyad => $"{Ad} {Soyad}".Trim();
}
