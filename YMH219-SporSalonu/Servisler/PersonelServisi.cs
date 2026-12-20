using System.Globalization;
using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Personel ekranının veritabanı işleri: listeleme, ekleme, düzenleme, pasife alma, PIN sıfırlama.
/// </summary>
/// <remarks>
/// Personel iki tabloda tutulur: Kullanicilar programa giriş hesabıdır (ad, rol, PIN özeti),
/// Antrenorler üyelere atanan antrenör kaydıdır (telefon, uzmanlık, saat ücreti). Rolü antrenör olan
/// kullanıcı bir antrenör kaydına bağlıdır; giriş hesabı olmayan antrenörler de listede görünür.
/// Bütün metotlar yalnız Yönetici içindir (<see cref="Yetki.PersonelYonetebilir"/>).
/// </remarks>
public class PersonelServisi
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    /// <summary>
    /// Bütün personelin kartları: önce aktifler, sonra role (yönetici, resepsiyon, antrenör) ve ada göre.
    /// </summary>
    public List<PersonelKarti> KartlariGetir()
    {
        Yetki.Denetle(Yetki.PersonelYonetebilir, "Personel listesini görmek");
        using SporSalonuContext db = new SporSalonuContext();
        List<Kullanici> kullanicilar = db
            .Kullanicilar.AsNoTracking()
            .Include(k => k.Antrenor)
            .ToList();
        // Hiçbir kullanıcıya bağlı olmayan antrenörler (giriş hesabı yok).
        List<Antrenor> hesapsizlar = db
            .Antrenorler.AsNoTracking()
            .Where(a => !db.Kullanicilar.Any(k => k.AntrenorId == a.Id))
            .ToList();

        return kullanicilar
            .Select(KartOlustur)
            .Concat(hesapsizlar.Select(KartOlustur))
            .OrderByDescending(k => k.Aktif)
            .ThenBy(k => RolSirasi(k.RolAdi))
            .ThenBy(k => k.AdSoyad, StringComparer.Create(turkce, ignoreCase: true))
            .ToList();
    }

    /// <summary>
    /// Düzenleme formu için personelin bilgilerini okur.
    /// </summary>
    /// <param name="kullaniciId">Giriş hesabı olan personelde hesabın id'si.</param>
    /// <param name="antrenorId">Hesabı olmayan antrenörde antrenör kaydının id'si.</param>
    public PersonelBilgisi? Getir(int? kullaniciId, int? antrenorId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        if (kullaniciId != null)
        {
            Kullanici? k = db
                .Kullanicilar.AsNoTracking()
                .Include(x => x.Antrenor)
                .FirstOrDefault(x => x.Id == kullaniciId);
            if (k == null)
                return null;
            (string ad, string soyad) =
                k.Antrenor != null ? (k.Antrenor.Ad, k.Antrenor.Soyad) : AdSoyadiBol(k.AdSoyad);
            return new PersonelBilgisi
            {
                KullaniciId = k.Id,
                AntrenorId = k.AntrenorId,
                Ad = ad,
                Soyad = soyad,
                Rol = k.Rol,
                Telefon = k.Antrenor?.Telefon ?? "",
                Uzmanlik = k.Antrenor?.Uzmanlik,
                SaatUcreti = k.Antrenor?.SaatUcreti ?? 0,
                GirisHesabi = true,
                PinVar = k.PinVar,
                Aktif = k.Aktif,
            };
        }

        Antrenor? a = db.Antrenorler.AsNoTracking().FirstOrDefault(x => x.Id == antrenorId);
        if (a == null)
            return null;
        return new PersonelBilgisi
        {
            AntrenorId = a.Id,
            Ad = a.Ad,
            Soyad = a.Soyad,
            Rol = KullaniciRolu.Antrenor,
            Telefon = a.Telefon,
            Uzmanlik = a.Uzmanlik,
            SaatUcreti = a.SaatUcreti,
            GirisHesabi = false,
            Aktif = a.Aktif,
        };
    }

    /// <summary>
    /// Yeni personeli ekler ya da var olanı günceller.
    /// </summary>
    /// <remarks>
    /// Rol antrenörse antrenör kaydı oluşturulur ya da güncellenir ve hesaba bağlanır; rol antrenörlükten
    /// çıkarsa antrenör kaydı pasife alınır (üyelere yeni antrenör olarak seçilemez, eski bağları durur).
    /// Antrenörün giriş hesabı kapatılırsa yalnız hesap silinir, antrenör kaydı kalır.
    /// Son aktif yönetici pasife alınamaz, rolü düşürülemez.
    /// </remarks>
    /// <returns>Hatalı alan → mesaj. Boşsa kayıt yapılmıştır ve <paramref name="p"/>'nin id'leri doludur.</returns>
    public Dictionary<string, string> Kaydet(PersonelBilgisi p)
    {
        Yetki.Denetle(Yetki.PersonelYonetebilir, "Personel kaydetmek");
        p.Ad = p.Ad.Trim();
        p.Soyad = p.Soyad.Trim();
        p.Telefon = UyeDogrulayici.TelefonuDuzenle(p.Telefon) ?? p.Telefon.Trim();
        p.Uzmanlik = string.IsNullOrWhiteSpace(p.Uzmanlik) ? null : p.Uzmanlik.Trim();

        Dictionary<string, string> hatalar = PersonelDogrulayici.Dogrula(p);
        if (hatalar.Count > 0)
            return hatalar;

        using SporSalonuContext db = new SporSalonuContext();
        Kullanici? k = p.KullaniciId == null ? null : db.Kullanicilar.Find(p.KullaniciId);

        bool yoneticilikBitiyor =
            k != null
            && k.Aktif
            && k.Rol == KullaniciRolu.Yonetici
            && (p.Rol != KullaniciRolu.Yonetici || !p.Aktif || !p.GirisHesabi);
        if (yoneticilikBitiyor && SonYonetici(db, k!.Id))
        {
            hatalar[nameof(PersonelBilgisi.Rol)] =
                "Son aktif yönetici bu. Rolünü düşürmeden ya da pasife almadan önce başka bir yönetici ekleyin.";
            return hatalar;
        }
        if (yoneticilikBitiyor && k!.Id == Oturum.Kullanici?.Id)
        {
            hatalar[nameof(PersonelBilgisi.Rol)] =
                "Kendi hesabınızın rolünü düşüremez, kendinizi pasife alamazsınız.";
            return hatalar;
        }

        int? antrenorId = p.AntrenorId ?? k?.AntrenorId;
        Antrenor? a = antrenorId == null ? null : db.Antrenorler.Find(antrenorId);
        if (p.Rol == KullaniciRolu.Antrenor)
        {
            if (a == null)
            {
                a = new Antrenor();
                db.Antrenorler.Add(a);
            }
            a.Ad = p.Ad;
            a.Soyad = p.Soyad;
            a.Telefon = p.Telefon;
            a.Uzmanlik = p.Uzmanlik;
            a.SaatUcreti = p.SaatUcreti;
            a.Aktif = p.Aktif;
        }
        else if (a != null)
        {
            a.Aktif = false;
        }

        if (p.GirisHesabi)
        {
            if (k == null)
            {
                k = new Kullanici();
                db.Kullanicilar.Add(k);
            }
            k.AdSoyad = p.AdSoyad;
            k.Rol = p.Rol;
            k.Aktif = p.Aktif;
            k.Antrenor = a;
            if (!string.IsNullOrEmpty(p.YeniPin))
            {
                (k.PinOzeti, k.PinTuzu) = PinKoruyucu.Ozetle(p.YeniPin);
                k.YanlisDeneme = 0;
                k.BeklemeBitis = null;
            }
        }
        else if (k != null)
        {
            db.Kullanicilar.Remove(k);
            k = null;
        }

        db.SaveChanges();
        p.KullaniciId = k?.Id;
        p.AntrenorId = a?.Id;
        p.YeniPin = null;
        return hatalar;
    }

    /// <summary>
    /// Personeli pasife alır ya da yeniden aktif yapar; personel silinmez.
    /// </summary>
    /// <returns>İşlem yapılamadıysa nedeni; yapıldıysa <see langword="null"/>.</returns>
    public string? AktifligiDegistir(PersonelKarti kart)
    {
        Yetki.Denetle(Yetki.PersonelYonetebilir, "Personeli pasife almak");
        using SporSalonuContext db = new SporSalonuContext();
        if (kart.KullaniciId != null)
        {
            Kullanici? k = db.Kullanicilar.Find(kart.KullaniciId);
            if (k == null)
                return null;
            if (k.Aktif && k.Rol == KullaniciRolu.Yonetici && SonYonetici(db, k.Id))
                return "Son aktif yönetici pasife alınamaz. Önce başka bir yönetici ekleyin.";
            if (k.Aktif && k.Id == Oturum.Kullanici?.Id)
                return "Oturumdaki kullanıcı kendini pasife alamaz.";
            k.Aktif = !k.Aktif;
            if (k.Rol == KullaniciRolu.Antrenor && k.AntrenorId != null)
            {
                Antrenor? bagli = db.Antrenorler.Find(k.AntrenorId);
                if (bagli != null)
                    bagli.Aktif = k.Aktif;
            }
        }
        else
        {
            Antrenor? a = db.Antrenorler.Find(kart.AntrenorId);
            if (a == null)
                return null;
            a.Aktif = !a.Aktif;
        }
        db.SaveChanges();
        return null;
    }

    /// <summary>
    /// PIN'i siler; kullanıcı bir sonraki girişte yeni PIN'ini kendisi belirler.
    /// </summary>
    /// <remarks>PIN'ini unutan personel için. Yanlış deneme sayacı ve bekletme de sıfırlanır.</remarks>
    public void PinSifirla(int kullaniciId)
    {
        Yetki.Denetle(Yetki.PersonelYonetebilir, "PIN sıfırlamak");
        using SporSalonuContext db = new SporSalonuContext();
        Kullanici? k = db.Kullanicilar.Find(kullaniciId);
        if (k == null)
            return;
        k.PinOzeti = null;
        k.PinTuzu = null;
        k.YanlisDeneme = 0;
        k.BeklemeBitis = null;
        db.SaveChanges();
    }

    /// <summary>
    /// Bu kullanıcıdan başka aktif yönetici yok mu?
    /// </summary>
    private static bool SonYonetici(SporSalonuContext db, int kullaniciId)
    {
        return !db.Kullanicilar.Any(k =>
            k.Id != kullaniciId && k.Aktif && k.Rol == KullaniciRolu.Yonetici
        );
    }

    /// <summary>
    /// Giriş hesabı olan personelin kartı.
    /// </summary>
    private static PersonelKarti KartOlustur(Kullanici k)
    {
        (string ad, string soyad) = AdSoyadiBol(k.AdSoyad);
        return new PersonelKarti
        {
            KullaniciId = k.Id,
            AntrenorId = k.AntrenorId,
            AdSoyad = k.AdSoyad,
            Bas = UyeServisi.BasHarfler(ad, soyad),
            RolAdi = k.RolAdi,
            Ayrinti = k.Rol switch
            {
                KullaniciRolu.Antrenor when k.Antrenor != null => AntrenorAyrintisi(k.Antrenor),
                KullaniciRolu.Yonetici => "Bütün ekranlar · paket, fiyat ve personel",
                KullaniciRolu.Antrenor => "Bağlı antrenör kaydı yok",
                _ => "Üye, üyelik satışı, ödeme, turnike",
            },
            GirisBilgisi = k.PinVar ? "PIN belirlendi" : "PIN ilk girişte belirlenecek",
            PinVar = k.PinVar,
            Aktif = k.Aktif,
            Ben = k.Id == Oturum.Kullanici?.Id,
        };
    }

    /// <summary>
    /// Giriş hesabı olmayan antrenörün kartı.
    /// </summary>
    private static PersonelKarti KartOlustur(Antrenor a)
    {
        return new PersonelKarti
        {
            AntrenorId = a.Id,
            AdSoyad = a.AdSoyad,
            Bas = UyeServisi.BasHarfler(a.Ad, a.Soyad),
            RolAdi = a.Rol,
            Ayrinti = AntrenorAyrintisi(a),
            GirisBilgisi = "Giriş hesabı yok",
            Aktif = a.Aktif,
        };
    }

    /// <summary>
    /// "0532 111 22 33 · Fitness · 450 ₺ / saat" gibi tek satır; boş alanlar yazılmaz.
    /// </summary>
    private static string AntrenorAyrintisi(Antrenor a)
    {
        List<string> parcalar = new List<string> { a.Telefon };
        if (!string.IsNullOrWhiteSpace(a.Uzmanlik))
            parcalar.Add(a.Uzmanlik);
        if (a.SaatUcreti > 0)
            parcalar.Add(a.SaatUcreti.ToString("N0", turkce) + " ₺ / saat");
        return string.Join(" · ", parcalar);
    }

    /// <summary>
    /// Tek alanda tutulan adı son boşluktan ikiye ayırır: "Ayşe Nur Kaya" → ("Ayşe Nur", "Kaya").
    /// </summary>
    private static (string Ad, string Soyad) AdSoyadiBol(string adSoyad)
    {
        string metin = adSoyad.Trim();
        int bosluk = metin.LastIndexOf(' ');
        return bosluk < 0 ? (metin, "") : (metin[..bosluk], metin[(bosluk + 1)..]);
    }

    /// <summary>
    /// Listede rollerin sırası.
    /// </summary>
    private static int RolSirasi(string rolAdi)
    {
        return rolAdi switch
        {
            "Yönetici" => 0,
            "Resepsiyon" => 1,
            _ => 2,
        };
    }
}
