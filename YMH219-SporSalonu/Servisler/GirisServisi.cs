using System.Globalization;
using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Turnike işleri: üyenin içeri girip giremeyeceğine karar verir, her denemeyi (kabul ya da ret) Giris tablosuna yazar;
/// içerideki üye numarasını yeniden okutursa çıkışını yazar.
/// </summary>
/// <remarks>
/// Kurallar <see cref="Degerlendir"/> metodunda, veritabanından bağımsızdır: üye ve üyelikleri verilir, karar döner.
/// Böylece kural sırası tek yerde okunur ve veritabanı olmadan denenebilir. "Salonda kim var" sorusu da tek yerde,
/// <see cref="Icerideki"/> metodunda; pano ve turnike aynı tanımı kullanır.
/// </remarks>
public class GirisServisi
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    /// <summary>
    /// Üye numarası (SS-0042) ya da kayıt numarasıyla turnikeden geçmeyi dener; üye içerideyse çıkış yapar.
    /// </summary>
    /// <param name="uyeNo">Okutulan ya da yazılan üye numarası; büyük-küçük harf ve boşluk önemsiz.</param>
    /// <returns>Ekranda gösterilecek sonuç.</returns>
    /// <remarks>
    /// Kabulde girişin sayıldığı üyeliğin kalan giriş hakkı bir azalır, başlama günü gelmiş bekleyen üyelik Aktif olur.
    /// Bulunamayan üye numarası kaydedilmez (Giris.UyeId zorunlu); reddedilen bütün denemeler nedeniyle birlikte kaydedilir.
    /// Bugün içeri girmiş ve henüz çıkmamış üye yeniden okutulursa bu bir çıkıştır: açık kaydın çıkış saati yazılır,
    /// giriş hakkı düşmez, üyelik kurallarına bakılmaz (dondurulmuş ya da pasif üye de çıkabilir).
    /// </remarks>
    public TurnikeSonucu GirisYap(string uyeNo)
    {
        Yetki.Denetle(Yetki.UyeIsleri, "Turnikeden giriş almak");
        string aranan = uyeNo.Trim().ToUpper(turkce);
        using SporSalonuContext db = new SporSalonuContext();
        Uye? uye = db.Uyeler.FirstOrDefault(u => u.UyeNo == aranan);
        if (uye == null)
            return new TurnikeSonucu(
                false,
                uyeNo.Trim(),
                "Üye bulunamadı",
                "Numarayı kontrol edin ya da üyeyi Üyeler ekranından arayın."
            );

        DateTime simdi = DateTime.Now;
        List<Giris> aciklar = Icerideki(db.Girisler, simdi)
            .Where(g => g.UyeId == uye.Id)
            .OrderBy(g => g.GirisZamani)
            .ToList();
        if (aciklar.Count > 0)
            return CikisYap(db, uye, aciklar, simdi);

        List<Uyelik> uyelikler = db
            .Uyelikler.Include(u => u.Paket)
            .Include(u => u.Dondurmalar)
            .Where(u => u.UyeId == uye.Id)
            .ToList();
        (Uyelik? gecerli, string? redNedeni, string ayrinti) = Degerlendir(uye, uyelikler, simdi);

        Giris giris = new Giris
        {
            UyeId = uye.Id,
            UyelikId = gecerli?.Id,
            GirisZamani = simdi,
            Sonuc = redNedeni == null ? GirisSonucu.Kabul : GirisSonucu.Red,
            RedNedeni = redNedeni,
            Yontem = GirisYontemi.Elle,
        };
        if (redNedeni == null && gecerli != null)
        {
            if (gecerli.KalanGiris != null)
                gecerli.KalanGiris--;
            if (gecerli.Durum == UyelikDurumu.Bekliyor)
                gecerli.Durum = UyelikDurumu.Aktif;
            ayrinti = KabulAyrintisi(gecerli, simdi);
        }
        db.Girisler.Add(giris);
        db.SaveChanges();

        return new TurnikeSonucu(
            redNedeni == null,
            $"{uye.Ad} {uye.Soyad} · {uye.UyeNo}",
            redNedeni ?? "Giriş kabul edildi",
            ayrinti
        );
    }

    /// <summary>
    /// İçerideki üyenin açık giriş kayıtlarını kapatır (çıkış saati = şimdi).
    /// </summary>
    /// <remarks>
    /// Normalde açık kayıt tektir (içerideki üye ikinci kez giremez, okutunca çıkar); birden çoksa hepsi kapanır,
    /// süre en eskisinden hesaplanır.
    /// </remarks>
    private static TurnikeSonucu CikisYap(
        SporSalonuContext db,
        Uye uye,
        List<Giris> aciklar,
        DateTime simdi
    )
    {
        foreach (Giris acik in aciklar)
            acik.CikisZamani = simdi;
        db.SaveChanges();

        DateTime girisAni = aciklar[0].GirisZamani;
        return new TurnikeSonucu(
            true,
            $"{uye.Ad} {uye.Soyad} · {uye.UyeNo}",
            "Çıkış yapıldı · " + SureMetni(simdi - girisAni),
            $"Giriş {girisAni.ToString("HH:mm", turkce)}, çıkış {simdi.ToString("HH:mm", turkce)}. Giriş hakkı düşmedi.",
            Cikis: true
        );
    }

    /// <summary>
    /// Şu an salonda olanların giriş kayıtları: bugün kabul edilmiş, giriş anı gelmiş, çıkışı yazılmamış
    /// (ya da çıkış anı henüz gelmemiş) kayıtlar.
    /// </summary>
    /// <param name="girisler">Süzülecek kayıtlar (izlenen ya da AsNoTracking, istenirse önceden süzülmüş).</param>
    /// <param name="simdi">Şu an.</param>
    /// <remarks>
    /// Dünden açık kalan kayıt sayılmaz: çıkış okutmadan giden üye gün sonuna kadar içeride görünür, ertesi gün
    /// sayımdan düşer. Uydurma bir çıkış saati yazılmaz.
    /// </remarks>
    public static IQueryable<Giris> Icerideki(IQueryable<Giris> girisler, DateTime simdi)
    {
        DateTime bugun = simdi.Date;
        return girisler.Where(g =>
            g.Sonuc == GirisSonucu.Kabul
            && g.GirisZamani >= bugun
            && g.GirisZamani <= simdi
            && (g.CikisZamani == null || g.CikisZamani > simdi)
        );
    }

    /// <summary>
    /// Şu an salonda kaç kişi var; Antrenör yalnız kendi üyelerini sayar.
    /// </summary>
    public int SalondakiKisiSayisi()
    {
        using SporSalonuContext db = new SporSalonuContext();
        IQueryable<Giris> girisler = db.Girisler.AsNoTracking();
        int? antrenorId = Yetki.AntrenorSuzgeci;
        if (antrenorId != null)
            girisler = girisler.Where(g => g.Uye.AntrenorId == antrenorId);
        return Icerideki(girisler, DateTime.Now).Select(g => g.UyeId).Distinct().Count();
    }

    /// <summary>
    /// Bugünkü bütün giriş denemeleri (kabul ve ret); en yenisi önce. Çıkış yapılmışsa ayrıntıda çıkış saati görünür.
    /// </summary>
    public List<GirisKarti> BugunkuGirisler()
    {
        DateTime simdi = DateTime.Now;
        DateTime bugun = simdi.Date;
        using SporSalonuContext db = new SporSalonuContext();
        return db
            .Girisler.AsNoTracking()
            .Where(g => g.GirisZamani >= bugun)
            .OrderByDescending(g => g.GirisZamani)
            .Select(g => new
            {
                g.Id,
                g.GirisZamani,
                g.Uye.Ad,
                g.Uye.Soyad,
                g.Uye.UyeNo,
                PaketAdi = g.Uyelik != null ? g.Uyelik.Paket.Ad : null,
                g.Sonuc,
                g.RedNedeni,
                g.CikisZamani,
            })
            .ToList()
            .Select(g => new GirisKarti
            {
                Id = g.Id,
                SaatMetni = g.GirisZamani.ToString("HH:mm", turkce),
                UyeMetni = $"{g.Ad} {g.Soyad} · {g.UyeNo}",
                AyrintiMetni =
                    g.Sonuc != GirisSonucu.Kabul ? g.RedNedeni ?? ""
                    : g.CikisZamani <= simdi
                        ? $"{g.PaketAdi} · çıkış {g.CikisZamani.Value.ToString("HH:mm", turkce)}"
                    : g.PaketAdi ?? "",
                SonucMetni = g.Sonuc == GirisSonucu.Kabul ? "Kabul" : "Ret",
                Kabul = g.Sonuc == GirisSonucu.Kabul,
            })
            .ToList();
    }

    /// <summary>
    /// Turnike kuralları, sırayla: pasif üye, geçerli üyelik yok (henüz başlamadı ya da süresi dolmuş),
    /// dondurulmuş üyelik, giriş hakkı bitmiş. İlk tutan kural reddeder.
    /// </summary>
    /// <param name="uye">Okutulan üye.</param>
    /// <param name="uyelikler">Üyenin bütün üyelikleri (paket ve dondurmalarıyla).</param>
    /// <param name="an">Giriş anı.</param>
    /// <returns>
    /// Girişin sayılacağı üyelik (yoksa <see langword="null"/>), ret nedeni (kabulde <see langword="null"/>)
    /// ve ekranda gösterilecek ayrıntı.
    /// </returns>
    /// <remarks>
    /// Üyeliğin durumu gün geçtikçe kendiliğinden güncellenmediği için karar tarihlere göre verilir:
    /// bugün başlangıç ile bitiş arasındaysa üyelik geçerlidir. Dondurma hem Durum alanından hem de bugünü
    /// kapsayan bir dondurma kaydından anlaşılır.
    /// </remarks>
    public static (Uyelik? Gecerli, string? RedNedeni, string Ayrinti) Degerlendir(
        Uye uye,
        List<Uyelik> uyelikler,
        DateTime an
    )
    {
        DateTime bugun = an.Date;
        if (!uye.Aktif)
            return (null, "Üye pasif", "Üye kaydı pasife alınmış; resepsiyona yönlendirin.");

        List<Uyelik> iptalDisi = uyelikler
            .Where(u => u.Durum != UyelikDurumu.IptalEdildi && u.Durum != UyelikDurumu.Bitti)
            .ToList();
        Uyelik? gecerli = iptalDisi
            .Where(u => u.Baslangic.Date <= bugun && bugun <= u.Bitis.Date)
            .OrderBy(u => u.Bitis)
            .FirstOrDefault();

        if (gecerli == null)
        {
            Uyelik? ileride = iptalDisi
                .Where(u => u.Baslangic.Date > bugun)
                .OrderBy(u => u.Baslangic)
                .FirstOrDefault();
            if (ileride != null)
                return (
                    null,
                    "Üyelik henüz başlamadı",
                    $"{ileride.Paket.Ad} {Tarih(ileride.Baslangic)} tarihinde başlıyor."
                );

            Uyelik? son = uyelikler
                .Where(u => u.Durum != UyelikDurumu.IptalEdildi)
                .OrderByDescending(u => u.Bitis)
                .FirstOrDefault();
            if (son == null)
                return (null, "Üyeliği yok", "Bu üyeye hiç paket satılmamış.");
            return (
                null,
                "Üyeliğin süresi dolmuş",
                $"Son üyelik: {son.Paket.Ad}, {Tarih(son.Bitis)} tarihinde bitti. Yenileme için resepsiyona yönlendirin."
            );
        }

        Dondurma? dondurma = gecerli.Dondurmalar.FirstOrDefault(d =>
            d.Baslangic.Date <= bugun && bugun <= d.Bitis.Date
        );
        if (dondurma != null)
            return (
                gecerli,
                "Üyelik dondurulmuş",
                $"{gecerli.Paket.Ad} {Tarih(dondurma.Bitis)} tarihine kadar dondurulmuş."
            );
        if (gecerli.Durum == UyelikDurumu.Donduruldu)
            return (gecerli, "Üyelik dondurulmuş", $"{gecerli.Paket.Ad} şu an dondurulmuş.");

        if (gecerli.KalanGiris is <= 0)
            return (
                gecerli,
                "Giriş hakkı bitmiş",
                $"{gecerli.Paket.Ad}: {gecerli.Paket.GirisHakki} girişin hepsi kullanıldı."
            );

        return (gecerli, null, KabulAyrintisi(gecerli, an));
    }

    /// <summary>
    /// Kabul kartındaki ayrıntı, örneğin "3 Aylık · 41 gün kaldı · 7 giriş hakkı".
    /// </summary>
    private static string KabulAyrintisi(Uyelik uyelik, DateTime an)
    {
        int kalanGun = (uyelik.Bitis.Date - an.Date).Days;
        string metin =
            uyelik.Paket.Ad + " · " + (kalanGun == 0 ? "bugün bitiyor" : $"{kalanGun} gün kaldı");
        if (uyelik.KalanGiris != null)
            metin += $" · {uyelik.KalanGiris} giriş hakkı";
        return metin;
    }

    /// <summary>
    /// Salonda kalınan süre, örneğin "1 sa 12 dk" ya da "45 dk".
    /// </summary>
    private static string SureMetni(TimeSpan sure)
    {
        int dakika = Math.Max(0, (int)sure.TotalMinutes);
        return dakika < 60 ? $"{dakika} dk" : $"{dakika / 60} sa {dakika % 60} dk";
    }

    private static string Tarih(DateTime tarih)
    {
        return tarih.ToString("dd.MM.yyyy", turkce);
    }
}
