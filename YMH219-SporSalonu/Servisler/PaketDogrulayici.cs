using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Paket bilgilerinin kaydedilmeden önce denetlendiği kurallar.
/// </summary>
/// <remarks>
/// Veritabanına bakmayan kurallar buradadır; aynı adda ikinci paket denetimi PaketServisi'nde.
/// </remarks>
public static class PaketDogrulayici
{
    public const int EnUzunSureGun = 730;
    public const decimal EnYuksekFiyat = 100000;

    /// <summary>
    /// Paketin alanlarını denetler.
    /// </summary>
    /// <returns>Hatalı alanın adı → hata mesajı. Boşsa paket kaydedilebilir.</returns>
    public static Dictionary<string, string> Dogrula(Paket paket)
    {
        Dictionary<string, string> hatalar = new Dictionary<string, string>();

        string ad = paket.Ad.Trim();
        if (ad.Length < 2 || ad.Length > 40)
            hatalar[nameof(Paket.Ad)] = "Paket adı 2–40 karakter olmalı.";

        if (paket.SureGun < 1 || paket.SureGun > EnUzunSureGun)
            hatalar[nameof(Paket.SureGun)] = $"Süre 1–{EnUzunSureGun} gün olmalı.";

        if (paket.Fiyat <= 0 || paket.Fiyat > EnYuksekFiyat)
            hatalar[nameof(Paket.Fiyat)] =
                $"Fiyat 0'dan büyük ve en çok {EnYuksekFiyat:N0} ₺ olmalı.";

        if (paket.GirisHakki != null && paket.GirisHakki < 1)
            hatalar[nameof(Paket.GirisHakki)] =
                "Giriş hakkı en az 1 olmalı ya da Sınırsız seçilmeli.";

        if (paket.PtSeansSayisi < 0)
            hatalar[nameof(Paket.PtSeansSayisi)] = "Özel ders seansı eksi olamaz.";

        // Dondurma, üyeliğin bitişini dondurulan gün kadar uzatır; sürenin yarısını geçmesi paketin anlamını bozar.
        if (paket.DondurmaHakkiGun < 0 || paket.DondurmaHakkiGun > paket.SureGun / 2)
            hatalar[nameof(Paket.DondurmaHakkiGun)] =
                $"Dondurma hakkı 0 ile sürenin yarısı ({paket.SureGun / 2} gün) arasında olmalı.";

        return hatalar;
    }
}
