using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Testler;

/// <summary>
/// Ölçümler ekranının özeti: son değer, ilk ölçüme göre değişim ve değişimin anlamı (iyi / dikkat / kötü / nötr).
/// </summary>
public class OlcumOzetiTestleri
{
    private static VucutOlcumu Olcum(
        int gun,
        double kilo,
        double? yag = null,
        double? kas = null,
        double? bel = null
    ) =>
        new VucutOlcumu
        {
            Tarih = new DateTime(2026, 1, 1).AddDays(gun),
            KiloKg = kilo,
            BoyCm = 175,
            YagOrani = yag,
            KasKutlesiKg = kas,
            BelCm = bel,
        };

    [Fact]
    public void OlcumYoksaOzetBostur()
    {
        OlcumOzeti ozet = OlcumOzeti.Olustur([]);

        Assert.True(ozet.Bos);
        Assert.Contains("henüz ölçümü yok", ozet.Baslik);
    }

    [Fact]
    public void YagDuserseIyiKasDuserseKotuSayilir()
    {
        OlcumOzeti ozet = OlcumOzeti.Olustur([
            Olcum(0, 80, yag: 22, kas: 33, bel: 90),
            Olcum(60, 79, yag: 19.6, kas: 32.4, bel: 90),
        ]);

        Assert.Equal("%19,6", ozet.YagDeger);
        Assert.Equal("−2,4 puan", ozet.YagIyi);
        Assert.Equal("", ozet.YagKotu);
        Assert.Equal("−0,6 kg", ozet.KasKotu);
        Assert.Equal("değişmedi", ozet.BelNotr);
    }

    [Fact]
    public void KilonunAnlamiBmiAraliginaGoreVerilir()
    {
        // 175 cm: 92 kg BMI 30 (obez) → kilo vermek iyi; 70 kg BMI 22,9 (normal) → nötr.
        OlcumOzeti fazla = OlcumOzeti.Olustur([Olcum(0, 95), Olcum(30, 92)]);
        OlcumOzeti normal = OlcumOzeti.Olustur([Olcum(0, 72), Olcum(30, 70)]);

        Assert.Equal("−3 kg", fazla.KiloIyi);
        Assert.Equal("Obez", fazla.BmiKotu);
        Assert.Equal("−2 kg", normal.KiloNotr);
        Assert.Equal("Normal aralıkta", normal.BmiIyi);
    }

    [Theory]
    [InlineData(17.9, OlcumOzeti.Anlam.Dikkat)]
    [InlineData(18.5, OlcumOzeti.Anlam.Iyi)]
    [InlineData(24.9, OlcumOzeti.Anlam.Iyi)]
    [InlineData(25, OlcumOzeti.Anlam.Dikkat)]
    [InlineData(30, OlcumOzeti.Anlam.Kotu)]
    public void BmiSinirlariDunyaSaglikOrgutuSiniflarinaUyar(double bmi, OlcumOzeti.Anlam beklenen)
    {
        Assert.Equal(beklenen, OlcumOzeti.BmiKutusu(bmi).Anlam);
    }

    [Fact]
    public void OlculmeyenDegerdeIlkVeSonOlculduguOlcumKullanilir()
    {
        // Bel yalnız ilk ve üçüncü ölçümde var; ortadaki boşluk atlanır.
        OlcumOzeti ozet = OlcumOzeti.Olustur([
            Olcum(0, 80, bel: 92),
            Olcum(30, 79),
            Olcum(60, 78, bel: 88.5),
            Olcum(90, 78),
        ]);

        Assert.Equal("88,5 cm", ozet.BelDeger);
        Assert.Equal("−3,5 cm", ozet.BelIyi);
        Assert.Equal("—", ozet.KasDeger);
        Assert.Equal("ölçülmedi", ozet.KasNotr);
    }
}
