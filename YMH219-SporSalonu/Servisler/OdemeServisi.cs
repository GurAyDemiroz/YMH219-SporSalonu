using System.Globalization;
using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Ödeme ekranının veritabanı işleri: listeleme, tahsilat özeti, kalan borç.
/// </summary>
/// <remarks>
/// Her metot kendi kısa ömürlü bağlamını (DbContext) açar ve kapatır; ekranlar veritabanını doğrudan görmez.
/// SQLite decimal sütunlarda toplama ve sıralama yapamadığı için tutarlar belleğe okunup orada toplanır
/// (birkaç bin satır, maliyeti önemsiz).
/// </remarks>
public class OdemeServisi
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    /// <summary>
    /// Verilen tarihten bu yana yapılan ödeme ve iadelerin kartları; en yenisi önce.
    /// </summary>
    /// <param name="baslangic">Dönemin ilk günü; bütün kayıtlar için <see langword="null"/>.</param>
    public List<OdemeKarti> KartlariGetir(DateTime? baslangic)
    {
        using SporSalonuContext db = new SporSalonuContext();
        IQueryable<Odeme> sorgu = db.Odemeler.AsNoTracking();
        if (baslangic != null)
            sorgu = sorgu.Where(o => o.Tarih >= baslangic);

        var satirlar = sorgu
            .OrderByDescending(o => o.Tarih)
            .Select(o => new
            {
                o.Id,
                o.Uyelik.Uye.Ad,
                o.Uyelik.Uye.Soyad,
                o.Uyelik.Uye.UyeNo,
                PaketAdi = o.Uyelik.Paket.Ad,
                o.Tutar,
                o.Tarih,
                o.Yontem,
                o.Tur,
                o.Aciklama,
            })
            .ToList();

        return satirlar
            .Select(s =>
            {
                bool iade = s.Tur == OdemeTuru.Iade;
                List<string> ayrinti = new List<string> { MakbuzNo(s.Id), s.PaketAdi };
                if (!string.IsNullOrWhiteSpace(s.Aciklama))
                    ayrinti.Add(s.Aciklama);
                return new OdemeKarti
                {
                    Id = s.Id,
                    Simge = iade ? "" : "",
                    UyeMetni = $"{s.Ad} {s.Soyad} · {s.UyeNo}",
                    AyrintiMetni = string.Join(" · ", ayrinti),
                    TarihMetni =
                        s.Tarih.ToString("dd.MM.yyyy HH:mm", turkce) + " · " + YontemAdi(s.Yontem),
                    Tutar = s.Tutar,
                    TutarMetni = (iade ? "−" : "+") + s.Tutar.ToString("N0", turkce) + " ₺",
                    Tur = iade ? "İade" : "Ödeme",
                    Iade = iade,
                };
            })
            .ToList();
    }

    /// <summary>
    /// Kartlardaki dönemin tahsilat özeti, örneğin "84 ödeme · 312.400 ₺ · 2 iade (−3.200 ₺)".
    /// </summary>
    public static string DonemOzeti(List<OdemeKarti> kartlar)
    {
        int iadeSayisi = kartlar.Count(k => k.Iade);
        decimal odenen = kartlar.Where(k => !k.Iade).Sum(k => k.Tutar);
        decimal iadeEdilen = kartlar.Where(k => k.Iade).Sum(k => k.Tutar);
        string ozet = $"{kartlar.Count - iadeSayisi} ödeme · {odenen.ToString("N0", turkce)} ₺";
        if (iadeSayisi > 0)
            ozet += $" · {iadeSayisi} iade (−{iadeEdilen.ToString("N0", turkce)} ₺)";
        return ozet;
    }

    /// <summary>
    /// İptal edilmemiş üyeliklerdeki toplam açık borç: satış fiyatından net ödeneni (ödeme − iade) düşülür.
    /// </summary>
    /// <returns>Borçlu üyelik sayısı ve toplam borç.</returns>
    public (int Sayi, decimal Tutar) AcikBorc()
    {
        Dictionary<int, decimal> borclar = Borclar(null);
        List<decimal> acik = borclar.Values.Where(b => b > 0).ToList();
        return (acik.Count, acik.Sum());
    }

    /// <summary>
    /// Üyelik → kalan borç. <paramref name="uyelikId"/> verilirse yalnız o üyeliğinki.
    /// </summary>
    public static Dictionary<int, decimal> Borclar(int? uyelikId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        var uyelikler = db
            .Uyelikler.AsNoTracking()
            .Where(u => u.Durum != UyelikDurumu.IptalEdildi)
            .Where(u => uyelikId == null || u.Id == uyelikId)
            .Select(u => new { u.Id, u.Fiyat })
            .ToList();
        var odemeler = db
            .Odemeler.AsNoTracking()
            .Where(o => uyelikId == null || o.UyelikId == uyelikId)
            .Select(o => new
            {
                o.UyelikId,
                o.Tutar,
                o.Tur,
            })
            .ToList();

        // Net ödenen: ödemeler artı, iadeler eksi.
        Dictionary<int, decimal> odenen = odemeler
            .GroupBy(o => o.UyelikId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(o => o.Tur == OdemeTuru.Iade ? -o.Tutar : o.Tutar)
            );
        return uyelikler.ToDictionary(u => u.Id, u => u.Fiyat - odenen.GetValueOrDefault(u.Id));
    }

    /// <summary>
    /// Ödeme formundaki liste: iptal edilmemiş, borcu kalan üyelikler; üye adına göre sıralı.
    /// </summary>
    public List<BorcluUyelik> BorcluUyelikler()
    {
        Dictionary<int, decimal> borclar = Borclar(null);
        List<int> borclu = borclar.Where(b => b.Value > 0).Select(b => b.Key).ToList();

        using SporSalonuContext db = new SporSalonuContext();
        return db
            .Uyelikler.AsNoTracking()
            .Where(u => borclu.Contains(u.Id))
            .Select(u => new
            {
                u.Id,
                u.Uye.Ad,
                u.Uye.Soyad,
                u.Uye.UyeNo,
                PaketAdi = u.Paket.Ad,
            })
            .ToList()
            .OrderBy(u => u.Ad, StringComparer.Create(turkce, false))
            .ThenBy(u => u.Soyad, StringComparer.Create(turkce, false))
            .Select(u => new BorcluUyelik(
                u.Id,
                $"{u.Ad} {u.Soyad} · {u.UyeNo} · {u.PaketAdi} · kalan {borclar[u.Id].ToString("N0", turkce)} ₺",
                borclar[u.Id]
            ))
            .ToList();
    }

    /// <summary>
    /// Ödeme alır: tutar üyeliğin kalan borcunu geçemez.
    /// </summary>
    /// <param name="odeme">Formdan gelen üyelik, tutar, yöntem ve açıklama; tarih ve tür burada doldurulur.</param>
    /// <returns>Hatalı alanın adı → hata mesajı. Boşsa ödeme kaydedilmiştir.</returns>
    /// <remarks>
    /// Kalan borç formun açıldığı andan değil kayıt anından hesaplanır; aynı üyeliğe iki pencereden ödeme alınsa bile borç aşılmaz.
    /// </remarks>
    public Dictionary<string, string> OdemeAl(Odeme odeme)
    {
        Yetki.Denetle(Yetki.UyeIsleri, "Ödeme almak");
        odeme.Aciklama = string.IsNullOrWhiteSpace(odeme.Aciklama) ? null : odeme.Aciklama.Trim();
        decimal? kalan =
            odeme.UyelikId > 0 && Borclar(odeme.UyelikId).TryGetValue(odeme.UyelikId, out decimal b)
                ? b
                : null;
        Dictionary<string, string> hatalar = OdemeDogrulayici.Dogrula(odeme, kalan);
        if (hatalar.Count > 0)
            return hatalar;

        odeme.Tur = OdemeTuru.Odeme;
        odeme.Tarih = DateTime.Now;
        using SporSalonuContext db = new SporSalonuContext();
        db.Odemeler.Add(odeme);
        db.SaveChanges();
        return hatalar;
    }

    /// <summary>
    /// Bir ödemenin makbuzuna yazılacak bilgileri toplar.
    /// </summary>
    /// <returns>Ödeme bulunamazsa <see langword="null"/>.</returns>
    /// <remarks>
    /// Kalan borç bugünkü değil, o ödemeden hemen sonraki değerdir: üyelikteki ödemelerden bu ödemeye kadar
    /// olanlar (tarih, eşitse kayıt numarası sırasıyla) düşülür. Böylece eski bir makbuz yeniden basıldığında
    /// da ilk basıldığı günkü rakamı gösterir.
    /// </remarks>
    public MakbuzBilgisi? MakbuzBilgisiGetir(int odemeId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        var o = db
            .Odemeler.AsNoTracking()
            .Where(o => o.Id == odemeId)
            .Select(o => new
            {
                o.Id,
                o.UyelikId,
                o.Tutar,
                o.Tarih,
                o.Yontem,
                o.Tur,
                o.Aciklama,
                o.Uyelik.Uye.Ad,
                o.Uyelik.Uye.Soyad,
                o.Uyelik.Uye.UyeNo,
                PaketAdi = o.Uyelik.Paket.Ad,
                o.Uyelik.Baslangic,
                o.Uyelik.Bitis,
                o.Uyelik.Fiyat,
            })
            .FirstOrDefault();
        if (o == null)
            return null;

        var oncekiler = db
            .Odemeler.AsNoTracking()
            .Where(x => x.UyelikId == o.UyelikId)
            .Select(x => new
            {
                x.Id,
                x.Tarih,
                x.Tutar,
                x.Tur,
            })
            .ToList()
            .Where(x => x.Tarih < o.Tarih || (x.Tarih == o.Tarih && x.Id <= o.Id));
        decimal odenen = oncekiler.Sum(x => x.Tur == OdemeTuru.Iade ? -x.Tutar : x.Tutar);

        return new MakbuzBilgisi(
            MakbuzNo(o.Id),
            o.Tarih,
            $"{o.Ad} {o.Soyad}",
            o.UyeNo,
            o.PaketAdi,
            o.Baslangic.ToString("dd.MM.yyyy", turkce)
                + " – "
                + o.Bitis.ToString("dd.MM.yyyy", turkce),
            o.Fiyat,
            o.Tutar,
            o.Tur == OdemeTuru.Iade,
            YontemAdi(o.Yontem),
            o.Aciklama,
            Math.Max(0, o.Fiyat - odenen)
        );
    }

    /// <summary>
    /// Makbuz numarası ödemenin kayıt numarasından üretilir, örneğin 123 → "M-000123".
    /// </summary>
    public static string MakbuzNo(int odemeId)
    {
        return "M-" + odemeId.ToString("D6", turkce);
    }

    /// <summary>
    /// Ödeme yönteminin ekranda görünen adı.
    /// </summary>
    public static string YontemAdi(OdemeYontemi yontem)
    {
        return yontem switch
        {
            OdemeYontemi.Nakit => "Nakit",
            OdemeYontemi.Kart => "Kart",
            _ => "Havale",
        };
    }
}
