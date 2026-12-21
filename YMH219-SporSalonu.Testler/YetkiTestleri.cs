using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Testler;

/// <summary>
/// Rol kuralları (Yetki). Oturumdaki kullanıcı testte elle atanır.
/// </summary>
public class YetkiTestleri
{
    private static void OturumAc(KullaniciRolu rol) =>
        Oturum.Kullanici = new Kullanici { AdSoyad = "Test", Rol = rol };

    [Theory]
    [InlineData(KullaniciRolu.Yonetici, true)]
    [InlineData(KullaniciRolu.Resepsiyon, false)]
    [InlineData(KullaniciRolu.Antrenor, false)]
    public void AylikGeliriYalnizYoneticiGorur(KullaniciRolu rol, bool gorur)
    {
        OturumAc(rol);

        Assert.Equal(gorur, Yetki.GelirGorebilir);
    }

    [Fact]
    public void ResepsiyonOlcumVeProgramEkraniniAcamaz()
    {
        OturumAc(KullaniciRolu.Resepsiyon);

        Assert.False(Yetki.ModulAcabilir("olcumler"));
        Assert.False(Yetki.ModulAcabilir("programlar"));
        Assert.True(Yetki.ModulAcabilir("turnike"));
    }

    [Fact]
    public void YetkisizIslemHataVerir()
    {
        OturumAc(KullaniciRolu.Antrenor);

        Assert.Throws<UnauthorizedAccessException>(() =>
            Yetki.Denetle(Yetki.UyeIsleri, "Turnikeden giriş almak")
        );
    }
}
