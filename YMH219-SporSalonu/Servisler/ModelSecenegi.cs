using System.Globalization;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Bir modelin ABD doları cinsinden, 1 milyon token başına fiyatı.
/// </summary>
/// <param name="Baslangic">Bu fiyatın geçerli olduğu ilk gün.</param>
/// <param name="Giris">İstemdeki 1 milyon tokenın fiyatı.</param>
/// <param name="Cikis">Cevaptaki 1 milyon tokenın fiyatı (modelin düşünme tokenları dahil).</param>
public record ModelFiyati(DateTime Baslangic, double Giris, double Cikis);

/// <summary>
/// Model listesinde önerilen bir bulut modeli ve tahmini maliyeti.
/// </summary>
/// <remarks>
/// Maliyet kesin değildir: istem ve cevap uzunluğu üyeye, gün sayısına ve modelin ne kadar düşündüğüne göre
/// değişir. Gerçek ücreti sağlayıcı kendi sayfasında gösterir.
/// </remarks>
/// <param name="Ad">Sağlayıcının belgesindeki model adı; isteğe aynen konur.</param>
/// <param name="Aciklama">Listede adın altında görünen kısa açıklama.</param>
/// <param name="UcretsizKatman">Sağlayıcı bu modeli sınırlı kotayla ücretsiz de sunuyorsa <see langword="true"/>.</param>
/// <param name="CikisTokeni">Bir programda harcanan yaklaşık çıkış tokenı (düşünme + cevap).</param>
/// <param name="Fiyatlar">Geçerlilik tarihine göre sıralı fiyatlar; ileri tarihli zam da yazılabilir.</param>
public record ModelSecenegi(
    string Ad,
    string Aciklama,
    bool UcretsizKatman,
    int CikisTokeni,
    params ModelFiyati[] Fiyatlar
)
{
    /// <summary>
    /// Bir program isteminin yaklaşık token sayısı (Türkçe istem + JSON şeması).
    /// </summary>
    public const int GirisTokeni = 400;

    private static readonly CultureInfo turkce = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>
    /// Verilen günde geçerli fiyat.
    /// </summary>
    public ModelFiyati Fiyat(DateTime gun)
    {
        return Fiyatlar.LastOrDefault(f => f.Baslangic <= gun.Date) ?? Fiyatlar[0];
    }

    /// <summary>
    /// Bir antrenman programının yaklaşık maliyeti (dolar).
    /// </summary>
    public double ProgramMaliyeti(DateTime gun)
    {
        ModelFiyati fiyat = Fiyat(gun);
        return (GirisTokeni * fiyat.Giris + CikisTokeni * fiyat.Cikis) / 1_000_000;
    }

    /// <summary>
    /// Program başına maliyetin yazısı, örneğin "0,012 $".
    /// </summary>
    public string Tutar(DateTime gun)
    {
        return ProgramMaliyeti(gun).ToString("0.000", turkce) + " $";
    }

    /// <summary>
    /// Listede modelin karşısında görünen kısa maliyet, örneğin "≈ 0,012 $".
    /// </summary>
    public string KisaMaliyet(DateTime gun)
    {
        return "≈ " + Tutar(gun);
    }

    /// <summary>
    /// Model kutusunun altında görünen maliyet cümlesi.
    /// </summary>
    public string MaliyetCumlesi(DateTime gun)
    {
        return $"Program başına yaklaşık {Tutar(gun)} "
            + $"(100 programda {(ProgramMaliyeti(gun) * 100).ToString("0.0", turkce)} $). "
            + $"Tahminidir, {Fiyat(gun).Baslangic.ToString("dd.MM.yyyy", turkce)} fiyatıyla."
            + (UcretsizKatman ? " Ücretsiz katmanda 0 $." : "");
    }
}
