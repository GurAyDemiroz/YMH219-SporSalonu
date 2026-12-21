using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Testler;

/// <summary>
/// Turnike kararı: GirisServisi.Degerlendir. Veritabanı kullanılmaz; üye ve üyelikler bellekte kurulur.
/// </summary>
public class GirisKurallariTestleri
{
    [Fact]
    public void PasifUyeTurniktenGecemez()
    {
        Uye uye = Ornek.Uye(aktif: false);

        var (_, red, _) = GirisServisi.Degerlendir(uye, [Ornek.Uyelik(-5, 25)], Ornek.Bugun);

        Assert.Equal("Üye pasif", red);
    }

    [Fact]
    public void HicUyeligiOlmayanUyeGecemez()
    {
        var (gecerli, red, _) = GirisServisi.Degerlendir(Ornek.Uye(), [], Ornek.Bugun);

        Assert.Null(gecerli);
        Assert.Equal("Üyeliği yok", red);
    }

    [Fact]
    public void HenuzBaslamamisUyelikleGirilemez()
    {
        Uyelik ileride = Ornek.Uyelik(3, 33, UyelikDurumu.Bekliyor);

        var (_, red, _) = GirisServisi.Degerlendir(Ornek.Uye(), [ileride], Ornek.Bugun);

        Assert.Equal("Üyelik henüz başlamadı", red);
    }

    [Fact]
    public void SuresiDolmusUyelikleGirilemez()
    {
        Uyelik biten = Ornek.Uyelik(-40, -10);

        var (_, red, _) = GirisServisi.Degerlendir(Ornek.Uye(), [biten], Ornek.Bugun);

        Assert.Equal("Üyeliğin süresi dolmuş", red);
    }

    [Fact]
    public void BugunuKapsayanDondurmaVarsaGirilemez()
    {
        Uyelik uyelik = Ornek.Uyelik(-10, 20);
        uyelik.Dondurmalar.Add(
            new Dondurma { Baslangic = Ornek.Bugun.AddDays(-1), Bitis = Ornek.Bugun.AddDays(5) }
        );

        var (_, red, _) = GirisServisi.Degerlendir(Ornek.Uye(), [uyelik], Ornek.Bugun);

        Assert.Equal("Üyelik dondurulmuş", red);
    }

    [Fact]
    public void GirisHakkiBitenKartlaGirilemez()
    {
        Uyelik kart = Ornek.Uyelik(-10, 20, kalanGiris: 0);

        var (_, red, _) = GirisServisi.Degerlendir(Ornek.Uye(), [kart], Ornek.Bugun);

        Assert.Equal("Giriş hakkı bitmiş", red);
    }

    [Fact]
    public void SurenUyelikleGirisKabulEdilir()
    {
        Uyelik uyelik = Ornek.Uyelik(-10, 20);

        var (gecerli, red, _) = GirisServisi.Degerlendir(Ornek.Uye(), [uyelik], Ornek.Bugun);

        Assert.Null(red);
        Assert.Same(uyelik, gecerli);
    }

    [Fact]
    public void UyeliginSonGunuDaGirisKabulEdilir()
    {
        // Bitiş günü dahildir: saat 21:30'da bile o gün geçerli.
        Uyelik sonGun = Ornek.Uyelik(-29, 0);

        var (_, red, _) = GirisServisi.Degerlendir(
            Ornek.Uye(),
            [sonGun],
            Ornek.Bugun.AddHours(21.5)
        );

        Assert.Null(red);
    }
}
