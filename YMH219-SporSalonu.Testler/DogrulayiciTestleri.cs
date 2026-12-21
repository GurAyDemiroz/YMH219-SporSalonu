using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Testler;

/// <summary>
/// Form doğrulayıcıları: ölçüm, ödeme ve paket. Hepsi hatalı alanın adı → mesaj sözlüğü döndürür.
/// </summary>
public class DogrulayiciTestleri
{
    [Fact]
    public void OlcumdeKasKutlesiKilodanKucukOlmali()
    {
        VucutOlcumu olcum = new VucutOlcumu
        {
            Tarih = Ornek.Bugun,
            KiloKg = 70,
            BoyCm = 175,
            KasKutlesiKg = 75,
        };

        var hatalar = OlcumDogrulayici.Dogrula(olcum, Ornek.Bugun);

        Assert.True(hatalar.ContainsKey(nameof(VucutOlcumu.KasKutlesiKg)));
    }

    [Fact]
    public void OlcumTarihiGelecekteOlamaz()
    {
        VucutOlcumu olcum = new VucutOlcumu
        {
            Tarih = Ornek.Bugun.AddDays(1),
            KiloKg = 70,
            BoyCm = 175,
        };

        var hatalar = OlcumDogrulayici.Dogrula(olcum, Ornek.Bugun);

        Assert.Equal([nameof(VucutOlcumu.Tarih)], hatalar.Keys);
    }

    [Fact]
    public void OdemeKalanBorctanBuyukOlamaz()
    {
        Odeme odeme = new Odeme { UyelikId = 7, Tutar = 600 };

        var hatalar = OdemeDogrulayici.Dogrula(odeme, kalanBorc: 500);

        Assert.True(hatalar.ContainsKey(nameof(Odeme.Tutar)));
    }

    [Fact]
    public void PaketSuresiSifirGunOlamaz()
    {
        Paket paket = Ornek.Paket();
        paket.SureGun = 0;

        var hatalar = PaketDogrulayici.Dogrula(paket);

        // Dondurma hakkı (20 gün) artık süreden uzun olduğu için o alan da hata verir; burada süre aranır.
        Assert.Contains(nameof(Paket.SureGun), hatalar.Keys);
    }
}
