using System.Globalization;
using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Paket ekranının veritabanı işleri: listeleme, kaydetme, satıştan kaldırma.
/// </summary>
/// <remarks>
/// Her metot kendi kısa ömürlü bağlamını (DbContext) açar ve kapatır; ekranlar veritabanını doğrudan görmez.
/// </remarks>
public class PaketServisi
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    /// <summary>
    /// Bütün paketlerin kartlarını döndürür: önce satıştakiler, her grupta süreye sonra fiyata göre.
    /// </summary>
    public List<PaketKarti> KartlariGetir()
    {
        return KartlariOlustur(null);
    }

    /// <summary>
    /// Tek bir paketin kartını yeniden hesaplar; düzenlemeden sonra yalnız o kartı yenilemek için.
    /// </summary>
    public PaketKarti? KartGetir(int paketId)
    {
        return KartlariOlustur(paketId).FirstOrDefault();
    }

    /// <summary>
    /// Satış formundaki paket listesi: yalnız satıştaki paketler, süreye sonra fiyata göre.
    /// </summary>
    public List<Paket> SatistakiPaketler()
    {
        using SporSalonuContext db = new SporSalonuContext();
        // SQLite decimal sütununa göre sıralayamadığı için sıralama bellekte yapılır.
        return db
            .Paketler.AsNoTracking()
            .Where(p => p.Aktif)
            .AsEnumerable()
            .OrderBy(p => p.SureGun)
            .ThenBy(p => p.Fiyat)
            .ToList();
    }

    /// <summary>
    /// Kartları üretir. <paramref name="paketId"/> verilirse yalnız o paketinkini.
    /// </summary>
    private static List<PaketKarti> KartlariOlustur(int? paketId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        IQueryable<Paket> sorgu = db.Paketler.AsNoTracking();
        if (paketId != null)
            sorgu = sorgu.Where(p => p.Id == paketId);

        // Satış sayıları veritabanında sayılır; üyelikler belleğe okunmaz.
        var paketler = sorgu
            .Select(p => new
            {
                Paket = p,
                Suren = p.Uyelikler.Count(x =>
                    x.Durum == UyelikDurumu.Aktif || x.Durum == UyelikDurumu.Donduruldu
                ),
                Toplam = p.Uyelikler.Count(x => x.Durum != UyelikDurumu.IptalEdildi),
            })
            .ToList();

        // SQLite decimal sütununa göre sıralayamadığı için sıralama bellekte yapılır.
        return paketler
            .OrderByDescending(x => x.Paket.Aktif)
            .ThenBy(x => x.Paket.SureGun)
            .ThenBy(x => x.Paket.Fiyat)
            .Select(x => new PaketKarti
            {
                Id = x.Paket.Id,
                Ad = x.Paket.Ad,
                Ozellikler = OzellikMetni(x.Paket),
                FiyatMetni = x.Paket.Fiyat.ToString("N0", turkce) + " ₺",
                GunlukMetni =
                    x.Paket.SureGun > 0
                        ? (x.Paket.Fiyat / x.Paket.SureGun).ToString("N0", turkce) + " ₺ / gün"
                        : "",
                SatisBilgisi = $"{x.Suren} süren üyelik · {x.Toplam} satış",
                SurenUyelik = x.Suren,
                Aktif = x.Paket.Aktif,
            })
            .ToList();
    }

    /// <summary>
    /// Düzenleme formu için paketi veritabanından okur.
    /// </summary>
    public Paket? Getir(int paketId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        return db.Paketler.AsNoTracking().FirstOrDefault(p => p.Id == paketId);
    }

    /// <summary>
    /// Yeni paketi ekler ya da var olanı günceller.
    /// </summary>
    /// <remarks>
    /// Önce PaketDogrulayici kuralları, sonra aynı adda başka bir paket olup olmadığı denetlenir.
    /// Fiyat değişikliği satılmış üyelikleri etkilemez: her üyelik satış anındaki fiyatı kendi Fiyat sütununda saklar.
    /// </remarks>
    /// <returns>Hatalı alan → mesaj. Boşsa kayıt yapılmıştır ve <paramref name="paket"/>.Id doludur.</returns>
    public Dictionary<string, string> Kaydet(Paket paket)
    {
        Yetki.Denetle(Yetki.PaketDuzenleyebilir, "Paket değiştirmek");
        paket.Ad = paket.Ad.Trim();
        Dictionary<string, string> hatalar = PaketDogrulayici.Dogrula(paket);
        if (hatalar.Count > 0)
            return hatalar;

        using SporSalonuContext db = new SporSalonuContext();
        // Büyük-küçük harf farkı gözetmeden karşılaştırmak için adlar bellekte Türkçe kurallarla küçültülür.
        string arananAd = paket.Ad.ToLower(turkce);
        bool ayniAd = db
            .Paketler.AsNoTracking()
            .Where(p => p.Id != paket.Id)
            .Select(p => p.Ad)
            .AsEnumerable()
            .Any(ad => ad.ToLower(turkce) == arananAd);
        if (ayniAd)
        {
            hatalar[nameof(Paket.Ad)] = "Bu adda bir paket zaten var.";
            return hatalar;
        }

        if (paket.Id == 0)
            db.Paketler.Add(paket);
        else
            db.Paketler.Update(paket);
        db.SaveChanges();
        return hatalar;
    }

    /// <summary>
    /// Paketi satıştan kaldırır ya da yeniden satışa alır.
    /// </summary>
    /// <remarks>
    /// Paket silinmez: eski üyelikler ve raporlar ona bağlıdır. Satış dışı paket yeni satışta seçilemez,
    /// süren üyelikler ise bitişlerine kadar geçerli kalır.
    /// </remarks>
    public void AktifligiDegistir(int paketId, bool aktif)
    {
        Yetki.Denetle(Yetki.PaketDuzenleyebilir, "Paketi satıştan kaldırmak");
        using SporSalonuContext db = new SporSalonuContext();
        Paket? paket = db.Paketler.Find(paketId);
        if (paket == null)
            return;
        paket.Aktif = aktif;
        db.SaveChanges();
    }

    /// <summary>
    /// Paketin haklarını tek satırlık metne çevirir; sıfır olan haklar yazılmaz.
    /// </summary>
    public static string OzellikMetni(Paket p)
    {
        List<string> parcalar = new List<string> { $"{p.SureGun} gün" };
        parcalar.Add(p.GirisHakki == null ? "sınırsız giriş" : $"{p.GirisHakki} giriş");
        if (p.PtSeansSayisi > 0)
            parcalar.Add($"{p.PtSeansSayisi} PT seansı");
        if (p.DondurmaHakkiGun > 0)
            parcalar.Add($"{p.DondurmaHakkiGun} gün dondurma");
        return string.Join(" · ", parcalar);
    }
}
