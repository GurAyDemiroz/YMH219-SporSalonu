using System.Globalization;
using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Üye ekranlarının veritabanı işleri: listeleme, kaydetme, pasife alma.
/// </summary>
/// <remarks>
/// Her metot kendi kısa ömürlü bağlamını (DbContext) açar ve kapatır; ekranlar veritabanını doğrudan görmez.
/// </remarks>
public class UyeServisi
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    /// <summary>
    /// Bütün üyelerin kartlarını ada göre (Türkçe alfabe sırasıyla) döndürür.
    /// </summary>
    public List<UyeKarti> KartlariGetir()
    {
        return KartlariOlustur(null)
            .OrderBy(k => k.AdSoyad, StringComparer.Create(turkce, ignoreCase: true))
            .ToList();
    }

    /// <summary>
    /// Tek bir üyenin kartını yeniden hesaplar; düzenlemeden sonra yalnız o kartı yenilemek için.
    /// </summary>
    public UyeKarti? KartGetir(int uyeId)
    {
        return KartlariOlustur(uyeId).FirstOrDefault();
    }

    /// <summary>
    /// Kartları üretir. <paramref name="uyeId"/> verilirse yalnız o üyeninkini.
    /// </summary>
    private static List<UyeKarti> KartlariOlustur(int? uyeId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        IQueryable<Uye> sorgu = db.Uyeler.AsNoTracking();
        if (uyeId != null)
            sorgu = sorgu.Where(u => u.Id == uyeId);
        // Antrenör yalnız kendine bağlı üyeleri görür (Yetki.AntrenorSuzgeci).
        int? antrenorId = Yetki.AntrenorSuzgeci;
        if (antrenorId != null)
            sorgu = sorgu.Where(u => u.AntrenorId == antrenorId);

        // Her üyenin iptal edilmemiş üyelikleri, yalnız kartta gereken alanlarla tek sorguda okunur.
        var uyeler = sorgu
            .Select(u => new
            {
                u.Id,
                u.Ad,
                u.Soyad,
                u.UyeNo,
                u.Telefon,
                u.Aktif,
                Uyelikler = u
                    .Uyelikler.Where(x => x.Durum != UyelikDurumu.IptalEdildi)
                    .Select(x => new
                    {
                        x.Baslangic,
                        x.Bitis,
                        x.Durum,
                        PaketAdi = x.Paket.Ad,
                    })
                    .ToList(),
            })
            .ToList();

        DateTime bugun = DateTime.Today;
        List<UyeKarti> kartlar = new List<UyeKarti>();
        foreach (var u in uyeler)
        {
            UyeKarti kart = new UyeKarti
            {
                Id = u.Id,
                AdSoyad = u.Ad + " " + u.Soyad,
                Bas = BasHarfler(u.Ad, u.Soyad),
                UyeNo = u.UyeNo,
                Telefon = u.Telefon,
                Aktif = u.Aktif,
                AramaMetni = (
                    u.Ad + " " + u.Soyad + " " + u.UyeNo + " " + u.Telefon.Replace(" ", "")
                ).ToLower(turkce),
            };

            // Gösterilecek üyelik: önce süren, sonra dondurulmuş, sonra bekleyen, yoksa en son biten.
            var aktif = u.Uyelikler.FirstOrDefault(x =>
                x.Durum == UyelikDurumu.Aktif && x.Bitis >= bugun
            );
            var donmus = u.Uyelikler.FirstOrDefault(x => x.Durum == UyelikDurumu.Donduruldu);
            var bekleyen = u
                .Uyelikler.Where(x => x.Durum == UyelikDurumu.Bekliyor)
                .OrderBy(x => x.Baslangic)
                .FirstOrDefault();
            var son = u.Uyelikler.OrderByDescending(x => x.Bitis).FirstOrDefault();

            if (aktif != null)
            {
                int kalan = (aktif.Bitis.Date - bugun).Days;
                int toplam = (aktif.Bitis.Date - aktif.Baslangic.Date).Days + 1;
                kart.PaketAdi = aktif.PaketAdi;
                kart.BitisBilgisi = $"Bitiş {aktif.Bitis:dd.MM.yyyy}";
                kart.Bitis = aktif.Bitis.Date;
                kart.Durum = "Aktif";
                kart.DurumSinifi = "rozet-yesil";
                kart.KalanYazisi = kalan == 0 ? "Bugün bitiyor" : $"{kalan} gün kaldı";
                kart.CubukSinifi = CubukSinifi(kalan, toplam, kalan <= 7 ? "dolgu-turuncu" : "");
            }
            else if (donmus != null)
            {
                kart.PaketAdi = donmus.PaketAdi;
                kart.BitisBilgisi = $"Bitiş {donmus.Bitis:dd.MM.yyyy}";
                kart.Bitis = donmus.Bitis.Date;
                kart.Durum = "Donduruldu";
                kart.DurumSinifi = "rozet-mavi";
                kart.KalanYazisi = "Dondurma sürüyor";
                kart.CubukSinifi = "dolgu g10 dolgu-gri";
            }
            else if (bekleyen != null)
            {
                kart.PaketAdi = bekleyen.PaketAdi;
                kart.BitisBilgisi = $"Başlangıç {bekleyen.Baslangic:dd.MM.yyyy}";
                kart.Bitis = bekleyen.Bitis.Date;
                kart.Durum = "Bekliyor";
                kart.DurumSinifi = "rozet-mavi";
                kart.KalanYazisi = "Henüz başlamadı";
                kart.CubukSinifi = "dolgu g10 dolgu-mavi";
            }
            else if (son != null)
            {
                kart.PaketAdi = son.PaketAdi;
                kart.BitisBilgisi = $"Bitti {son.Bitis:dd.MM.yyyy}";
                kart.Bitis = son.Bitis.Date;
                kart.Durum = "Süresi doldu";
                kart.DurumSinifi = "rozet-kirmizi";
                kart.KalanYazisi = "Süresi doldu";
            }
            else
            {
                kart.PaketAdi = "Paket yok";
                kart.BitisBilgisi = "Henüz üyelik satılmadı";
                kart.Durum = "Üyeliksiz";
                kart.DurumSinifi = "rozet-gri";
                kart.KalanYazisi = "Üyelik yok";
            }

            // Pasif üye, üyeliği ne olursa olsun gri "Pasif" rozetiyle görünür.
            if (!u.Aktif)
            {
                kart.Durum = "Pasif";
                kart.DurumSinifi = "rozet-gri";
            }
            kartlar.Add(kart);
        }
        return kartlar;
    }

    /// <summary>
    /// Kalan gün çubuğunun dolgu sınıfını hesaplar: kalan/toplam oranı 0–10 adıma yuvarlanır.
    /// </summary>
    /// <param name="kalan">Kalan gün.</param>
    /// <param name="toplam">Üyeliğin toplam günü.</param>
    /// <param name="renk">Ek renk sınıfı; boşsa yeşil.</param>
    /// <returns>Örneğin "dolgu g6" ya da "dolgu g1 dolgu-turuncu".</returns>
    public static string CubukSinifi(int kalan, int toplam, string renk)
    {
        int adim = toplam <= 0 ? 0 : (int)Math.Round(10.0 * kalan / toplam);
        // Biraz günü kalan üyelikte çubuk hiç boş görünmesin.
        adim = Math.Clamp(kalan > 0 ? Math.Max(adim, 1) : adim, 0, 10);
        return ("dolgu g" + adim + " " + renk).TrimEnd();
    }

    /// <summary>
    /// Düzenleme formu için üyeyi veritabanından okur.
    /// </summary>
    public Uye? Getir(int uyeId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        return db.Uyeler.AsNoTracking().FirstOrDefault(u => u.Id == uyeId);
    }

    /// <summary>
    /// Üye formundaki antrenör listesi: aktif antrenörler ve (pasif olsa da) üyenin şu anki antrenörü.
    /// </summary>
    public List<Antrenor> AntrenorleriGetir(int? suankiAntrenorId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        return db
            .Antrenorler.AsNoTracking()
            .Where(a => a.Aktif || a.Id == suankiAntrenorId)
            .OrderBy(a => a.Ad)
            .ToList();
    }

    /// <summary>
    /// Yeni üyeyi ekler ya da var olanı günceller.
    /// </summary>
    /// <remarks>
    /// Önce telefonlar "05xx xxx xx xx" biçimine getirilir, sonra UyeDogrulayici kuralları
    /// ve telefonun başka bir üyede (pasif olsa bile) olup olmadığı denetlenir. Yeni üyeye sıradaki üye numarası verilir.
    /// </remarks>
    /// <returns>Hatalı alan → mesaj. Boşsa kayıt yapılmıştır ve <paramref name="uye"/>.Id doludur.</returns>
    public Dictionary<string, string> Kaydet(Uye uye)
    {
        Yetki.Denetle(Yetki.UyeIsleri, "Üye kaydetmek");
        uye.Ad = uye.Ad.Trim();
        uye.Soyad = uye.Soyad.Trim();
        uye.Telefon = UyeDogrulayici.TelefonuDuzenle(uye.Telefon) ?? uye.Telefon;
        uye.Eposta = string.IsNullOrWhiteSpace(uye.Eposta) ? null : uye.Eposta.Trim();
        uye.AcilKisi = string.IsNullOrWhiteSpace(uye.AcilKisi) ? null : uye.AcilKisi.Trim();
        uye.AcilTelefon = string.IsNullOrWhiteSpace(uye.AcilTelefon)
            ? null
            : UyeDogrulayici.TelefonuDuzenle(uye.AcilTelefon) ?? uye.AcilTelefon;
        uye.SaglikNotu = string.IsNullOrWhiteSpace(uye.SaglikNotu) ? null : uye.SaglikNotu.Trim();

        Dictionary<string, string> hatalar = UyeDogrulayici.Dogrula(uye);
        if (hatalar.Count > 0)
            return hatalar;

        using SporSalonuContext db = new SporSalonuContext();
        Uye? ayniTelefon = db
            .Uyeler.AsNoTracking()
            .FirstOrDefault(u => u.Telefon == uye.Telefon && u.Id != uye.Id);
        if (ayniTelefon != null)
        {
            hatalar[nameof(Uye.Telefon)] =
                $"Bu telefon {ayniTelefon.UyeNo} numaralı {ayniTelefon.AdSoyad} adına kayıtlı."
                + (ayniTelefon.Aktif ? "" : " Üye pasif; yeni kayıt açmak yerine onu aktif yapın.");
            return hatalar;
        }

        if (uye.Id == 0)
        {
            uye.UyeNo = YeniUyeNo(db);
            uye.KayitTarihi = DateTime.Today;
            db.Uyeler.Add(uye);
        }
        else
        {
            db.Uyeler.Update(uye);
        }
        db.SaveChanges();
        return hatalar;
    }

    /// <summary>
    /// Üyeyi pasife alır ya da yeniden aktif yapar.
    /// </summary>
    /// <remarks>
    /// Üye silinmez: üyelik, ödeme ve giriş geçmişi raporlar ve tahmin modeli için saklanır.
    /// Pasif üye turnikeden geçemez ve listede gri görünür.
    /// </remarks>
    public void AktifligiDegistir(int uyeId, bool aktif)
    {
        Yetki.Denetle(Yetki.UyeIsleri, "Üyeyi pasife almak");
        using SporSalonuContext db = new SporSalonuContext();
        Uye? uye = db.Uyeler.Find(uyeId);
        if (uye == null)
            return;
        uye.Aktif = aktif;
        db.SaveChanges();
    }

    /// <summary>
    /// Sıradaki üye numarası: en büyük "SS-0300" ise "SS-0301".
    /// </summary>
    private static string YeniUyeNo(SporSalonuContext db)
    {
        // Numaralar sıfırla doldurulduğu için metin olarak en büyüğü sayı olarak da en büyüğüdür.
        string? enBuyuk = db.Uyeler.Max(u => (string?)u.UyeNo);
        int sira = 0;
        if (enBuyuk != null && enBuyuk.StartsWith("SS-"))
            int.TryParse(enBuyuk[3..], out sira);
        return "SS-" + (sira + 1).ToString("0000");
    }

    /// <summary>
    /// Ad ve soyadın ilk harfleri, büyük harfle. Personel listesi de kullanır.
    /// </summary>
    public static string BasHarfler(string ad, string soyad)
    {
        string bas = (ad.Length > 0 ? ad[..1] : "") + (soyad.Length > 0 ? soyad[..1] : "");
        return bas.ToUpper(turkce);
    }
}
