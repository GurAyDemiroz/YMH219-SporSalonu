using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Testler;

/// <summary>
/// Veritabanı isteyen testler için geçici SQLite dosyası (test klasöründe testler.db).
/// Her test koşusunun başında silinip göçlerle yeniden kurulur; uygulamanın sporsalonu.db'sine dokunulmaz.
/// </summary>
internal static class TestVeritabani
{
    private static bool hazir;
    private static int sayac;

    /// <summary>Dosyayı ilk çağrıda sıfırdan kurar; oturuma yönetici açar.</summary>
    public static void Hazirla()
    {
        Oturum.Kullanici = new Kullanici
        {
            Id = -1,
            AdSoyad = "Test Yönetici",
            Rol = KullaniciRolu.Yonetici,
        };
        if (hazir)
            return;

        string yol = Ayarlar.VeritabaniYolu;
        if (Path.GetFileName(yol) != "testler.db")
            throw new InvalidOperationException($"Testler yalnız testler.db'ye yazar, yol: {yol}");
        foreach (string ek in new[] { "", "-wal", "-shm" })
            File.Delete(yol + ek);
        using SporSalonuContext db = new SporSalonuContext();
        db.Database.Migrate();
        hazir = true;
    }

    /// <summary>
    /// Yeni bir üye ve ona bugünden <paramref name="basGun"/> gün önce başlamış, <paramref name="bitGun"/> gün
    /// sonra bitecek bir üyelik ekler. Her çağrıda üye numarası ve telefon farklıdır, testler birbirini etkilemez.
    /// </summary>
    public static Uyelik UyelikEkle(
        int basGun = 10,
        int bitGun = 20,
        int? girisHakki = null,
        int dondurmaHakki = 30
    )
    {
        Hazirla();
        using SporSalonuContext db = new SporSalonuContext();
        Paket paket = new Paket
        {
            Ad = "Test Paketi",
            SureGun = basGun + bitGun + 1,
            Fiyat = 1000,
            GirisHakki = girisHakki,
            DondurmaHakkiGun = dondurmaHakki,
        };
        Uye uye = new Uye
        {
            Ad = "Test",
            Soyad = "Üye",
            Telefon = $"0555 000 {++sayac / 100:00} {sayac % 100:00}",
            UyeNo = $"TS-{sayac:0000}",
            DogumTarihi = new DateTime(2000, 1, 1),
        };
        Uyelik uyelik = new Uyelik
        {
            Uye = uye,
            Paket = paket,
            Baslangic = DateTime.Today.AddDays(-basGun),
            Bitis = DateTime.Today.AddDays(bitGun),
            KalanGiris = girisHakki,
            Durum = UyelikDurumu.Aktif,
            Fiyat = paket.Fiyat,
        };
        db.Uyelikler.Add(uyelik);
        db.SaveChanges();
        return uyelik;
    }

    /// <summary>Üyeliği veritabanından yeniden okur (servisin yaptığı değişikliği görmek için).</summary>
    public static Uyelik Oku(int uyelikId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        return db
            .Uyelikler.AsNoTracking()
            .Include(u => u.Uye)
            .Include(u => u.Dondurmalar)
            .First(u => u.Id == uyelikId);
    }
}
