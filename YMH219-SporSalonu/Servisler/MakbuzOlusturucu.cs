using System.Diagnostics;
using System.Drawing.Printing;
using System.Globalization;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Ödeme makbuzunu A5 boyutunda PDF olarak çizer ve Belgelerim\SporSalonu\Makbuzlar klasörüne kaydeder.
/// </summary>
/// <remarks>
/// Sayfa .NET'in PrintDocument'ıyla (GDI+) çizilir (<see cref="BaskiBelgesi"/>); PDF'i Windows'la gelen
/// "Microsoft Print to PDF" yazıcısı, dosya adı sormadan yazar. Ek paket yok. Makbuz tek parça, A5'e sığar.
/// </remarks>
public static class MakbuzOlusturucu
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");
    private static readonly Color yaziRengi = BaskiBelgesi.YaziRengi;
    private static readonly Color solukRenk = BaskiBelgesi.SolukRenk;
    private static readonly Color vurguRengi = Color.FromArgb(18, 184, 134);
    private static readonly Color iadeRengi = Color.FromArgb(224, 49, 49);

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
    /// <exception cref="IOException">PDF yazıcısı yok ya da dosya yazılamadı.</exception>
    public static string Olustur(MakbuzBilgisi makbuz)
    {
        Directory.CreateDirectory(Klasor);
        string yol = Path.Combine(Klasor, makbuz.MakbuzNo + ".pdf");

        using BaskiBelgesi belge = new BaskiBelgesi(
            makbuz.MakbuzNo,
            PaperKind.A5,
            false,
            new Margins(50, 50, 50, 50),
            false,
            // Tek parça; yüksekliği sayfalamada önemsiz, makbuz her durumda tek sayfadır.
            (olcer, genislik) =>
                new List<BaskiBelgesi.Parca>
                {
                    new BaskiBelgesi.Parca(0, (g, y) => Ciz(g, makbuz, genislik)),
                }
        );
        belge.PdfKaydet(yol);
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
    private static void Ciz(Graphics g, MakbuzBilgisi m, float genislik)
    {
        float y = 0;

        // Başlık: solda salon adı, sağda makbuzun türü.
        Yaz(g, Ayarlar.SalonAdi, 0, y, genislik / 2, 28, 15, FontStyle.Bold, yaziRengi);
        Yaz(
            g,
            m.Iade ? "İADE MAKBUZU" : "ÖDEME MAKBUZU",
            genislik / 2,
            y + 4,
            genislik / 2,
            24,
            11,
            FontStyle.Bold,
            m.Iade ? iadeRengi : vurguRengi,
            StringAlignment.Far
        );
        y += 32;
        Yaz(g, m.MakbuzNo, 0, y, genislik / 2, 18, 9, FontStyle.Regular, solukRenk);
        Yaz(
            g,
            m.Tarih.ToString("dd.MM.yyyy HH:mm", turkce),
            genislik / 2,
            y,
            genislik / 2,
            18,
            9,
            FontStyle.Regular,
            solukRenk,
            StringAlignment.Far
        );
        y += 26;
        BaskiBelgesi.Cizgi(g, 0, y, genislik, y, solukRenk);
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
            Yaz(g, etiket, 0, y, 120, 20, 10, FontStyle.Regular, solukRenk);
            Yaz(g, deger, 120, y, genislik - 120, 20, 10, FontStyle.Regular, yaziRengi);
            y += 22;
        }

        // Tutar kutusu.
        y += 10;
        BaskiBelgesi.Kutu(
            g,
            new RectangleF(0, y, genislik, 56),
            BaskiBelgesi.SatirZemini,
            BaskiBelgesi.CizgiRengi,
            true
        );
        Yaz(
            g,
            m.Iade ? "İade edilen tutar" : "Alınan tutar",
            12,
            y + 18,
            160,
            20,
            10,
            FontStyle.Regular,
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
            FontStyle.Bold,
            m.Iade ? iadeRengi : yaziRengi,
            StringAlignment.Far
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
            FontStyle.Bold,
            m.KalanBorc > 0 ? iadeRengi : vurguRengi,
            StringAlignment.Far
        );
        y += 60;

        // İmza alanı ve dipnot.
        BaskiBelgesi.Cizgi(g, genislik - 180, y, genislik, y, Color.FromArgb(173, 181, 189));
        Yaz(
            g,
            "Teslim alan",
            genislik - 180,
            y + 4,
            180,
            18,
            9,
            FontStyle.Regular,
            solukRenk,
            StringAlignment.Center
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
            FontStyle.Italic,
            solukRenk,
            StringAlignment.Center
        );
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

    /// <summary>
    /// Tutarı Türkçe biçimde yazar, örneğin 12500 → "12.500 ₺".
    /// </summary>
    private static string Para(decimal tutar)
    {
        return tutar.ToString("N0", turkce) + " ₺";
    }
}
