using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Testler;

/// <summary>
/// Veritabanına yazan servisler: turnike çıkışı, dondurma ve personel. Geçici testler.db kullanılır.
/// </summary>
public class ServisTestleri
{
    [Fact]
    public void AyniTelefonlaIkinciUyeKaydedilmez()
    {
        Uye kayitli = TestVeritabani.UyelikEkle().Uye;

        // Boşluksuz yazılsa da aynı numaradır.
        Dictionary<string, string> hatalar = new UyeServisi().Kaydet(
            YeniUye(kayitli.Telefon.Replace(" ", ""))
        );

        Assert.Contains(kayitli.UyeNo, hatalar[nameof(Uye.Telefon)]);
    }

    [Fact]
    public void PasifUyeninTelefonuylaDaYeniUyeKaydedilmez()
    {
        Uye kayitli = TestVeritabani.UyelikEkle().Uye;
        UyeServisi servis = new UyeServisi();
        servis.AktifligiDegistir(kayitli.Id, false);

        Dictionary<string, string> hatalar = servis.Kaydet(YeniUye(kayitli.Telefon));

        Assert.Contains("pasif", hatalar[nameof(Uye.Telefon)]);
    }

    [Fact]
    public void VeritabaniAyniTelefonuKabulEtmez()
    {
        Uye kayitli = TestVeritabani.UyelikEkle().Uye;
        using SporSalonuContext db = new SporSalonuContext();
        Uye ikinci = YeniUye(kayitli.Telefon);
        ikinci.UyeNo = "TS-TEKRAR";
        db.Uyeler.Add(ikinci);

        Assert.Throws<DbUpdateException>(() => db.SaveChanges());
    }

    private static Uye YeniUye(string telefon)
    {
        return new Uye
        {
            Ad = "Yeni",
            Soyad = "Üye",
            Telefon = telefon,
            DogumTarihi = new DateTime(2000, 1, 1),
        };
    }

    [Fact]
    public void IcerdekiUyeYenidenOkutuluncaCikisYaparGirisHakkiIkinciKezDusmez()
    {
        Uyelik kart = TestVeritabani.UyelikEkle(girisHakki: 10);
        GirisServisi turnike = new GirisServisi();

        TurnikeSonucu giris = turnike.GirisYap(kart.Uye.UyeNo);
        TurnikeSonucu cikis = turnike.GirisYap(kart.Uye.UyeNo);

        Assert.True(giris.Kabul);
        Assert.False(giris.Cikis);
        Assert.True(cikis.Cikis);
        Assert.Equal(9, TestVeritabani.Oku(kart.Id).KalanGiris);
    }

    [Fact]
    public void DondurulmusUyeDeIcerdeyseCikisYapabilir()
    {
        Uyelik uyelik = TestVeritabani.UyelikEkle();
        GirisServisi turnike = new GirisServisi();
        turnike.GirisYap(uyelik.Uye.UyeNo);
        using (SporSalonuContext db = new SporSalonuContext())
            db.Uyelikler.Where(u => u.Id == uyelik.Id)
                .ExecuteUpdate(s => s.SetProperty(u => u.Durum, UyelikDurumu.Donduruldu));

        TurnikeSonucu cikis = turnike.GirisYap(uyelik.Uye.UyeNo);

        Assert.True(cikis.Cikis);
    }

    [Fact]
    public void DondurmaBitisiUzatirErkenBitirmeGeriAlir()
    {
        Uyelik uyelik = TestVeritabani.UyelikEkle(bitGun: 20, dondurmaHakki: 30);
        DondurmaServisi servis = new DondurmaServisi();
        DateTime eskiBitis = DateTime.Today.AddDays(20);

        var hatalar = servis.Dondur(
            uyelik.Id,
            DateTime.Today,
            7,
            DondurmaNedeni.Seyahat,
            false,
            null
        );
        Uyelik donmus = TestVeritabani.Oku(uyelik.Id);

        Assert.Empty(hatalar);
        Assert.Equal(eskiBitis.AddDays(7), donmus.Bitis);
        Assert.Equal(UyelikDurumu.Donduruldu, donmus.Durum);
        Assert.Equal(23, servis.HakkiGetir(uyelik.Id)!.KalanGun);

        Assert.Null(servis.Bitir(donmus.Dondurmalar.Single().Id));
        Uyelik geri = TestVeritabani.Oku(uyelik.Id);

        Assert.Equal(eskiBitis, geri.Bitis);
        Assert.Equal(UyelikDurumu.Aktif, geri.Durum);
        Assert.Equal(30, servis.HakkiGetir(uyelik.Id)!.KalanGun);
    }

    [Fact]
    public void SonAktifYoneticiPasifeAlinamaz()
    {
        TestVeritabani.Hazirla();
        Kullanici yonetici = new Kullanici
        {
            AdSoyad = "Tek Yönetici",
            Rol = KullaniciRolu.Yonetici,
        };
        using (SporSalonuContext db = new SporSalonuContext())
        {
            db.Kullanicilar.Where(k => k.Rol == KullaniciRolu.Yonetici)
                .ExecuteUpdate(s => s.SetProperty(k => k.Aktif, false));
            db.Kullanicilar.Add(yonetici);
            db.SaveChanges();
        }

        string? hata = new PersonelServisi().AktifligiDegistir(
            new PersonelKarti { KullaniciId = yonetici.Id }
        );

        Assert.NotNull(hata);
        using SporSalonuContext kontrol = new SporSalonuContext();
        Assert.True(kontrol.Kullanicilar.Find(yonetici.Id)!.Aktif);
    }
}
