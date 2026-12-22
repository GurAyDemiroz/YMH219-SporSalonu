using System.Text.Json;
using YMH219_SporSalonu.Arayuz;

namespace YMH219_SporSalonu.Testler;

/// <summary>
/// Yazı boyutu tercihi: aralık sınırı, CSS büyütme ve eski tercih dosyasıyla uyum.
/// </summary>
public class YaziBoyutuTestleri
{
    [Theory]
    [InlineData(40, 100)]
    [InlineData(100, 100)]
    [InlineData(114, 110)]
    [InlineData(115, 120)]
    [InlineData(140, 140)]
    [InlineData(400, 140)]
    public void YuzdeAraligaVeAdimaCekilir(int istenen, int beklenen)
    {
        Assert.Equal(beklenen, YaziBoyutu.Sinirla(istenen));
    }

    [Fact]
    public void SeceneklerYuzdenYuzKirkaOnarOnarArtar()
    {
        Assert.Equal([100, 110, 120, 130, 140], YaziBoyutu.Secenekler());
    }

    [Fact]
    public void CssDekiPikselDegerleriOranlaBuyur()
    {
        string css = ".kart { font-size: 13px; padding: 10px 20px; margin-top: -4px; }";

        string sonuc = YaziBoyutu.CssOlcekle(css, 1.2f);

        Assert.Equal(".kart { font-size: 16px; padding: 12px 24px; margin-top: -5px; }", sonuc);
    }

    [Fact]
    public void InceCizgilerVeSifirOlduguGibiKalir()
    {
        string css = ".kart { border: 1px solid #333; margin: 0px; }";

        Assert.Equal(css, YaziBoyutu.CssOlcekle(css, 1.4f));
    }

    [Fact]
    public void YuzdeYuzdeCssDegismez()
    {
        string css = ".ust-baslik { font-size: 30px; }";

        Assert.Same(css, YaziBoyutu.CssOlcekle(css, 1f));
    }

    [Fact]
    public void MenudeYaziBuyurDikeyBosluklarDaralirYatayVeGenislikKalir()
    {
        string css =
            ".oge { padding: 12px 14px; margin-bottom: 5px; font-size: 14px; width: 24px; }";

        string sonuc = YaziBoyutu.MenuCssOlcekle(css, 1.4f);

        Assert.Equal(
            ".oge { padding: 9px 14px; margin-bottom: 4px; font-size: 20px; width: 24px; }",
            sonuc
        );
    }

    [Theory]
    [InlineData("padding", "10px", "5px 10px")]
    [InlineData("padding", "0px 12px", "0px 12px")]
    [InlineData("padding", "10px 14px 12px", "5px 14px 6px")]
    [InlineData("padding", "10px 14px 12px 8px", "5px 14px 6px 8px")]
    [InlineData("margin-right", "12px", "12px")]
    [InlineData("margin-top", "20px", "10px")]
    public void MenudeYalnizUstVeAltBosluklarDaralir(string ozellik, string deger, string beklenen)
    {
        Assert.Equal(beklenen, YaziBoyutu.DikeyBosluguOlcekle(ozellik, deger, 0.5f));
    }

    [Theory]
    [InlineData(100, 1.212f)]
    [InlineData(120, 1.455f)]
    [InlineData(140, 1.697f)]
    public void DenetimYazisiYuzdeYuzdeOnPuntoOlurAyarOnunUstuneBiner(int yuzde, float beklenen)
    {
        float oran = YaziBoyutu.DenetimOraniHesapla(8.25f, yuzde);

        Assert.Equal(beklenen, oran, 0.001f);
        Assert.Equal(10f * yuzde / 100f, 8.25f * oran, 0.01f);
    }

    [Theory]
    [InlineData(100, 1.101f)]
    [InlineData(140, 1.541f)]
    public void GenisliklerYazidanYavasBuyur(int yuzde, float beklenen)
    {
        float genislik = YaziBoyutu.GenislikOraniHesapla(8.25f, yuzde);

        Assert.Equal(beklenen, genislik, 0.001f);
        Assert.True(genislik < YaziBoyutu.DenetimOraniHesapla(8.25f, yuzde));
    }

    [Fact]
    public void TabanZatenBuyukseDenetimYazisiKuculmez()
    {
        Assert.Equal(1.2f, YaziBoyutu.DenetimOraniHesapla(12f, 120), 0.001f);
    }

    [Fact]
    public void YaziBoyutuOlmayanEskiTercihDosyasiYuzdeYuzSayilir()
    {
        Tercihler? tercihler = JsonSerializer.Deserialize<Tercihler>(
            "{\"Renk\":\"mavi\",\"Koyu\":true}"
        );

        Assert.NotNull(tercihler);
        Assert.Equal(100, tercihler.YaziBoyutu);
        Assert.True(tercihler.Koyu);
    }

    [Fact]
    public void YaziBoyutuTercihDosyasinaYazilipGeriOkunur()
    {
        string json = JsonSerializer.Serialize(new Tercihler { Renk = "yesil", YaziBoyutu = 130 });

        Assert.Equal(130, JsonSerializer.Deserialize<Tercihler>(json)!.YaziBoyutu);
    }
}
