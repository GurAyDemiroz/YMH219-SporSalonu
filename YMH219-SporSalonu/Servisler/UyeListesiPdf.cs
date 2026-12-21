using System.Diagnostics;
using System.Drawing.Printing;
using System.Globalization;
using Parca = YMH219_SporSalonu.Servisler.BaskiBelgesi.Parca;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Üye listesini A4 yatay sayfalara tablo olarak çizer ve Belgelerim\SporSalonu\Listeler klasörüne PDF kaydeder.
/// </summary>
/// <remarks>
/// Makbuzdaki yol kullanılır (<see cref="MakbuzOlusturucu"/>): PrintDocument + "Microsoft Print to PDF", ek paket
/// yok. Belge parçalardan kurulur: başlık bir kez, sütun adları, her üye için bir satır. Satırlar sayfaya sığmayınca
/// <see cref="BaskiBelgesi"/> sonraki sayfaya geçirir, sütun adlarını o sayfanın başında yineler ve her sayfanın
/// altına "Sayfa 2 / 5" yazar.
/// </remarks>
public static class UyeListesiPdf
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");
    private static readonly Color yaziRengi = BaskiBelgesi.YaziRengi;
    private static readonly Color solukRenk = BaskiBelgesi.SolukRenk;
    private static readonly Color cizgiRengi = BaskiBelgesi.CizgiRengi;
    private static readonly Color baslikZemini = BaskiBelgesi.BaslikZemini;
    private static readonly Color satirZemini = BaskiBelgesi.SatirZemini;
    private const float satirBoyu = 22;

    /// <summary>
    /// Tablonun sütunları: başlık, sayfa genişliğindeki payı ve karttan okunan değer.
    /// </summary>
    private static readonly (string Baslik, float Pay, Func<UyeKarti, string> Deger)[] sutunlar =
    {
        ("Üye no", 0.08f, k => k.UyeNo),
        ("Ad soyad", 0.21f, k => k.AdSoyad),
        ("Telefon", 0.13f, k => k.Telefon),
        ("Paket", 0.19f, k => k.PaketAdi),
        ("Bitiş", 0.15f, k => k.BitisBilgisi),
        ("Kalan", 0.13f, k => k.KalanYazisi),
        ("Durum", 0.11f, k => k.Durum),
    };

    /// <summary>
    /// Listelerin kaydedildiği klasör: Belgelerim\SporSalonu\Listeler.
    /// </summary>
    public static string Klasor =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "SporSalonu",
            "Listeler"
        );

    /// <summary>
    /// Verilen kartları PDF olarak kaydeder. Dosya adı oluşturma saatini taşır, eski listelerin üzerine yazılmaz.
    /// </summary>
    /// <param name="kartlar">Listede o an görünen kartlar (arama ve süzgeç uygulanmış).</param>
    /// <param name="suzgec">Başlığın altında yazacak süzgeç açıklaması, örneğin "Durum: Aktif".</param>
    /// <returns>Kaydedilen dosyanın tam yolu.</returns>
    /// <exception cref="IOException">PDF yazıcısı yok ya da dosya yazılamadı.</exception>
    public static string Olustur(IReadOnlyList<UyeKarti> kartlar, string suzgec)
    {
        Directory.CreateDirectory(Klasor);
        DateTime simdi = DateTime.Now;
        string yol = Path.Combine(Klasor, $"uye-listesi-{simdi:yyyy-MM-dd-HHmmss}.pdf");

        using BaskiBelgesi belge = new BaskiBelgesi(
            "Üye listesi",
            PaperKind.A4,
            true,
            new Margins(40, 40, 40, 50),
            true,
            (olcer, genislik) => Parcalar(kartlar, suzgec, simdi, genislik)
        );
        belge.PdfKaydet(yol);
        return yol;
    }

    /// <summary>
    /// Listeyi oluşturur ve Windows'un varsayılan PDF görüntüleyicisiyle açar.
    /// </summary>
    /// <returns>Kaydedilen dosyanın tam yolu.</returns>
    public static string OlusturVeAc(IReadOnlyList<UyeKarti> kartlar, string suzgec)
    {
        string yol = Olustur(kartlar, suzgec);
        Process.Start(new ProcessStartInfo(yol) { UseShellExecute = true });
        return yol;
    }

    /// <summary>
    /// Belgenin parçaları: başlık, sütun adları ve her kart için bir satır (liste boşsa bir ileti).
    /// </summary>
    private static List<Parca> Parcalar(
        IReadOnlyList<UyeKarti> kartlar,
        string suzgec,
        DateTime simdi,
        float genislik
    )
    {
        // Başlıkla tablo arasında 12 birim boşluk kalır (çizgi 78'de, parça 90 boyunda).
        List<Parca> parcalar = new List<Parca>
        {
            new Parca(90, (g, y) => BaslikCiz(g, y, kartlar, suzgec, simdi, genislik)),
        };
        Parca sutunAdlari = new Parca(
            satirBoyu,
            (g, y) => SutunAdlariniCiz(g, y, genislik),
            SonrakiyleKalsin: true
        );
        parcalar.Add(sutunAdlari);
        for (int i = 0; i < kartlar.Count; i++)
        {
            UyeKarti kart = kartlar[i];
            bool cift = i % 2 == 1;
            parcalar.Add(
                new Parca(satirBoyu, (g, y) => SatiriCiz(g, kart, cift, y, genislik), sutunAdlari)
            );
        }
        if (kartlar.Count == 0)
            parcalar.Add(
                new Parca(satirBoyu + 8, (g, y) =>
                    Yaz(
                        g,
                        "Bu süzgeçle eşleşen üye yok.",
                        0,
                        y + 8,
                        genislik,
                        satirBoyu,
                        10,
                        FontStyle.Italic,
                        solukRenk,
                        StringAlignment.Center
                    )
                )
            );
        return parcalar;
    }

    /// <summary>
    /// İlk sayfanın başı: salon adı, belge adı, oluşturma zamanı, süzgeç ve durumlara göre sayılar.
    /// </summary>
    private static void BaslikCiz(
        Graphics g,
        float y,
        IReadOnlyList<UyeKarti> kartlar,
        string suzgec,
        DateTime simdi,
        float genislik
    )
    {
        Yaz(g, Ayarlar.SalonAdi, 0, y, genislik / 2, 28, 15, FontStyle.Bold, yaziRengi);
        Yaz(
            g,
            "ÜYE LİSTESİ",
            genislik / 2,
            y + 4,
            genislik / 2,
            24,
            11,
            FontStyle.Bold,
            yaziRengi,
            StringAlignment.Far
        );
        Yaz(g, suzgec, 0, y + 32, genislik / 2, 18, 9, FontStyle.Regular, solukRenk);
        Yaz(
            g,
            simdi.ToString("dd.MM.yyyy HH:mm", turkce),
            genislik / 2,
            y + 32,
            genislik / 2,
            18,
            9,
            FontStyle.Regular,
            solukRenk,
            StringAlignment.Far
        );

        // Durumlara göre sayılar: "120 üye · Aktif 84 · Süresi doldu 20 · …" (yalnız listede olan durumlar).
        IEnumerable<string> dagilim = kartlar
            .GroupBy(k => k.Durum)
            .OrderByDescending(grup => grup.Count())
            .Select(grup => $"{grup.Key} {grup.Count()}");
        string ozet = string.Join(" · ", new[] { $"{kartlar.Count} üye" }.Concat(dagilim));
        Yaz(g, ozet, 0, y + 52, genislik * 0.6f, 18, 9, FontStyle.Bold, yaziRengi);
        Yaz(
            g,
            "Kişisel veri içerir; salon dışına verilmez.",
            genislik * 0.6f,
            y + 52,
            genislik * 0.4f,
            18,
            8,
            FontStyle.Italic,
            solukRenk,
            StringAlignment.Far
        );
        BaskiBelgesi.Cizgi(g, 0, y + 78, genislik, y + 78, cizgiRengi);
    }

    /// <summary>
    /// Sütun adları; satırların başlığı olduğu için her sayfanın üstünde yinelenir.
    /// </summary>
    private static void SutunAdlariniCiz(Graphics g, float y, float genislik)
    {
        BaskiBelgesi.Kutu(g, new RectangleF(0, y, genislik, satirBoyu), baslikZemini, cizgiRengi);
        float x = 0;
        foreach (var sutun in sutunlar)
        {
            float en = genislik * sutun.Pay;
            Yaz(g, sutun.Baslik, x + 6, y, en - 6, satirBoyu, 9, FontStyle.Bold, solukRenk);
            x += en;
        }
    }

    /// <summary>
    /// Bir kartın satırı; okunması kolay olsun diye çift satırların zemini hafif gri.
    /// </summary>
    private static void SatiriCiz(Graphics g, UyeKarti kart, bool cift, float y, float genislik)
    {
        BaskiBelgesi.Kutu(
            g,
            new RectangleF(0, y, genislik, satirBoyu),
            cift ? satirZemini : Color.White,
            cizgiRengi
        );
        float x = 0;
        foreach (var sutun in sutunlar)
        {
            float en = genislik * sutun.Pay;
            Yaz(g, sutun.Deger(kart), x + 6, y, en - 6, satirBoyu, 9, FontStyle.Regular, yaziRengi);
            x += en;
        }
    }

    /// <summary>
    /// Verilen dikdörtgene yazı yerleştirir (<see cref="BaskiBelgesi.Yaz"/>).
    /// </summary>
    private static void Yaz(
        Graphics g,
        string metin,
        float x,
        float y,
        float en,
        float boy,
        float punto,
        FontStyle stil,
        Color renk,
        StringAlignment hiza = StringAlignment.Near
    ) => BaskiBelgesi.Yaz(g, metin, x, y, en, boy, punto, stil, renk, hiza);
}
