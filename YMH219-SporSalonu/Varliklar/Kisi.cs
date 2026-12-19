using Microsoft.EntityFrameworkCore;

namespace YMH219_SporSalonu.Varliklar;

/// <summary>
/// Üye ve antrenörün ortak bilgileri.
/// </summary>
/// <remarks>
/// Kendi tablosu yoktur; alanları alt sınıfların tablolarına yazılır.
/// </remarks>
public abstract class Kisi
{
    [Comment("Kayıt numarası")]
    public int Id { get; set; }

    [Comment("Adı")]
    public string Ad { get; set; } = "";

    [Comment("Soyadı")]
    public string Soyad { get; set; } = "";

    [Comment("Cep telefonu")]
    public string Telefon { get; set; } = "";

    [Comment("Kişi aktif mi; ayrılan kişi silinmez, pasife alınır")]
    public bool Aktif { get; set; } = true;

    public string AdSoyad => Ad + " " + Soyad;

    public abstract string Rol { get; }

    public override string ToString()
    {
        return AdSoyad;
    }
}
