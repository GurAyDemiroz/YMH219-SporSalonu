using System.Globalization;
using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Pano ekranının sayıları: aktif üye, bu hafta bitecekler, salonda şu an bulunan kişi (ve bugünkü giriş),
/// açık borç ve aylık gelir.
/// </summary>
/// <remarks>
/// Antrenör yalnız kendine bağlı üyelerin sayılarını görür; açık borç ona gösterilmez (Yetki.UyeIsleri).
/// Aylık gelir yalnız Yöneticiye açıktır (Yetki.GelirGorebilir); Resepsiyon borcu görür, geliri görmez.
/// </remarks>
public class PanoServisi
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    /// <summary>
    /// Üst şeritteki dört kutunun metinleri.
    /// </summary>
    public PanoOzeti OzetGetir()
    {
        DateTime bugun = DateTime.Today;
        using SporSalonuContext db = new SporSalonuContext();
        IQueryable<Uyelik> uyelikler = db.Uyelikler.AsNoTracking();
        int? antrenorId = Yetki.AntrenorSuzgeci;
        if (antrenorId != null)
            uyelikler = uyelikler.Where(u => u.Uye.AntrenorId == antrenorId);

        IQueryable<Uyelik> surenler = uyelikler.Where(u =>
            u.Durum == UyelikDurumu.Aktif || u.Durum == UyelikDurumu.Donduruldu
        );
        int aktifUye = surenler.Select(u => u.UyeId).Distinct().Count();

        // Bu hafta bitecek: bitişi bugünden 7 gün içinde olan ve ardından yenisi satılmamış üyelik.
        DateTime haftaSonu = bugun.AddDays(7);
        int bitecek = surenler
            .Where(u => u.Bitis >= bugun && u.Bitis <= haftaSonu)
            .Count(u => !db.Uyelikler.Any(y => y.OncekiUyelikId == u.Id));

        IQueryable<Giris> girisler = db
            .Girisler.AsNoTracking()
            .Where(g => g.GirisZamani >= bugun && g.Sonuc == GirisSonucu.Kabul);
        if (antrenorId != null)
            girisler = girisler.Where(g => g.Uye.AntrenorId == antrenorId);
        int bugunGiris = girisler.Count();

        // İçerideki kişi turnikeyle aynı tanımdan sayılır (GirisServisi.Icerideki); pano her açılışta yenilenir.
        int salonda = new GirisServisi().SalondakiKisiSayisi();

        PanoOzeti ozet = new PanoOzeti
        {
            AktifUye = aktifUye.ToString("N0", turkce),
            Bitecek = bitecek.ToString("N0", turkce),
            Salonda = salonda.ToString("N0", turkce),
            BugunGiris = $"bugün {bugunGiris.ToString("N0", turkce)} giriş",
        };

        if (Yetki.UyeIsleri)
        {
            (int sayi, decimal tutar) = new OdemeServisi().AcikBorc();
            ozet.DorduncuBaslik = "Açık borç";
            ozet.DorduncuDeger = tutar.ToString("N0", turkce) + " ₺";
            ozet.DorduncuAlt = $"{sayi} üyelikte";
            ozet.DorduncuSimge = "\uE8C7";
        }
        else
        {
            Dictionary<RiskSinifi, int> siniflar = new TahminServisi().SinifSayilari();
            ozet.DorduncuBaslik = "Yüksek riskli üye";
            ozet.DorduncuDeger = siniflar.GetValueOrDefault(RiskSinifi.Yuksek).ToString(turkce);
            ozet.DorduncuAlt = "ML.NET tahmini";
            ozet.DorduncuSimge = "\uE7BA";
        }
        return ozet;
    }

    /// <summary>
    /// Son 12 ayın net tahsilatı (ödemeler eksi iadeler), eskiden yeniye.
    /// </summary>
    public List<AylikGelir> AylikGelirler()
    {
        Yetki.Denetle(Yetki.GelirGorebilir, "Gelir bilgisini görmek");
        DateTime buAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        DateTime ilkAy = buAy.AddMonths(-11);
        using SporSalonuContext db = new SporSalonuContext();
        var odemeler = db
            .Odemeler.AsNoTracking()
            .Where(o => o.Tarih >= ilkAy)
            .Select(o => new
            {
                o.Tarih.Year,
                o.Tarih.Month,
                o.Tutar,
                o.Tur,
            })
            .ToList();

        List<AylikGelir> aylar = new List<AylikGelir>();
        for (DateTime ay = ilkAy; ay <= buAy; ay = ay.AddMonths(1))
        {
            decimal net = odemeler
                .Where(o => o.Year == ay.Year && o.Month == ay.Month)
                .Sum(o => o.Tur == OdemeTuru.Iade ? -o.Tutar : o.Tutar);
            aylar.Add(new AylikGelir(ay.ToString("MMM yy", turkce), net));
        }
        return aylar;
    }
}

/// <summary>
/// Grafikte bir ay: "Oca 26" ve o ayın net tahsilatı.
/// </summary>
public record AylikGelir(string Ay, decimal Tutar);

/// <summary>
/// Panonun üst şeridi; Pano.html'deki ${...} alanları bu özelliklere bağlanır.
/// </summary>
public class PanoOzeti
{
    public string AktifUye { get; set; } = "";
    public string Bitecek { get; set; } = "";

    /// <summary>
    /// Şu an salonda bulunan kişi sayısı (üçüncü kutunun büyük sayısı).
    /// </summary>
    public string Salonda { get; set; } = "";

    /// <summary>
    /// Üçüncü kutunun alt yazısı, örneğin "bugün 14 giriş".
    /// </summary>
    public string BugunGiris { get; set; } = "";

    /// <summary>
    /// Dördüncü kutu rolüne göre değişir: Yönetici ve Resepsiyonda açık borç, Antrenörde yüksek riskli üye.
    /// </summary>
    public string DorduncuBaslik { get; set; } = "";
    public string DorduncuDeger { get; set; } = "";
    public string DorduncuAlt { get; set; } = "";

    /// <summary>
    /// Dördüncü kutunun Segoe MDL2 simgesi: ödeme kartı (açık borç) ya da uyarı (yüksek risk).
    /// </summary>
    public string DorduncuSimge { get; set; } = "";
}
