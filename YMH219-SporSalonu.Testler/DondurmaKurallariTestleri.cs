using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Testler;

/// <summary>
/// Dondurma kuralları: DondurmaServisi.Denetle. "Bugün" parametreyle verildiği için saatten bağımsızdır.
/// </summary>
public class DondurmaKurallariTestleri
{
    private static DondurmaHakki Hak(int toplam = 20, int kullanilan = 0) =>
        new DondurmaHakki
        {
            UyelikId = 1,
            PaketAdi = "3 Aylık",
            Suruyor = true,
            Baslangic = Ornek.Bugun.AddDays(-30),
            Bitis = Ornek.Bugun.AddDays(60),
            ToplamGun = toplam,
            KullanilanGun = kullanilan,
        };

    [Fact]
    public void KalanHaktanFazlaGunDondurulamaz()
    {
        DondurmaHakki hak = Hak(toplam: 20, kullanilan: 15);

        var hatalar = DondurmaServisi.Denetle(hak, Ornek.Bugun, 6, Ornek.Bugun);

        Assert.True(hatalar.ContainsKey(nameof(Dondurma.GunSayisi)));
    }

    [Fact]
    public void DondurmaGecmisGuneYazilamaz()
    {
        var hatalar = DondurmaServisi.Denetle(Hak(), Ornek.Bugun.AddDays(-1), 5, Ornek.Bugun);

        Assert.True(hatalar.ContainsKey(nameof(Dondurma.Baslangic)));
    }

    [Fact]
    public void AcikDondurmaVarkenYenisiYapilamaz()
    {
        DondurmaHakki hak = Hak();
        hak.AcikBaslangic = Ornek.Bugun;
        hak.AcikBitis = Ornek.Bugun.AddDays(4);

        var hatalar = DondurmaServisi.Denetle(hak, Ornek.Bugun.AddDays(10), 3, Ornek.Bugun);

        Assert.True(hatalar.ContainsKey(""));
    }

    [Fact]
    public void SonrakiUyeligeTasanDondurmaReddedilir()
    {
        // Üyelik 60 gün sonra bitiyor, sonraki üyelik 65. gün başlıyor: bitiş en çok 4 gün uzayabilir.
        DondurmaHakki hak = Hak();
        hak.SonrakiBaslangic = Ornek.Bugun.AddDays(65);

        Assert.True(
            DondurmaServisi
                .Denetle(hak, Ornek.Bugun, 5, Ornek.Bugun)
                .ContainsKey(nameof(Dondurma.GunSayisi))
        );
        Assert.Empty(DondurmaServisi.Denetle(hak, Ornek.Bugun, 4, Ornek.Bugun));
    }
}
