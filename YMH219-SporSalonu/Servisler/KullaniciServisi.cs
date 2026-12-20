using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Servisler;

/// <summary>PIN denemesinin sonucu; başarısızsa ekranda gösterilecek açıklama da gelir.</summary>
public record PinSonucu(bool Basarili, string Mesaj);

/// <summary>
/// Giriş ekranının veritabanı işleri: aktif kullanıcılar, PIN denemesi ve ilk PIN'in belirlenmesi.
/// </summary>
/// <remarks>
/// Art arda <see cref="YANLIS_SINIRI"/> yanlış denemede kullanıcı <see cref="BEKLEME_SANIYE"/> saniye bekletilir;
/// sayaç kalıcıdır (program kapatılıp açılınca sıfırlanmaz).
/// </remarks>
public static class KullaniciServisi
{
    public const int YANLIS_SINIRI = 4;
    public const int BEKLEME_SANIYE = 30;

    /// <summary>Giriş ekranındaki kartlar: aktif kullanıcılar, kayıt sırasıyla (ilk yönetici başta).</summary>
    public static List<Kullanici> Aktifler()
    {
        using SporSalonuContext db = new SporSalonuContext();
        return db.Kullanicilar.Where(k => k.Aktif).OrderBy(k => k.Id).ToList();
    }

    /// <summary>Bekletme sürüyorsa kalan saniye, sürmüyorsa 0.</summary>
    public static int KalanBekleme(Kullanici kullanici)
    {
        if (kullanici.BeklemeBitis == null)
            return 0;
        double kalan = (kullanici.BeklemeBitis.Value - DateTime.Now).TotalSeconds;
        return kalan > 0 ? (int)Math.Ceiling(kalan) : 0;
    }

    /// <summary>
    /// PIN'i dener. Doğruysa yanlış sayacı sıfırlanır; yanlışsa sayaç artar, sınıra gelince bekletme başlar.
    /// </summary>
    public static PinSonucu PinDene(int kullaniciId, string pin)
    {
        using SporSalonuContext db = new SporSalonuContext();
        Kullanici? k = db.Kullanicilar.Find(kullaniciId);
        if (k == null || !k.Aktif)
            return new PinSonucu(false, "Kullanıcı bulunamadı.");
        if (k.PinOzeti == null || k.PinTuzu == null)
            return new PinSonucu(false, "Bu kullanıcının PIN'i henüz belirlenmedi.");

        int kalan = KalanBekleme(k);
        if (kalan > 0)
            return new PinSonucu(false, $"Çok fazla yanlış deneme. {kalan} sn bekleyin.");

        if (PinKoruyucu.Dogrula(pin, k.PinOzeti, k.PinTuzu))
        {
            k.YanlisDeneme = 0;
            k.BeklemeBitis = null;
            db.SaveChanges();
            return new PinSonucu(true, "");
        }

        k.YanlisDeneme++;
        string mesaj;
        if (k.YanlisDeneme >= YANLIS_SINIRI)
        {
            k.YanlisDeneme = 0;
            k.BeklemeBitis = DateTime.Now.AddSeconds(BEKLEME_SANIYE);
            mesaj = $"{YANLIS_SINIRI} kez yanlış girildi. {BEKLEME_SANIYE} sn bekleyin.";
        }
        else
        {
            mesaj = $"Yanlış PIN. {YANLIS_SINIRI - k.YanlisDeneme} deneme hakkınız kaldı.";
        }
        db.SaveChanges();
        return new PinSonucu(false, mesaj);
    }

    /// <summary>
    /// PIN'i boş kullanıcının ilk PIN'ini kaydeder. PIN'i zaten olan kullanıcıda bir şey yapmaz
    /// (PIN'i sıfırlamak yöneticinin işidir).
    /// </summary>
    public static PinSonucu PinBelirle(int kullaniciId, string pin)
    {
        if (!PinKoruyucu.BicimiDogru(pin))
            return new PinSonucu(false, $"PIN {PinKoruyucu.HANE} rakam olmalı.");
        using SporSalonuContext db = new SporSalonuContext();
        Kullanici? k = db.Kullanicilar.Find(kullaniciId);
        if (k == null || !k.Aktif)
            return new PinSonucu(false, "Kullanıcı bulunamadı.");
        if (k.PinVar)
            return new PinSonucu(false, "Bu kullanıcının PIN'i zaten var.");

        (k.PinOzeti, k.PinTuzu) = PinKoruyucu.Ozetle(pin);
        k.YanlisDeneme = 0;
        k.BeklemeBitis = null;
        db.SaveChanges();
        return new PinSonucu(true, "");
    }
}
