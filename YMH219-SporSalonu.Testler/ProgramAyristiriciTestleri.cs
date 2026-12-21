using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Testler;

/// <summary>
/// Yapay zekâ cevabını program satırlarına ayıran ProgramAyristirici. Model çağrılmaz; cevap metni elle verilir.
/// </summary>
public class ProgramAyristiriciTestleri
{
    [Theory]
    [InlineData("Pazartesi: göğüs, Çarşamba: sırt")]
    [InlineData("{\"gunler\": \"yok\"}")]
    [InlineData("{\"gunler\": [{\"egzersizler\": [{\"ad\": \"Squat\"}]}]}")]
    public void BozukCevapCokmezBosListeDoner(string cevap)
    {
        List<ProgramSatiri> satirlar = ProgramAyristirici.Satirlar(cevap);

        Assert.Empty(satirlar);
    }

    [Fact]
    public void GecerliCevapGunVeSirayaAyrilirSetSayisiSinirlanir()
    {
        string cevap = """
            {"gunler": [
              {"egzersizler": [
                {"ad": "Squat", "set": 3, "tekrar": "10", "agirlikKg": 40, "dinlenmeSn": 90},
                {"ad": "Plank", "set": 50, "tekrar": "30 sn", "agirlikKg": 0, "dinlenmeSn": 60}]},
              {"egzersizler": [
                {"ad": "Lunge", "set": 3, "tekrar": 12, "agirlikKg": null, "dinlenmeSn": 60}]}
            ]}
            """;

        List<ProgramSatiri> satirlar = ProgramAyristirici.Satirlar(cevap);

        Assert.Equal(3, satirlar.Count);
        Assert.Equal((1, 2), (satirlar[1].Gun, satirlar[1].Sira));
        Assert.Equal(20, satirlar[1].Set);
        Assert.Null(satirlar[1].AgirlikKg);
        Assert.Equal((2, 1), (satirlar[2].Gun, satirlar[2].Sira));
    }
}
