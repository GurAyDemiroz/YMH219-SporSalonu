using System.Globalization;
using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Arayuz;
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
    /// Önceki üyelik bitişinden en çok bu kadar gün sonra başlayan satış yenileme sayılır; daha geç gelen üye yeniden kayıttır.
    /// </summary>
    public const int YenilemeAraligiGun = 30;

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
    /// Satış formundaki üye listesi: yalnız aktif üyeler, ada göre sıralı.
    /// </summary>
    public List<Uye> SatilabilirUyeler()
    {
        using SporSalonuContext db = new SporSalonuContext();
        return db
            .Uyeler.AsNoTracking()
            .Where(u => u.Aktif)
            .OrderBy(u => u.Ad)
            .ThenBy(u => u.Soyad)
            .ToList();
    }

    /// <summary>
    /// Tek bir üyeliği okur; yenileme penceresini doldurmak için.
    /// </summary>
    public Uyelik? Getir(int uyelikId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        return db
            .Uyelikler.AsNoTracking()
            .Include(u => u.Uye)
            .FirstOrDefault(u => u.Id == uyelikId);
    }

    /// <summary>
    /// Yeni üyeliği satar: fiyat ve haklar paketten kopyalanır, bitiş süreden hesaplanır.
    /// </summary>
    /// <param name="uyelik">Formdan gelen üye, paket ve başlangıç; öbür alanlar burada doldurulur.</param>
    /// <returns>Hatalı alanın adı → hata mesajı. Boşsa üyelik kaydedilmiştir.</returns>
    /// <remarks>
    /// Fiyat satış anındaki paket fiyatıdır; paketin fiyatı sonradan değişse de bu üyelik etkilenmez.
    /// Başlangıç gelecekteyse üyelik "Bekliyor" durumunda başlar.
    /// Üyenin son üyeliği en çok <see cref="YenilemeAraligiGun"/> gün önce bittiyse (ya da hâlâ sürüyorsa)
    /// yeni üyelik onun yenilemesidir: OncekiUyelikId ona bağlanır. Yenilemeyecek tahmini bu zincirden öğrenir.
    /// </remarks>
    public Dictionary<string, string> Sat(Uyelik uyelik)
    {
        Yetki.Denetle(Yetki.UyeIsleri, "Üyelik satmak");
        DateTime bugun = DateTime.Today;
        uyelik.Baslangic = uyelik.Baslangic.Date;
        Dictionary<string, string> hatalar = UyelikDogrulayici.Dogrula(uyelik, bugun);
        if (hatalar.Count > 0)
            return hatalar;

        using SporSalonuContext db = new SporSalonuContext();
        Uye? uye = db.Uyeler.AsNoTracking().FirstOrDefault(u => u.Id == uyelik.UyeId);
        if (uye == null || !uye.Aktif)
            hatalar[nameof(Uyelik.UyeId)] = "Bu üye pasif; önce üye listesinden aktif yapın.";

        Paket? paket = db.Paketler.AsNoTracking().FirstOrDefault(p => p.Id == uyelik.PaketId);
        if (paket == null || !paket.Aktif)
            hatalar[nameof(Uyelik.PaketId)] = "Bu paket satışta değil.";
        if (hatalar.Count > 0 || paket == null)
            return hatalar;

        // Aynı üyenin süren bir üyeliği yeni başlangıçtan sonra bitiyorsa iki üyelik üst üste biner.
        DateTime? cakisanBitis = db
            .Uyelikler.AsNoTracking()
            .Where(u =>
                u.UyeId == uyelik.UyeId
                && u.Bitis >= uyelik.Baslangic
                && (
                    u.Durum == UyelikDurumu.Bekliyor
                    || u.Durum == UyelikDurumu.Aktif
                    || u.Durum == UyelikDurumu.Donduruldu
                )
            )
            .OrderByDescending(u => u.Bitis)
            .Select(u => (DateTime?)u.Bitis)
            .FirstOrDefault();
        if (cakisanBitis != null)
        {
            hatalar[nameof(Uyelik.Baslangic)] =
                $"Üyenin {cakisanBitis.Value.ToString("dd.MM.yyyy", turkce)} tarihine kadar süren üyeliği var; "
                + "başlangıç bu tarihten sonra olmalı.";
            return hatalar;
        }

        uyelik.Bitis = uyelik.Baslangic.AddDays(paket.SureGun - 1);
        uyelik.Fiyat = paket.Fiyat;
        uyelik.KalanGiris = paket.GirisHakki;
        uyelik.KalanPtSeans = paket.PtSeansSayisi;
        uyelik.Durum = uyelik.Baslangic > bugun ? UyelikDurumu.Bekliyor : UyelikDurumu.Aktif;
        uyelik.SatisTarihi = DateTime.Now;
        uyelik.OncekiUyelikId = OncekiUyelikiBul(db, uyelik.UyeId, uyelik.Baslangic);

        db.Uyelikler.Add(uyelik);
        db.SaveChanges();
        return hatalar;
    }

    /// <summary>
    /// Yeni üyeliğin yenilediği üyeliği bulur: üyenin iptal edilmemiş en son üyeliği, yakın zamanda bittiyse.
    /// </summary>
    /// <returns>Önceki üyeliğin Id'si; ilk üyelikte ya da uzun aradan sonra dönüşte <see langword="null"/>.</returns>
    private static int? OncekiUyelikiBul(SporSalonuContext db, int uyeId, DateTime baslangic)
    {
        var son = db
            .Uyelikler.AsNoTracking()
            .Where(u => u.UyeId == uyeId && u.Durum != UyelikDurumu.IptalEdildi)
            .OrderByDescending(u => u.Bitis)
            .Select(u => new { u.Id, u.Bitis })
            .FirstOrDefault();
        if (son == null || son.Bitis < baslangic.AddDays(-YenilemeAraligiGun))
            return null;
        return son.Id;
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
                // İptal edilmemiş bir devamı varsa bu üyelik yenilenmiştir; ilişkili alt sorgu tek SQL'de çalışır.
                Yenilendi = db.Uyelikler.Any(x =>
                    x.OncekiUyelikId == u.Id && x.Durum != UyelikDurumu.IptalEdildi
                ),
                DondurmaHakki = u.Paket.DondurmaHakkiGun,
                Dondurmalar = u
                    .Dondurmalar.Select(d => new
                    {
                        d.Id,
                        d.Baslangic,
                        d.Bitis,
                    })
                    .ToList(),
            })
            .ToList();

        DateTime bugun = DateTime.Today;
        return satirlar
            .OrderByDescending(s => SuruyorMu(s.Durum))
            .ThenBy(s => s.Bitis)
            .Select(s =>
            {
                // Açık dondurma: bugün süren ya da ileride başlayacak olan (DondurmaServisi ile aynı tanım).
                var acik = s
                    .Dondurmalar.Where(d => d.Bitis.Date >= bugun)
                    .OrderBy(d => d.Baslangic)
                    .FirstOrDefault();
                int kalanHak =
                    s.DondurmaHakki
                    - s.Dondurmalar.Sum(d => (d.Bitis.Date - d.Baslangic.Date).Days + 1);
                bool suruyor = SuruyorMu(s.Durum) && s.Bitis.Date >= bugun;
                return new UyelikKarti
                {
                    Id = s.Id,
                    UyeMetni = $"{s.Ad} {s.Soyad} · {s.UyeNo}",
                    PaketMetni = s.OncekiUyelikId == null ? s.PaketAdi : s.PaketAdi + " · yenileme",
                    TarihMetni =
                        s.Baslangic.ToString("dd.MM.yyyy", turkce)
                        + " – "
                        + s.Bitis.ToString("dd.MM.yyyy", turkce),
                    KalanMetni =
                        KalanMetni(
                            s.Durum,
                            s.Baslangic,
                            s.Bitis,
                            s.KalanGiris,
                            s.KalanPtSeans,
                            bugun
                        )
                        + (
                            SuruyorMu(s.Durum)
                                ? DondurmaMetni(
                                    s.DondurmaHakki,
                                    kalanHak,
                                    acik?.Baslangic,
                                    acik?.Bitis,
                                    bugun
                                )
                                : ""
                        ),
                    FiyatMetni = s.Fiyat.ToString("N0", turkce) + " ₺",
                    Durum = DurumAdi(s.Durum),
                    DurumSinifi = DurumSinifi(s.Durum),
                    Suruyor = SuruyorMu(s.Durum),
                    Yenilenebilir = !s.Yenilendi && s.Durum != UyelikDurumu.IptalEdildi,
                    Dondurulabilir = suruyor && kalanHak > 0 && acik == null,
                    AcikDondurmaId = acik?.Id,
                };
            })
            .ToList();
    }

    /// <summary>
    /// Süren üyeliklerin durumunu bugünün tarihine göre düzeltir; uygulama açılırken bir kez çağrılır.
    /// </summary>
    /// <returns>Durumu değişen üyelik sayısı.</returns>
    /// <remarks>
    /// Durum alanı gün geçtikçe kendiliğinden değişmez: ileri tarihli dondurma başlayınca "Donduruldu",
    /// dondurma bitince yeniden "Aktif", başlangıç günü gelen "Bekliyor" üyelik "Aktif", bitişi geçen üyelik "Bitti" olur.
    /// İptal edilmiş ve bitmiş üyeliklere dokunulmaz. Turnike kararı yine tarihlere bakar; bu yalnız listelerdeki
    /// durum yazısının ve sayaçların doğru kalması için.
    /// </remarks>
    public static int DurumlariEsitle(SporSalonuContext db, DateTime bugun)
    {
        List<Uyelik> surenler = db
            .Uyelikler.Include(u => u.Dondurmalar)
            .Where(u =>
                u.Durum == UyelikDurumu.Bekliyor
                || u.Durum == UyelikDurumu.Aktif
                || u.Durum == UyelikDurumu.Donduruldu
            )
            .ToList();

        int degisen = 0;
        foreach (Uyelik uyelik in surenler)
        {
            UyelikDurumu yeni;
            if (uyelik.Bitis.Date < bugun)
                yeni = UyelikDurumu.Bitti;
            else if (uyelik.Baslangic.Date > bugun)
                yeni = UyelikDurumu.Bekliyor;
            else if (
                uyelik.Dondurmalar.Any(d => d.Baslangic.Date <= bugun && bugun <= d.Bitis.Date)
            )
                yeni = UyelikDurumu.Donduruldu;
            else
                yeni = UyelikDurumu.Aktif;

            if (yeni == uyelik.Durum)
                continue;
            uyelik.Durum = yeni;
            degisen++;
        }
        if (degisen > 0)
            db.SaveChanges();
        return degisen;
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

    /// <summary>
    /// Kalan metninin sonuna eklenen dondurma bilgisi: açık dondurma varsa tarihi, yoksa kalan hak.
    /// </summary>
    /// <returns>Paket dondurma hakkı vermiyorsa ve açık dondurma yoksa boş; değilse " · " ile başlar.</returns>
    private static string DondurmaMetni(
        int toplamHak,
        int kalanHak,
        DateTime? acikBaslangic,
        DateTime? acikBitis,
        DateTime bugun
    )
    {
        if (acikBaslangic != null && acikBitis != null)
            return acikBaslangic.Value.Date > bugun
                ? $" · dondurma başlangıcı {acikBaslangic.Value.ToString("dd.MM", turkce)}"
                : $" · dondurulmuş, son gün {acikBitis.Value.ToString("dd.MM", turkce)}";
        if (toplamHak == 0)
            return "";
        return $" · dondurma hakkı {Math.Max(0, kalanHak)} gün";
    }
}
