using System.Text.RegularExpressions;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Üye bilgilerinin kaydedilmeden önce denetlendiği kurallar.
/// </summary>
/// <remarks>
/// Veritabanına bakmayan kurallar buradadır; aynı telefonla ikinci üye gibi veritabanı gerektirenler UyeServisi'nde.
/// </remarks>
public static class UyeDogrulayici
{
    /// <summary>
    /// Harflerden oluşan, arada tek boşluk, kesme ya da tire olabilen ad ("Ayşe Nur", "O'Neil").
    /// </summary>
    private static readonly Regex adKurali = new Regex(@"^\p{L}+([ '\-]\p{L}+)*$");

    private static readonly Regex epostaKurali = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    public const int EnKucukYas = 12;
    public const int EnBuyukYas = 90;

    /// <summary>
    /// Telefonu "05xx xxx xx xx" biçimine getirir.
    /// </summary>
    /// <param name="metin">Kullanıcının yazdığı telefon; boşluk, parantez ve tire olabilir.</param>
    /// <returns>Düzenlenmiş telefon; geçerli bir cep telefonu değilse <see langword="null"/>.</returns>
    public static string? TelefonuDuzenle(string? metin)
    {
        string rakamlar = new string((metin ?? "").Where(char.IsDigit).ToArray());
        if (rakamlar.StartsWith("90") && rakamlar.Length == 12)
            rakamlar = rakamlar[2..];
        if (rakamlar.Length == 10 && rakamlar.StartsWith('5'))
            rakamlar = "0" + rakamlar;
        if (rakamlar.Length != 11 || !rakamlar.StartsWith("05"))
            return null;
        return $"{rakamlar[..4]} {rakamlar[4..7]} {rakamlar[7..9]} {rakamlar[9..]}";
    }

    /// <summary>
    /// Üyenin alanlarını denetler.
    /// </summary>
    /// <returns>Hatalı alanın adı → hata mesajı. Boşsa üye kaydedilebilir.</returns>
    public static Dictionary<string, string> Dogrula(Uye uye)
    {
        Dictionary<string, string> hatalar = new Dictionary<string, string>();

        AdiDenetle(uye.Ad, nameof(Uye.Ad), "Ad", hatalar);
        AdiDenetle(uye.Soyad, nameof(Uye.Soyad), "Soyad", hatalar);

        if (TelefonuDuzenle(uye.Telefon) == null)
            hatalar[nameof(Uye.Telefon)] = "Cep telefonu 05xx xxx xx xx biçiminde olmalı.";

        if (!string.IsNullOrWhiteSpace(uye.Eposta) && !epostaKurali.IsMatch(uye.Eposta.Trim()))
            hatalar[nameof(Uye.Eposta)] = "E-posta adresi geçerli değil.";

        if (uye.DogumTarihi > DateTime.Today)
            hatalar[nameof(Uye.DogumTarihi)] = "Doğum tarihi bugünden sonra olamaz.";
        else if (uye.Yas < EnKucukYas || uye.Yas > EnBuyukYas)
            hatalar[nameof(Uye.DogumTarihi)] =
                $"Üye {EnKucukYas} ile {EnBuyukYas} yaş arasında olmalı (şu an {uye.Yas}).";

        if (!string.IsNullOrWhiteSpace(uye.AcilTelefon) && TelefonuDuzenle(uye.AcilTelefon) == null)
            hatalar[nameof(Uye.AcilTelefon)] = "Acil telefon 05xx xxx xx xx biçiminde olmalı.";

        if (!string.IsNullOrWhiteSpace(uye.AcilTelefon) && string.IsNullOrWhiteSpace(uye.AcilKisi))
            hatalar[nameof(Uye.AcilKisi)] = "Acil telefonu verilen kişinin adını yazın.";

        return hatalar;
    }

    /// <summary>
    /// Ad ya da soyadı denetler: boş olamaz, 2–40 harf, yalnız harf (arada boşluk, kesme, tire).
    /// </summary>
    /// <remarks>Personel doğrulayıcısı da aynı kuralı kullanır.</remarks>
    public static void AdiDenetle(
        string deger,
        string alan,
        string etiket,
        Dictionary<string, string> hatalar
    )
    {
        string ad = (deger ?? "").Trim();
        if (ad.Length == 0)
            hatalar[alan] = etiket + " boş olamaz.";
        else if (ad.Length < 2 || ad.Length > 40)
            hatalar[alan] = etiket + " 2 ile 40 harf arasında olmalı.";
        else if (!adKurali.IsMatch(ad))
            hatalar[alan] = etiket + " yalnız harflerden oluşmalı.";
    }
}
