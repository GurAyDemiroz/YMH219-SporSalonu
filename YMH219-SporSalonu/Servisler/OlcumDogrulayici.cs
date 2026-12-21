using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Vücut ölçümünün kaydedilmeden önce denetlendiği kurallar (veritabanına bakmaz).
/// </summary>
/// <remarks>
/// Sınırlar yetişkin bir salon üyesi için makul aralıklardır; amaç yazım hatasını (ör. 75 yerine 750 kg) yakalamak.
/// Zorunlu alanlar kilo ve boy; öbürleri boş bırakılabilir, doluysa aralığa bakılır.
/// </remarks>
public static class OlcumDogrulayici
{
    /// <summary>
    /// Ölçüm en çok bu kadar gün geriye yazılabilir (kâğıttan sonradan girilen ölçümler için).
    /// </summary>
    public const int EnFazlaGeriGun = 365;

    /// <summary>
    /// Ölçümün alanlarını denetler.
    /// </summary>
    /// <param name="olcum">Formdan gelen ölçüm.</param>
    /// <param name="bugun">Bugünün tarihi (sınamada sabit verilebilsin diye parametre).</param>
    /// <returns>Hatalı alanın adı → hata mesajı. Boşsa ölçüm kaydedilebilir.</returns>
    public static Dictionary<string, string> Dogrula(VucutOlcumu olcum, DateTime bugun)
    {
        Dictionary<string, string> hatalar = new Dictionary<string, string>();

        if (olcum.Tarih.Date > bugun)
            hatalar[nameof(VucutOlcumu.Tarih)] = "Ölçüm tarihi bugünden sonra olamaz.";
        else if (olcum.Tarih.Date < bugun.AddDays(-EnFazlaGeriGun))
            hatalar[nameof(VucutOlcumu.Tarih)] =
                $"Ölçüm en çok {EnFazlaGeriGun} gün geriye yazılabilir.";

        Aralik(olcum.KiloKg, 30, 250, "Kilo", "kg", nameof(VucutOlcumu.KiloKg), hatalar);
        Aralik(olcum.BoyCm, 120, 220, "Boy", "cm", nameof(VucutOlcumu.BoyCm), hatalar);
        Aralik(olcum.YagOrani, 3, 60, "Yağ oranı", "%", nameof(VucutOlcumu.YagOrani), hatalar);
        Aralik(
            olcum.KasKutlesiKg,
            10,
            120,
            "Kas kütlesi",
            "kg",
            nameof(VucutOlcumu.KasKutlesiKg),
            hatalar
        );
        Aralik(olcum.BelCm, 40, 200, "Bel", "cm", nameof(VucutOlcumu.BelCm), hatalar);
        Aralik(olcum.KalcaCm, 50, 200, "Kalça", "cm", nameof(VucutOlcumu.KalcaCm), hatalar);
        Aralik(olcum.GogusCm, 50, 200, "Göğüs", "cm", nameof(VucutOlcumu.GogusCm), hatalar);
        Aralik(olcum.KolCm, 15, 70, "Kol", "cm", nameof(VucutOlcumu.KolCm), hatalar);

        if (
            olcum.KasKutlesiKg is double kas
            && !hatalar.ContainsKey(nameof(VucutOlcumu.KiloKg))
            && kas >= olcum.KiloKg
        )
            hatalar[nameof(VucutOlcumu.KasKutlesiKg)] = "Kas kütlesi kilodan küçük olmalı.";

        if (olcum.Not?.Trim().Length > 300)
            hatalar[nameof(VucutOlcumu.Not)] = "Not en çok 300 karakter olabilir.";
        return hatalar;
    }

    /// <summary>
    /// Değer doluysa [enAz, enCok] aralığında mı bakar; boş (null) isteğe bağlı alan denetlenmez.
    /// </summary>
    private static void Aralik(
        double? deger,
        double enAz,
        double enCok,
        string ad,
        string birim,
        string alan,
        Dictionary<string, string> hatalar
    )
    {
        if (deger == null)
            return;
        if (deger < enAz || deger > enCok)
            hatalar[alan] =
                birim == "%"
                    ? $"{ad} %{enAz}–{enCok} arasında olmalı."
                    : $"{ad} {enAz}–{enCok} {birim} arasında olmalı.";
    }
}
