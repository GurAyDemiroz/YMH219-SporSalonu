using YMH219_SporSalonu.Servisler;

namespace YMH219_SporSalonu.Testler;

/// <summary>
/// Yapay zekâ kaynağı penceresindeki model listesi ve tahmini maliyet. Hiçbir modele bağlanılmaz.
/// </summary>
public class ModelMaliyetiTestleri
{
    private static readonly DateTime sunumGunu = new DateTime(2026, 12, 23);

    [Fact]
    public void MaliyetGirisVeCikisTokenlarindanHesaplanir()
    {
        ModelSecenegi model = new ModelSecenegi(
            "deneme",
            "",
            false,
            2000,
            new ModelFiyati(new DateTime(2026, 1, 1), 1.0, 10.0)
        );

        // 400 × 1 $ + 2000 × 10 $ = 20.400; milyona bölünür.
        Assert.Equal(0.0204, model.ProgramMaliyeti(sunumGunu), 6);
        Assert.Equal("≈ 0,020 $", model.KisaMaliyet(sunumGunu));
    }

    [Fact]
    public void IleriTarihliZamGunuGelinceYeniFiyatKullanilir()
    {
        ModelSecenegi model = YapayZekaAyari.ModelBul("gemini", "gemini-3.8-flash")!;

        double eski = model.ProgramMaliyeti(new DateTime(2026, 12, 31));
        double yeni = model.ProgramMaliyeti(new DateTime(2027, 1, 1));

        Assert.Equal(eski * 2, yeni, 6);
        Assert.Contains("22.12.2026", model.MaliyetCumlesi(new DateTime(2026, 12, 31)));
        Assert.Contains("01.01.2027", model.MaliyetCumlesi(new DateTime(2027, 1, 1)));
    }

    [Fact]
    public void UcretsizKatmanYalnizVarsaYazilir()
    {
        ModelSecenegi gemini = YapayZekaAyari.ModelBul("gemini", "gemini-3.8-flash")!;
        ModelSecenegi openai = YapayZekaAyari.ModelBul("openai", "gpt-6-luna")!;

        Assert.Contains("Ücretsiz katmanda", gemini.MaliyetCumlesi(sunumGunu));
        Assert.DoesNotContain("Ücretsiz", openai.MaliyetCumlesi(sunumGunu));
    }

    [Theory]
    [InlineData("gemini", " GEMINI-3.8-flash ", true)]
    [InlineData("gemini", "elle-yazilan-model", false)]
    [InlineData("openai", "gemini-3.8-flash", false)]
    [InlineData("ozel", "gemini-3.8-flash", false)]
    public void ModelYalnizKendiSaglayicisininListesindeBulunur(
        string saglayici,
        string model,
        bool beklenen
    )
    {
        Assert.Equal(beklenen, YapayZekaAyari.ModelBul(saglayici, model) != null);
    }

    [Fact]
    public void OnerilenModelListededir()
    {
        foreach (ApiSaglayici s in YapayZekaAyari.Saglayicilar.Where(s => s.Modeller.Length > 0))
            Assert.NotNull(YapayZekaAyari.ModelBul(s.Kod, s.Model));
    }

    [Fact]
    public void OllamaModeliSecilmediyseAyarDosyasindakiKullanilir()
    {
        Assert.Equal(Ayarlar.OllamaModeli, new YapayZekaAyari().GecerliOllamaModeli());
        Assert.Equal(
            "qwen:4b",
            new YapayZekaAyari { OllamaModeli = "qwen:4b" }.GecerliOllamaModeli()
        );
    }
}
