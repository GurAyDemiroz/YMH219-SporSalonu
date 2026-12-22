using System.Text;
using YMH219_SporSalonu.Servisler;

namespace YMH219_SporSalonu.Testler;

/// <summary>
/// Üye listesinin dışa aktarımı: ortak tablo, CSV metni (ayraç, tırnak, satır sonu, tarih, BOM) ve Excel dosyası.
/// </summary>
public class UyeListesiDisaAktarimTestleri
{
    private static UyeKarti Kart(string ad, DateTime? bitis, string durum = "Aktif") =>
        new UyeKarti
        {
            UyeNo = "U0007",
            AdSoyad = ad,
            Telefon = "0532 111 22 33",
            PaketAdi = "Aylık",
            Bitis = bitis,
            KalanYazisi = "23 gün kaldı",
            Durum = durum,
        };

    [Fact]
    public void HerKartIcinSutunSirasindaBirSatirUretilir()
    {
        List<object?[]> satirlar = UyeListesiDisaAktarim.Satirlar([
            Kart("Ali Yıldız", new DateTime(2027, 1, 12)),
            Kart("Ece Kaya", null, "Üyeliksiz"),
        ]);

        Assert.Equal(2, satirlar.Count);
        Assert.All(satirlar, s => Assert.Equal(UyeListesiDisaAktarim.Sutunlar.Count, s.Length));
        Assert.Equal(new DateTime(2027, 1, 12), satirlar[0][4]);
        Assert.Null(satirlar[1][4]);
    }

    [Fact]
    public void CsvNoktaliVirgulVeCrlfIleYazilirTarihGunAyYil()
    {
        string csv = UyeListesiDisaAktarim.Csv(
            UyeListesiDisaAktarim.Satirlar([Kart("Ali Yıldız", new DateTime(2027, 1, 12))])
        );

        Assert.Equal(
            "Üye no;Ad soyad;Telefon;Paket;Bitiş;Kalan;Durum\r\n"
                + "U0007;Ali Yıldız;0532 111 22 33;Aylık;12.01.2027;23 gün kaldı;Aktif\r\n",
            csv
        );
    }

    [Fact]
    public void BosTarihBosAlanOlur()
    {
        string csv = UyeListesiDisaAktarim.Csv(
            UyeListesiDisaAktarim.Satirlar([Kart("Ece Kaya", null, "Üyeliksiz")])
        );

        Assert.EndsWith(";Aylık;;23 gün kaldı;Üyeliksiz\r\n", csv);
    }

    [Theory]
    [InlineData("Aylık", "Aylık")]
    [InlineData("Aylık; öğrenci", "\"Aylık; öğrenci\"")]
    [InlineData("12 \"Altın\" ay", "\"12 \"\"Altın\"\" ay\"")]
    [InlineData("iki\nsatır", "\"iki\nsatır\"")]
    [InlineData(" boşluklu", "\" boşluklu\"")]
    [InlineData("", "")]
    public void AlanGerektigindeTirnaklanir(string alan, string beklenen)
    {
        Assert.Equal(beklenen, UyeListesiDisaAktarim.CsvAlani(alan));
    }

    [Fact]
    public void CsvBaytlariBomluUtf8TurkceHarflerBozulmaz()
    {
        byte[] baytlar = UyeListesiDisaAktarim.CsvBaytlari("Şükrü Çağlar;İğdır\r\n");

        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, baytlar.Take(3));
        Assert.Equal(
            "Şükrü Çağlar;İğdır\r\n",
            new UTF8Encoding(false).GetString(baytlar, 3, baytlar.Length - 3)
        );
    }

    [Fact]
    public void ExcelDosyasiYazilir()
    {
        using MemoryStream akis = new MemoryStream();

        UyeListesiDisaAktarim.ExcelYaz(
            akis,
            UyeListesiDisaAktarim.Satirlar([Kart("Ali Yıldız", new DateTime(2027, 1, 12))])
        );

        byte[] dosya = akis.ToArray();
        // .xlsx bir zip arşividir: "PK" ile başlar.
        Assert.True(dosya.Length > 1000);
        Assert.Equal((byte)'P', dosya[0]);
        Assert.Equal((byte)'K', dosya[1]);
    }

    [Theory]
    [InlineData(DisaAktarmaBicimi.Pdf, "pdf")]
    [InlineData(DisaAktarmaBicimi.Excel, "xlsx")]
    [InlineData(DisaAktarmaBicimi.Csv, "csv")]
    public void BicimeGoreUzanti(DisaAktarmaBicimi bicim, string uzanti)
    {
        Assert.Equal(uzanti, UyeListesiDisaAktarim.Uzanti(bicim));
    }
}
