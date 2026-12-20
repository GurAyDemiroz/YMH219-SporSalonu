using System.Globalization;
using Microsoft.EntityFrameworkCore;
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
