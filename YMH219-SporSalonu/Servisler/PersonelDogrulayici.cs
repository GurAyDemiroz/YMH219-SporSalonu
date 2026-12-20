using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Personel bilgilerinin kaydedilmeden önce denetlendiği kurallar.
/// </summary>
/// <remarks>
/// Veritabanına bakmayan kurallar buradadır; "son aktif yönetici" kuralı veritabanı gerektirdiği için PersonelServisi'nde.
/// </remarks>
public static class PersonelDogrulayici
{
    public const decimal EnYuksekSaatUcreti = 10_000;

    /// <summary>
    /// Personelin alanlarını denetler.
    /// </summary>
    /// <returns>Hatalı alanın adı → hata mesajı. Boşsa kaydedilebilir.</returns>
    public static Dictionary<string, string> Dogrula(PersonelBilgisi p)
    {
        Dictionary<string, string> hatalar = new Dictionary<string, string>();

        UyeDogrulayici.AdiDenetle(p.Ad, nameof(PersonelBilgisi.Ad), "Ad", hatalar);
        UyeDogrulayici.AdiDenetle(p.Soyad, nameof(PersonelBilgisi.Soyad), "Soyad", hatalar);

        if (p.Rol == KullaniciRolu.Antrenor)
        {
            if (UyeDogrulayici.TelefonuDuzenle(p.Telefon) == null)
                hatalar[nameof(PersonelBilgisi.Telefon)] =
                    "Antrenörün cep telefonu 05xx xxx xx xx biçiminde olmalı.";
            if (p.SaatUcreti < 0 || p.SaatUcreti > EnYuksekSaatUcreti)
                hatalar[nameof(PersonelBilgisi.SaatUcreti)] =
                    $"Saat ücreti 0 ile {EnYuksekSaatUcreti:N0} ₺ arasında olmalı.";
        }
        else if (!p.GirisHesabi)
        {
            // Yönetici ve resepsiyon yalnız giriş hesabı olarak vardır; hesapsız kayıt anlamsız olur.
            hatalar[nameof(PersonelBilgisi.GirisHesabi)] =
                "Yönetici ve resepsiyon görevlisinin giriş hesabı olmalı.";
        }

        if (!string.IsNullOrEmpty(p.YeniPin))
        {
            if (!PinKoruyucu.BicimiDogru(p.YeniPin))
                hatalar[nameof(PersonelBilgisi.YeniPin)] =
                    $"PIN {PinKoruyucu.HANE} rakamdan oluşmalı.";
            else if (!p.GirisHesabi)
                hatalar[nameof(PersonelBilgisi.YeniPin)] =
                    "Giriş hesabı olmayan kişiye PIN verilemez.";
        }

        return hatalar;
    }
}
