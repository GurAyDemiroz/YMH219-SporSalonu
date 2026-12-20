using Microsoft.EntityFrameworkCore;

namespace YMH219_SporSalonu.Varliklar;

/// <summary>
/// Programı kullanan personel; giriş ekranında kart olarak görünür.
/// </summary>
/// <remarks>
/// PIN düz saklanmaz: yalnız tuzlanmış özeti tutulur. PIN'i boş kullanıcı ilk girişte kendi PIN'ini belirler.
/// </remarks>
[Comment("Programı kullanan personel")]
public class Kullanici
{
    [Comment("Kayıt numarası")]
    public int Id { get; set; }

    [Comment("Adı ve soyadı")]
    public string AdSoyad { get; set; } = "";

    [Comment("Yonetici, Resepsiyon ya da Antrenor")]
    public KullaniciRolu Rol { get; set; } = KullaniciRolu.Resepsiyon;

    [Comment("Rolü antrenör ise bağlı antrenör kaydı")]
    public int? AntrenorId { get; set; }
    public Antrenor? Antrenor { get; set; }

    [Comment("PIN'in PBKDF2 özeti (Base64); PIN belirlenmediyse NULL")]
    public string? PinOzeti { get; set; }

    [Comment("Özet için rastgele tuz (Base64)")]
    public string? PinTuzu { get; set; }

    [Comment("Art arda yanlış PIN denemesi")]
    public int YanlisDeneme { get; set; }

    [Comment("Çok yanlış denemeden sonra bekletmenin bittiği an")]
    public DateTime? BeklemeBitis { get; set; }

    [Comment("Kullanıcı aktif mi; ayrılan personel silinmez, pasife alınır")]
    public bool Aktif { get; set; } = true;

    public bool PinVar => PinOzeti != null;

    public string RolAdi =>
        Rol switch
        {
            KullaniciRolu.Yonetici => "Yönetici",
            KullaniciRolu.Antrenor => "Antrenör",
            _ => "Resepsiyon",
        };

    public override string ToString()
    {
        return AdSoyad;
    }
}
