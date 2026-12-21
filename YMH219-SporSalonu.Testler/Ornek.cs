using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Testler;

/// <summary>
/// Testlerde kullanılan küçük örnek nesneler. Tarihler sabit bir "bugün"e göre verilir;
/// testler bilgisayarın saatine bağlı değildir.
/// </summary>
internal static class Ornek
{
    /// <summary>Testlerin "bugün"ü: 15 Mart 2026.</summary>
    public static readonly DateTime Bugun = new DateTime(2026, 3, 15);

    public static Uye Uye(bool aktif = true) =>
        new Uye
        {
            Ad = "Deneme",
            Soyad = "Kaya",
            UyeNo = "SS-9999",
            Aktif = aktif,
        };

    public static Paket Paket(int? girisHakki = null, int dondurmaHakki = 20) =>
        new Paket
        {
            Ad = girisHakki == null ? "Aylık" : $"{girisHakki} Giriş Kartı",
            SureGun = 30,
            Fiyat = 1500,
            GirisHakki = girisHakki,
            DondurmaHakkiGun = dondurmaHakki,
        };

    /// <summary>Bugünden <paramref name="basGun"/> gün sonra başlayıp <paramref name="bitGun"/> gün sonra biten üyelik.</summary>
    public static Uyelik Uyelik(
        int basGun,
        int bitGun,
        UyelikDurumu durum = UyelikDurumu.Aktif,
        int? kalanGiris = null
    ) =>
        new Uyelik
        {
            Id = 1,
            Paket = Paket(kalanGiris == null ? null : 10),
            Baslangic = Bugun.AddDays(basGun),
            Bitis = Bugun.AddDays(bitGun),
            Durum = durum,
            KalanGiris = kalanGiris,
        };
}
