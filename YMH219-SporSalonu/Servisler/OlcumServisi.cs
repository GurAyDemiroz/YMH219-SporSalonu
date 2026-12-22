using System.Globalization;
using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Vücut ölçümleri: üye seçimi, ölçüm listesi (grafik dahil) ve yeni ölçüm kaydı.
/// </summary>
/// <remarks>
/// Yönetici bütün üyelerin, antrenör yalnız kendine bağlı üyelerin ölçümlerini görür ve ekler
/// (<see cref="Yetki.AntrenorSuzgeci"/>). Ölçümü kim girdiyse "ölçen antrenör" odur; yönetici girerse boş kalır.
/// </remarks>
public class OlcumServisi
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    /// <summary>
    /// Ölçüm ekranındaki üye listesi: aktif üyeler (antrenör için yalnız kendi üyeleri), ada göre,
    /// her birinin ölçüm sayısıyla.
    /// </summary>
    public List<(Uye Uye, int OlcumSayisi)> Uyeler()
    {
        Yetki.Denetle(Yetki.OlcumIsleri, "Ölçümleri görmek");
        using SporSalonuContext db = new SporSalonuContext();
        IQueryable<Uye> sorgu = db.Uyeler.AsNoTracking().Where(u => u.Aktif);
        if (Yetki.AntrenorSuzgeci is int antrenorId)
            sorgu = sorgu.Where(u => u.AntrenorId == antrenorId);
        return sorgu
            .Select(u => new { Uye = u, Sayi = u.Olcumler.Count })
            .ToList()
            .OrderBy(s => s.Uye.AdSoyad, StringComparer.Create(turkce, ignoreCase: true))
            .Select(s => (s.Uye, s.Sayi))
            .ToList();
    }

    /// <summary>
    /// Üyenin ölçümlerini en yeniden eskiye kart olarak döndürür; her kart bir öncekine göre kilo değişimini gösterir.
    /// </summary>
    /// <exception cref="UnauthorizedAccessException">Antrenör başka antrenörün üyesine bakarsa.</exception>
    public List<OlcumKarti> KartlariGetir(int uyeId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        UyeyiDenetle(db, uyeId, "Ölçümleri görmek");

        List<VucutOlcumu> olcumler = db
            .VucutOlcumleri.AsNoTracking()
            .Include(o => o.OlcenAntrenor)
            .Where(o => o.UyeId == uyeId)
            .OrderBy(o => o.Tarih)
            .ThenBy(o => o.Id)
            .ToList();

        List<OlcumKarti> kartlar = new List<OlcumKarti>();
        VucutOlcumu? onceki = null;
        foreach (VucutOlcumu o in olcumler)
        {
            kartlar.Add(KartOlustur(o, onceki));
            onceki = o;
        }
        kartlar.Reverse();
        return kartlar;
    }

    /// <summary>
    /// Ölçümler ekranının üstündeki özet: son değerler, ilk ölçüme göre değişim ve anlamı (<see cref="OlcumOzeti"/>).
    /// </summary>
    /// <exception cref="UnauthorizedAccessException">Antrenör başka antrenörün üyesine bakarsa.</exception>
    public OlcumOzeti OzetGetir(int uyeId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        UyeyiDenetle(db, uyeId, "Ölçümleri görmek");
        List<VucutOlcumu> olcumler = db
            .VucutOlcumleri.AsNoTracking()
            .Include(o => o.OlcenAntrenor)
            .Where(o => o.UyeId == uyeId)
            .OrderBy(o => o.Tarih)
            .ThenBy(o => o.Id)
            .ToList();
        return OlcumOzeti.Olustur(olcumler);
    }

    /// <summary>
    /// Üyenin son ölçümü; yeni ölçüm formunda boyu ve öbür değerleri önceden doldurmak için.
    /// </summary>
    public VucutOlcumu? SonOlcum(int uyeId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        UyeyiDenetle(db, uyeId, "Ölçümleri görmek");
        return db
            .VucutOlcumleri.AsNoTracking()
            .Where(o => o.UyeId == uyeId)
            .OrderByDescending(o => o.Tarih)
            .ThenByDescending(o => o.Id)
            .FirstOrDefault();
    }

    /// <summary>
    /// Yeni ölçümü kaydeder.
    /// </summary>
    /// <param name="olcum">Formdan gelen üye, tarih ve değerler; ölçen antrenör burada doldurulur.</param>
    /// <returns>Hatalı alanın adı → hata mesajı. Boşsa ölçüm kaydedilmiştir.</returns>
    public Dictionary<string, string> Ekle(VucutOlcumu olcum)
    {
        Yetki.Denetle(Yetki.OlcumIsleri, "Ölçüm eklemek");
        olcum.Tarih = olcum.Tarih.Date;
        olcum.Not = string.IsNullOrWhiteSpace(olcum.Not) ? null : olcum.Not.Trim();
        Dictionary<string, string> hatalar = OlcumDogrulayici.Dogrula(olcum, DateTime.Today);
        if (hatalar.Count > 0)
            return hatalar;

        using SporSalonuContext db = new SporSalonuContext();
        UyeyiDenetle(db, olcum.UyeId, "Ölçüm eklemek");
        olcum.OlcenAntrenorId = Oturum.Kullanici?.AntrenorId;
        db.VucutOlcumleri.Add(olcum);
        db.SaveChanges();
        return hatalar;
    }

    /// <summary>
    /// Yetkiyi ve antrenörün yalnız kendi üyesine baktığını denetler.
    /// </summary>
    private static void UyeyiDenetle(SporSalonuContext db, int uyeId, string islem)
    {
        Yetki.Denetle(Yetki.OlcumIsleri, islem);
        if (Yetki.AntrenorSuzgeci is not int antrenorId)
            return;
        bool kendiUyesi = db.Uyeler.Any(u => u.Id == uyeId && u.AntrenorId == antrenorId);
        if (!kendiUyesi)
            throw new UnauthorizedAccessException(
                "Yalnız size bağlı üyelerin ölçümlerine bakabilirsiniz."
            );
    }

    private static OlcumKarti KartOlustur(VucutOlcumu o, VucutOlcumu? onceki)
    {
        string degisim = "";
        if (onceki != null)
        {
            double fark = Math.Round(o.KiloKg - onceki.KiloKg, 1);
            degisim =
                fark == 0 ? " · kilo değişmedi"
                : fark > 0 ? $" · +{Sayi(fark)} kg"
                : $" · −{Sayi(-fark)} kg";
        }

        return new OlcumKarti
        {
            Id = o.Id,
            Tarih = o.Tarih,
            KiloKg = o.KiloKg,
            YagOrani = o.YagOrani,
            TarihMetni =
                o.Tarih.ToString("dd.MM.yyyy", turkce)
                + (o.OlcenAntrenor == null ? "" : $" · {o.OlcenAntrenor.AdSoyad} ölçtü"),
            AnaMetin = $"{Sayi(o.KiloKg)} kg · BMI {Sayi(o.Bmi)}{degisim}",
            YagMetni = Deger(o.YagOrani, "%", ""),
            KasMetni = Deger(o.KasKutlesiKg, "", " kg"),
            BelMetni = Deger(o.BelCm, "", " cm"),
            KalcaMetni = Deger(o.KalcaCm, "", " cm"),
            GogusMetni = Deger(o.GogusCm, "", " cm"),
            KolMetni = Deger(o.KolCm, "", " cm"),
            Not = o.Not ?? "",
        };
    }

    /// <summary>
    /// Ölçülen değeri ön ve son ekiyle yazar ("%22,1", "84 cm"); ölçülmediyse "—".
    /// </summary>
    private static string Deger(double? deger, string onEk, string sonEk)
    {
        return deger is double d ? onEk + Sayi(d) + sonEk : OlcumKarti.OlcumYok;
    }

    private static string Sayi(double deger)
    {
        return deger.ToString("0.#", turkce);
    }
}
