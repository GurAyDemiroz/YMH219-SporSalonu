using System.Diagnostics;
using System.Globalization;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Ödeme makbuzunu A5 boyutunda PDF olarak çizer ve Belgelerim\SporSalonu\Makbuzlar klasörüne kaydeder.
/// </summary>
/// <remarks>
/// DevExpress'in yazdırma çekirdeği (PrintingSystemBase + LinkBase) kullanılır: projeye ayrıca rapor ya da PDF
/// paketi eklenmez, bu kütüphaneler ızgara paketiyle zaten geliyor. Sayfa, link'in CreateDetailArea olayında
/// BrickGraphics'e yazı ve çizgi "tuğlaları" (brick) yerleştirilerek kurulur; ExportToPdf bu tuğlaları PDF'e yazar.
/// </remarks>
public static class MakbuzOlusturucu
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");
    private static readonly Color yaziRengi = Color.FromArgb(33, 37, 41);
    private static readonly Color solukRenk = Color.FromArgb(134, 142, 150);
    private static readonly Color vurguRengi = Color.FromArgb(18, 184, 134);
    private static readonly Color iadeRengi = Color.FromArgb(224, 49, 49);
    private const string yaziTipi = "Segoe UI";

    /// <summary>
    /// Makbuzların kaydedildiği klasör: Belgelerim\SporSalonu\Makbuzlar.
    /// </summary>
    public static string Klasor =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "SporSalonu",
            "Makbuzlar"
        );

    /// <summary>
    /// Makbuzu PDF olarak kaydeder; aynı numaralı eski dosyanın üzerine yazar.
    /// </summary>
    /// <returns>Kaydedilen dosyanın tam yolu.</returns>
    public static string Olustur(MakbuzBilgisi makbuz)
    {
        Directory.CreateDirectory(Klasor);
        string yol = Path.Combine(Klasor, makbuz.MakbuzNo + ".pdf");

        using PrintingSystemBase ps = new PrintingSystemBase();
        LinkBase link = new LinkBase(ps)
        {
            PaperKind = DXPaperKind.A5,
            Margins = new DXMargins(50, 50, 50, 50),
        };
        link.CreateDetailArea += (s, e) => Ciz(e.Graph, makbuz);
        link.CreateDocument();
        ps.ExportToPdf(yol, new PdfExportOptions { DocumentOptions = { Title = makbuz.MakbuzNo } });
        return yol;
    }

    /// <summary>
    /// Makbuzu oluşturur ve Windows'un varsayılan PDF görüntüleyicisiyle açar.
    /// </summary>
    /// <returns>Kaydedilen dosyanın tam yolu.</returns>
    public static string OlusturVeAc(MakbuzBilgisi makbuz)
    {
        string yol = Olustur(makbuz);
        // UseShellExecute: dosyayı çalıştırmak yerine uzantısına bağlı programla (Edge, Acrobat…) açar.
        Process.Start(new ProcessStartInfo(yol) { UseShellExecute = true });
        return yol;
    }

    /// <summary>
    /// Makbuzun bütün öğelerini yukarıdan aşağı çizer.
    /// </summary>
    private static void Ciz(BrickGraphics g, MakbuzBilgisi m)
    {
        float genislik = g.ClientPageSize.Width;
        float y = 0;
        g.BackColor = Color.Transparent;

        // Başlık: solda salon adı, sağda makbuzun türü.
        Yaz(g, Ayarlar.SalonAdi, 0, y, genislik / 2, 28, 15, DXFontStyle.Bold, yaziRengi);
        Yaz(
            g,
            m.Iade ? "İADE MAKBUZU" : "ÖDEME MAKBUZU",
            genislik / 2,
            y + 4,
            genislik / 2,
            24,
            11,
            DXFontStyle.Bold,
            m.Iade ? iadeRengi : vurguRengi,
            DXStringAlignment.Far
        );
        y += 32;
        Yaz(g, m.MakbuzNo, 0, y, genislik / 2, 18, 9, DXFontStyle.Regular, solukRenk);
        Yaz(
            g,
            m.Tarih.ToString("dd.MM.yyyy HH:mm", turkce),
            genislik / 2,
            y,
            genislik / 2,
            18,
            9,
            DXFontStyle.Regular,
            solukRenk,
            DXStringAlignment.Far
        );
        y += 26;
        g.DrawLine(new PointF(0, y), new PointF(genislik, y), solukRenk, 1);
        y += 14;

        // Bilgi satırları: solda etiket, sağda değer.
        List<(string Etiket, string Deger)> satirlar = new List<(string, string)>
        {
            ("Üye", m.UyeAdi),
            ("Üye no", m.UyeNo),
            ("Paket", m.PaketAdi),
            ("Dönem", m.Donem),
            ("Paket fiyatı", Para(m.PaketFiyati)),
            ("Ödeme yöntemi", m.Yontem),
        };
        if (!string.IsNullOrWhiteSpace(m.Aciklama))
            satirlar.Add(("Açıklama", m.Aciklama));
        foreach ((string etiket, string deger) in satirlar)
        {
            Yaz(g, etiket, 0, y, 120, 20, 10, DXFontStyle.Regular, solukRenk);
            Yaz(g, deger, 120, y, genislik - 120, 20, 10, DXFontStyle.Regular, yaziRengi);
            y += 22;
        }

        // Tutar kutusu.
        y += 10;
        g.DrawRect(
            new RectangleF(0, y, genislik, 56),
            BorderSide.All,
            Color.FromArgb(248, 249, 250),
            Color.FromArgb(222, 226, 230)
        );
        Yaz(
            g,
            m.Iade ? "İade edilen tutar" : "Alınan tutar",
            12,
            y + 18,
            160,
            20,
            10,
            DXFontStyle.Regular,
            solukRenk
        );
        Yaz(
            g,
            (m.Iade ? "−" : "") + Para(m.Tutar),
            genislik / 2,
            y + 12,
            genislik / 2 - 12,
            32,
            18,
            DXFontStyle.Bold,
            m.Iade ? iadeRengi : yaziRengi,
            DXStringAlignment.Far
        );
        y += 66;

        string kalan =
            m.KalanBorc > 0 ? "Kalan borç: " + Para(m.KalanBorc) : "Üyeliğin borcu kalmadı.";
        Yaz(
            g,
            kalan,
            0,
            y,
            genislik,
            20,
            10,
            DXFontStyle.Bold,
            m.KalanBorc > 0 ? iadeRengi : vurguRengi,
            DXStringAlignment.Far
        );
        y += 60;

        // İmza alanı ve dipnot.
        g.DrawLine(
            new PointF(genislik - 180, y),
            new PointF(genislik, y),
            Color.FromArgb(173, 181, 189),
            1
        );
        Yaz(
            g,
            "Teslim alan",
            genislik - 180,
            y + 4,
            180,
            18,
            9,
            DXFontStyle.Regular,
            solukRenk,
            DXStringAlignment.Center
        );
        y += 40;
        Yaz(
            g,
            "Bu makbuz Spor Salonu Yönetim Sistemi programıyla oluşturulmuştur.",
            0,
            y,
            genislik,
            16,
            8,
            DXFontStyle.Italic,
            solukRenk,
            DXStringAlignment.Center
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

    /// <summary>
    /// Tutarı Türkçe biçimde yazar, örneğin 12500 → "12.500 ₺".
    /// </summary>
    private static string Para(decimal tutar)
    {
        return tutar.ToString("N0", turkce) + " ₺";
    }
}
