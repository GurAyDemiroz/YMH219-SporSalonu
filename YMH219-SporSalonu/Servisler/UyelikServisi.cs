using System.Globalization;
using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Üyelik ekranının veritabanı işleri: listeleme, satış, yenileme.
/// </summary>
/// <remarks>
/// Her metot kendi kısa ömürlü bağlamını (DbContext) açar ve kapatır; ekranlar veritabanını doğrudan görmez.
/// </remarks>
public class UyelikServisi
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    /// <summary>
    /// Bütün üyeliklerin kartlarını döndürür: önce sürenler, her grupta bitişi en yakın olan önce.
    /// </summary>
    public List<UyelikKarti> KartlariGetir()
    {
        return KartlariOlustur(null);
    }

    /// <summary>
    /// Tek bir üyeliğin kartını yeniden hesaplar; satıştan sonra yalnız o kartı yenilemek için.
    /// </summary>
    public UyelikKarti? KartGetir(int uyelikId)
    {
        return KartlariOlustur(uyelikId).FirstOrDefault();
    }

    /// <summary>
    /// Kartları üretir. <paramref name="uyelikId"/> verilirse yalnız o üyeliğinkini.
    /// </summary>
    private static List<UyelikKarti> KartlariOlustur(int? uyelikId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        IQueryable<Uyelik> sorgu = db.Uyelikler.AsNoTracking();
        if (uyelikId != null)
            sorgu = sorgu.Where(u => u.Id == uyelikId);

        // Yalnız kartta gereken sütunlar okunur; üye ve paket varlıkları bütünüyle belleğe alınmaz.
        var satirlar = sorgu
            .Select(u => new
            {
                u.Id,
                u.Uye.Ad,
                u.Uye.Soyad,
                u.Uye.UyeNo,
                PaketAdi = u.Paket.Ad,
                u.OncekiUyelikId,
                u.Baslangic,
                u.Bitis,
                u.KalanGiris,
                u.KalanPtSeans,
                u.Durum,
                u.Fiyat,
            })
            .ToList();

        DateTime bugun = DateTime.Today;
        return satirlar
            .OrderByDescending(s => SuruyorMu(s.Durum))
            .ThenBy(s => s.Bitis)
            .Select(s => new UyelikKarti
            {
                Id = s.Id,
                UyeMetni = $"{s.Ad} {s.Soyad} · {s.UyeNo}",
                PaketMetni = s.OncekiUyelikId == null ? s.PaketAdi : s.PaketAdi + " · yenileme",
                TarihMetni =
                    s.Baslangic.ToString("dd.MM.yyyy", turkce)
                    + " – "
                    + s.Bitis.ToString("dd.MM.yyyy", turkce),
                KalanMetni = KalanMetni(
                    s.Durum,
                    s.Baslangic,
                    s.Bitis,
                    s.KalanGiris,
                    s.KalanPtSeans,
                    bugun
                ),
                FiyatMetni = s.Fiyat.ToString("N0", turkce) + " ₺",
                Durum = DurumAdi(s.Durum),
                DurumSinifi = DurumSinifi(s.Durum),
                Suruyor = SuruyorMu(s.Durum),
            })
            .ToList();
    }

    /// <summary>
    /// Bekleyen, aktif ya da dondurulmuş üyelik henüz sona ermemiştir.
    /// </summary>
    public static bool SuruyorMu(UyelikDurumu durum)
    {
        return durum == UyelikDurumu.Bekliyor
            || durum == UyelikDurumu.Aktif
            || durum == UyelikDurumu.Donduruldu;
    }

    /// <summary>
    /// Durumun ekranda görünen adı.
    /// </summary>
    public static string DurumAdi(UyelikDurumu durum)
    {
        return durum switch
        {
            UyelikDurumu.Bekliyor => "Bekliyor",
            UyelikDurumu.Aktif => "Aktif",
            UyelikDurumu.Donduruldu => "Donduruldu",
            UyelikDurumu.Bitti => "Bitti",
            _ => "İptal",
        };
    }

    /// <summary>
    /// Durum rozetinin rengi: aktif yeşil, bekleyen ve dondurulmuş mavi, iptal kırmızı, biten gri.
    /// </summary>
    public static string DurumSinifi(UyelikDurumu durum)
    {
        return durum switch
        {
            UyelikDurumu.Aktif => "rozet-yesil",
            UyelikDurumu.Bekliyor or UyelikDurumu.Donduruldu => "rozet-mavi",
            UyelikDurumu.IptalEdildi => "rozet-kirmizi",
            _ => "rozet-gri",
        };
    }

    /// <summary>
    /// Kalan gün ve hakları tek satırlık metne çevirir.
    /// </summary>
    private static string KalanMetni(
        UyelikDurumu durum,
        DateTime baslangic,
        DateTime bitis,
        int? kalanGiris,
        int kalanPt,
        DateTime bugun
    )
    {
        if (!SuruyorMu(durum))
            return "";
        List<string> parcalar = new List<string>();
        if (durum == UyelikDurumu.Bekliyor && baslangic.Date > bugun)
            parcalar.Add($"{(baslangic.Date - bugun).Days} gün sonra başlıyor");
        else
            parcalar.Add($"{Math.Max(0, (bitis.Date - bugun).Days)} gün kaldı");
        parcalar.Add(kalanGiris == null ? "sınırsız giriş" : $"{kalanGiris} giriş");
        if (kalanPt > 0)
            parcalar.Add($"{kalanPt} PT seansı");
        return string.Join(" · ", parcalar);
    }
}
