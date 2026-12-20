using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Üyelik satışının kaydedilmeden önce denetlendiği kurallar.
/// </summary>
/// <remarks>
/// Veritabanına bakmayan kurallar buradadır; üyenin ve paketin durumu, süren üyelikle çakışma UyelikServisi'nde.
/// </remarks>
public static class UyelikDogrulayici
{
    /// <summary>
    /// Başlangıç en çok bu kadar gün geriye alınabilir (unutulan satışı ertesi gün girmek için).
    /// </summary>
    public const int EnFazlaGeriGun = 7;

    /// <summary>
    /// Başlangıç en çok bu kadar gün ileriye alınabilir.
    /// </summary>
    public const int EnFazlaIleriGun = 90;

    /// <summary>
    /// Satışın alanlarını denetler.
    /// </summary>
    /// <returns>Hatalı alanın adı → hata mesajı. Boşsa satış kaydedilebilir.</returns>
    public static Dictionary<string, string> Dogrula(Uyelik uyelik, DateTime bugun)
    {
        Dictionary<string, string> hatalar = new Dictionary<string, string>();

        if (uyelik.UyeId <= 0)
            hatalar[nameof(Uyelik.UyeId)] = "Listeden bir üye seçin.";

        if (uyelik.PaketId <= 0)
            hatalar[nameof(Uyelik.PaketId)] = "Bir paket seçin.";

        DateTime baslangic = uyelik.Baslangic.Date;
        if (
            baslangic < bugun.AddDays(-EnFazlaGeriGun)
            || baslangic > bugun.AddDays(EnFazlaIleriGun)
        )
            hatalar[nameof(Uyelik.Baslangic)] =
                $"Başlangıç bugünden en çok {EnFazlaGeriGun} gün önce ya da {EnFazlaIleriGun} gün sonra olabilir.";

        return hatalar;
    }
}
