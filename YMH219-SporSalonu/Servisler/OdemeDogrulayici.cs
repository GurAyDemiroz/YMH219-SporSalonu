using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Ödemenin kaydedilmeden önce denetlendiği kurallar.
/// </summary>
/// <remarks>
/// Kalan borç veritabanından hesaplanır (OdemeServisi.Borclar) ve buraya parametre olarak gelir;
/// doğrulayıcının kendisi veritabanına bakmaz.
/// </remarks>
public static class OdemeDogrulayici
{
    public const int EnUzunAciklama = 100;

    /// <summary>
    /// Ödemenin alanlarını denetler.
    /// </summary>
    /// <param name="odeme">Formdan gelen üyelik, tutar ve açıklama.</param>
    /// <param name="kalanBorc">Üyeliğin bu ödemeden önceki borcu; üyelik bulunamadıysa <see langword="null"/>.</param>
    /// <returns>Hatalı alanın adı → hata mesajı. Boşsa ödeme kaydedilebilir.</returns>
    public static Dictionary<string, string> Dogrula(Odeme odeme, decimal? kalanBorc)
    {
        Dictionary<string, string> hatalar = new Dictionary<string, string>();

        if (odeme.UyelikId <= 0 || kalanBorc == null)
            hatalar[nameof(Odeme.UyelikId)] = "Listeden borcu olan bir üyelik seçin.";

        if (odeme.Tutar <= 0)
            hatalar[nameof(Odeme.Tutar)] = "Tutar 0'dan büyük olmalı.";
        else if (kalanBorc != null && odeme.Tutar > kalanBorc)
            hatalar[nameof(Odeme.Tutar)] = $"Tutar kalan borçtan ({kalanBorc:N0} ₺) büyük olamaz.";

        if (odeme.Aciklama != null && odeme.Aciklama.Length > EnUzunAciklama)
            hatalar[nameof(Odeme.Aciklama)] =
                $"Açıklama en çok {EnUzunAciklama} karakter olabilir.";

        return hatalar;
    }
}
