using System.Diagnostics;
using System.Globalization;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Üye listesini A4 yatay sayfalara tablo olarak çizer ve Belgelerim\SporSalonu\Listeler klasörüne PDF kaydeder.
/// </summary>
/// <remarks>
/// Makbuzdaki yol kullanılır (<see cref="MakbuzOlusturucu"/>): PrintingSystemBase + LinkBase, ek paket yok.
/// Bu kez belgenin bölümleri ayrı olaylarda çizilir: başlık bir kez (ReportHeader), sütun adları her sayfanın
/// üstünde (DetailHeader), satırlar (Detail) ve sayfa numarası (MarginalFooter). Satırlar sayfaya sığmayınca
/// yazdırma çekirdeği sonraki sayfaya kendisi taşır.
/// </remarks>
public static class UyeListesiPdf
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");
    private static readonly Color yaziRengi = Color.FromArgb(33, 37, 41);
    private static readonly Color solukRenk = Color.FromArgb(134, 142, 150);
    private static readonly Color cizgiRengi = Color.FromArgb(222, 226, 230);
    private static readonly Color baslikZemini = Color.FromArgb(241, 243, 245);
    private static readonly Color satirZemini = Color.FromArgb(248, 249, 250);
    private const string yaziTipi = "Segoe UI";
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
    public static string Olustur(IReadOnlyList<UyeKarti> kartlar, string suzgec)
    {
        Directory.CreateDirectory(Klasor);
        DateTime simdi = DateTime.Now;
        string yol = Path.Combine(Klasor, $"uye-listesi-{simdi:yyyy-MM-dd-HHmmss}.pdf");

        using PrintingSystemBase ps = new PrintingSystemBase();
        LinkBase link = new LinkBase(ps)
        {
            PaperKind = DXPaperKind.A4,
            Landscape = true,
            Margins = new DXMargins(40, 40, 40, 50),
        };
        link.CreateReportHeaderArea += (s, e) => BaslikCiz(e.Graph, kartlar, suzgec, simdi);
        link.CreateDetailHeaderArea += (s, e) => SutunAdlariniCiz(e.Graph);
        link.CreateDetailArea += (s, e) => SatirlariCiz(e.Graph, kartlar);
        link.CreateMarginalFooterArea += (s, e) => AltBilgiCiz(e.Graph);
        link.CreateDocument();
        ps.ExportToPdf(yol, new PdfExportOptions { DocumentOptions = { Title = "Üye listesi" } });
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
    /// İlk sayfanın başı: salon adı, belge adı, oluşturma zamanı, süzgeç ve durumlara göre sayılar.
    /// </summary>
    private static void BaslikCiz(
        BrickGraphics g,
        IReadOnlyList<UyeKarti> kartlar,
        string suzgec,
        DateTime simdi
    )
    {
        float genislik = g.ClientPageSize.Width;
        g.BackColor = Color.Transparent;

        Yaz(g, Ayarlar.SalonAdi, 0, 0, genislik / 2, 28, 15, DXFontStyle.Bold, yaziRengi);
        Yaz(
            g,
            "ÜYE LİSTESİ",
            genislik / 2,
            4,
            genislik / 2,
            24,
            11,
            DXFontStyle.Bold,
            yaziRengi,
            DXStringAlignment.Far
        );
        Yaz(g, suzgec, 0, 32, genislik / 2, 18, 9, DXFontStyle.Regular, solukRenk);
        Yaz(
            g,
            simdi.ToString("dd.MM.yyyy HH:mm", turkce),
            genislik / 2,
            32,
            genislik / 2,
            18,
            9,
            DXFontStyle.Regular,
            solukRenk,
            DXStringAlignment.Far
        );

        // Durumlara göre sayılar: "120 üye · Aktif 84 · Süresi doldu 20 · …" (yalnız listede olan durumlar).
        IEnumerable<string> dagilim = kartlar
            .GroupBy(k => k.Durum)
            .OrderByDescending(grup => grup.Count())
            .Select(grup => $"{grup.Key} {grup.Count()}");
        string ozet = string.Join(" · ", new[] { $"{kartlar.Count} üye" }.Concat(dagilim));
        Yaz(g, ozet, 0, 52, genislik * 0.6f, 18, 9, DXFontStyle.Bold, yaziRengi);
        Yaz(
            g,
            "Kişisel veri içerir; salon dışına verilmez.",
            genislik * 0.6f,
            52,
            genislik * 0.4f,
            18,
            8,
            DXFontStyle.Italic,
            solukRenk,
            DXStringAlignment.Far
        );
        g.DrawLine(new PointF(0, 78), new PointF(genislik, 78), cizgiRengi, 1);
        // Başlıkla tablo arasında boşluk kalsın diye görünmez bir alt sınır.
        g.DrawEmptyBrick(new RectangleF(0, 78, genislik, 12));
    }

    /// <summary>
    /// Sütun adları; DetailHeader bölümü olduğu için her sayfanın üstünde yinelenir.
    /// </summary>
    private static void SutunAdlariniCiz(BrickGraphics g)
    {
        float genislik = g.ClientPageSize.Width;
        g.DrawRect(
            new RectangleF(0, 0, genislik, satirBoyu),
            BorderSide.Bottom,
            baslikZemini,
            cizgiRengi
        );
        float x = 0;
        foreach (var sutun in sutunlar)
        {
            float en = genislik * sutun.Pay;
            Yaz(g, sutun.Baslik, x + 6, 0, en - 6, satirBoyu, 9, DXFontStyle.Bold, solukRenk);
            x += en;
        }
    }

    /// <summary>
    /// Her kart için bir satır; okunması kolay olsun diye çift satırların zemini hafif gri.
    /// </summary>
    private static void SatirlariCiz(BrickGraphics g, IReadOnlyList<UyeKarti> kartlar)
    {
        float genislik = g.ClientPageSize.Width;
        float y = 0;
        for (int i = 0; i < kartlar.Count; i++)
        {
            g.DrawRect(
                new RectangleF(0, y, genislik, satirBoyu),
                BorderSide.Bottom,
                i % 2 == 1 ? satirZemini : Color.White,
                cizgiRengi
            );
            float x = 0;
            foreach (var sutun in sutunlar)
            {
                float en = genislik * sutun.Pay;
                Yaz(
                    g,
                    sutun.Deger(kartlar[i]),
                    x + 6,
                    y,
                    en - 6,
                    satirBoyu,
                    9,
                    DXFontStyle.Regular,
                    yaziRengi
                );
                x += en;
            }
            y += satirBoyu;
        }
        if (kartlar.Count == 0)
            Yaz(
                g,
                "Bu süzgeçle eşleşen üye yok.",
                0,
                8,
                genislik,
                satirBoyu,
                10,
                DXFontStyle.Italic,
                solukRenk,
                DXStringAlignment.Center
            );
    }

    /// <summary>
    /// Her sayfanın altı: ortada "Sayfa 2 / 5".
    /// </summary>
    /// <remarks>
    /// Sayfa numarası çizim anında bilinmez; PageInfoBrick, sayfalar dizildikten sonra doldurulur.
    /// </remarks>
    private static void AltBilgiCiz(BrickGraphics g)
    {
        float genislik = g.ClientPageSize.Width;
        g.Font = new DXFont(yaziTipi, 8, DXFontStyle.Regular);
        g.StringFormat = new BrickStringFormat(DXStringAlignment.Center, DXStringAlignment.Center);
        g.DrawPageInfo(
            PageInfo.NumberOfTotal,
            "Sayfa {0} / {1}",
            solukRenk,
            new RectangleF(0, 0, genislik, 18),
            BorderSide.None
        );
    }

    /// <summary>
    /// Verilen dikdörtgene tek satır yazı yerleştirir.
    /// </summary>
    private static void Yaz(
        BrickGraphics g,
        string metin,
        float x,
        float y,
        float en,
        float boy,
        float punto,
        DXFontStyle stil,
        Color renk,
        DXStringAlignment hiza = DXStringAlignment.Near
    )
    {
        g.Font = new DXFont(yaziTipi, punto, stil);
        g.StringFormat = new BrickStringFormat(hiza, DXStringAlignment.Center);
        g.DrawString(metin, renk, new RectangleF(x, y, en, boy), BorderSide.None);
    }
}
