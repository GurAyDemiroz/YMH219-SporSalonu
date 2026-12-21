using System.Drawing.Printing;
using System.Drawing.Text;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Program, makbuz ve üye listesi baskısının ortak kısmı: belgeyi parçalara bölüp sayfalara dizer, her sayfayı
/// çizer, istenirse altına "Sayfa 1 / 2" yazar. Çizim .NET'in PrintDocument'ı (GDI+) ile yapılır; birim 1/100 inç.
/// </summary>
/// <remarks>
/// Belge, yüksekliği bilinen parçaların (başlık, tablo satırı, paragraf) sırasıdır. Sayfaya sığmayan parça sonraki
/// sayfaya geçer; parçanın <see cref="Parca.Ust"/> başlığı varsa (tablonun sütun adları) yeni sayfanın başında
/// yinelenir. Parçalar ilk sayfa çizilirken ölçülür; önizlemeden sonra yazdırılınca baştan ölçülür.
/// </remarks>
internal sealed class BaskiBelgesi : PrintDocument
{
    /// <summary>Windows'la gelen PDF yazıcısı.</summary>
    public const string PdfYazicisi = "Microsoft Print to PDF";

    public static readonly Color YaziRengi = Color.FromArgb(33, 37, 41);
    public static readonly Color SolukRenk = Color.FromArgb(134, 142, 150);
    public static readonly Color CizgiRengi = Color.FromArgb(222, 226, 230);
    public static readonly Color BaslikZemini = Color.FromArgb(241, 243, 245);
    public static readonly Color SatirZemini = Color.FromArgb(248, 249, 250);
    private const string yaziTipi = "Segoe UI";

    /// <summary>Belgenin bir parçası.</summary>
    /// <param name="Boy">Yükseklik (1/100 inç).</param>
    /// <param name="Ciz">Parçayı verilen y'den başlayarak çizer; <see langword="null"/> ise boşluktur, sayfa başında atlanır.</param>
    /// <param name="Ust">Parça yeni sayfaya geçerse önce çizilecek başlık (tablonun sütun adları).</param>
    /// <param name="SonrakiyleKalsin">Başlık gibi: sayfanın dibinde tek başına kalmasın, sonraki parçayla geçsin.</param>
    public sealed record Parca(
        float Boy,
        Action<Graphics, float>? Ciz,
        Parca? Ust = null,
        bool SonrakiyleKalsin = false
    );

    private readonly PaperKind kagit;
    private readonly bool sayfaNumarasi;
    private readonly Func<Graphics, float, List<Parca>> parcalariKur;
    private List<List<Parca>>? sayfalar;
    private int sayfa;
    private bool onizleme;

    /// <param name="ad">Yazıcı kuyruğunda görünen ad.</param>
    /// <param name="kenarlar">Kenar boşlukları (1/100 inç).</param>
    /// <param name="parcalariKur">Ölçüm için çizim yüzeyini ve sayfanın yazı genişliğini alıp parçaları verir.</param>
    public BaskiBelgesi(
        string ad,
        PaperKind kagit,
        bool yatay,
        Margins kenarlar,
        bool sayfaNumarasi,
        Func<Graphics, float, List<Parca>> parcalariKur
    )
    {
        this.kagit = kagit;
        this.sayfaNumarasi = sayfaNumarasi;
        this.parcalariKur = parcalariKur;
        DocumentName = ad;
        DefaultPageSettings.Landscape = yatay;
        DefaultPageSettings.Margins = kenarlar;
        DefaultPageSettings.PaperSize = KagitBul();
    }

    /// <summary>
    /// Belgeyi "Microsoft Print to PDF" yazıcısıyla, dosya adı sormadan verilen yola yazar.
    /// </summary>
    /// <exception cref="IOException">PDF yazıcısı yok, dosya yazılamadı ya da zamanında oluşmadı.</exception>
    public void PdfKaydet(string yol)
    {
        if (!PrinterSettings.InstalledPrinters.Cast<string>().Contains(PdfYazicisi))
            throw new IOException(
                "Bilgisayarda \"Microsoft Print to PDF\" yazıcısı yok. Windows Ayarlar > Yazıcılar ve "
                    + "tarayıcılar bölümünden eklenebilir."
            );
        // Aynı adlı eski dosya başka programda açıksa burada IOException çıkar, kullanıcıya gösterilir.
        File.Delete(yol);

        PrinterSettings.PrinterName = PdfYazicisi;
        PrinterSettings.PrintToFile = true;
        PrinterSettings.PrintFileName = yol;
        DefaultPageSettings.PaperSize = KagitBul();
        // Standart denetleyici "Yazdırılıyor…" penceresini açmaz.
        PrintController = new StandardPrintController();
        try
        {
            Print();
        }
        catch (InvalidPrinterException ex)
        {
            throw new IOException("PDF yazıcısına ulaşılamadı: " + ex.Message, ex);
        }
        DosyayiBekle(yol);
    }

    protected override void OnBeginPrint(PrintEventArgs e)
    {
        sayfalar = null;
        sayfa = 0;
        onizleme = e.PrintAction == PrintAction.PrintToPreview;
        base.OnBeginPrint(e);
    }

    protected override void OnPrintPage(PrintPageEventArgs e)
    {
        base.OnPrintPage(e);
        Graphics g = e.Graphics!;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        // Önizlemede (0, 0) kâğıdın köşesidir; yazıcıda basılabilir alanın köşesi, o yüzden yazıcının
        // basamadığı kenar düşülür. Sonra bütün çizim kenar boşluğunun içinden, (0, 0)'dan başlar.
        float x = e.MarginBounds.Left - (onizleme ? 0 : e.PageSettings.HardMarginX);
        float y = e.MarginBounds.Top - (onizleme ? 0 : e.PageSettings.HardMarginY);
        g.TranslateTransform(x, y);
        float genislik = e.MarginBounds.Width;
        float yukseklik = e.MarginBounds.Height;

        sayfalar ??= Sayfala(parcalariKur(g, genislik), yukseklik);
        float iy = 0;
        foreach (Parca parca in sayfalar[sayfa])
        {
            parca.Ciz?.Invoke(g, iy);
            iy += parca.Boy;
        }
        if (sayfaNumarasi)
            Yaz(
                g,
                $"Sayfa {sayfa + 1} / {sayfalar.Count}",
                0,
                yukseklik + (e.PageSettings.Margins.Bottom - 18) / 2f,
                genislik,
                18,
                8,
                FontStyle.Regular,
                SolukRenk,
                StringAlignment.Center
            );

        sayfa++;
        e.HasMorePages = sayfa < sayfalar.Count;
    }

    /// <summary>
    /// Parçaları sayfalara dağıtır. Sığmayan parça yeni sayfaya geçer, varsa başlığı önüne konur.
    /// </summary>
    private static List<List<Parca>> Sayfala(List<Parca> parcalar, float yukseklik)
    {
        List<List<Parca>> sonuc = new List<List<Parca>> { new List<Parca>() };
        float y = 0;
        for (int i = 0; i < parcalar.Count; i++)
        {
            Parca parca = parcalar[i];
            List<Parca> sayfa = sonuc[^1];
            if (parca.Ciz == null && sayfa.Count == 0)
                continue;

            // Başlık, arkasından gelen parçalarla birlikte sığmalı.
            float gereken = 0;
            for (int j = i; j < parcalar.Count; j++)
            {
                gereken += parcalar[j].Boy;
                if (!parcalar[j].SonrakiyleKalsin)
                    break;
            }
            if (y + gereken > yukseklik && sayfa.Count > 0)
            {
                if (parca.Ciz == null)
                    continue;
                sayfa = new List<Parca>();
                sonuc.Add(sayfa);
                y = 0;
                if (parca.Ust != null)
                {
                    sayfa.Add(parca.Ust);
                    y += parca.Ust.Boy;
                }
            }
            sayfa.Add(parca);
            y += parca.Boy;
        }
        return sonuc;
    }

    /// <summary>
    /// Verilen dikdörtgene yazı yerleştirir. Kutu tek satırlıksa yazı kaydırılmaz, sığmayanı "…" ile kesilir;
    /// iki satır alacak kadar yüksekse alt satıra kayar.
    /// </summary>
    /// <remarks>
    /// Tek satırlık kutuda LineLimit kullanılmaz: 12 punto kalın yazının satırı (~22,2) 22 birimlik kutuyu az
    /// aştığında LineLimit satırı hiç çizmiyordu (önizlemede üye adı görünmedi).
    /// </remarks>
    /// <returns>Dikdörtgenin alt kenarı (sonraki satırın y'si).</returns>
    public static float Yaz(
        Graphics g,
        string metin,
        float x,
        float y,
        float en,
        float boy,
        float punto,
        FontStyle stil,
        Color renk,
        StringAlignment hiza = StringAlignment.Near,
        StringAlignment dikey = StringAlignment.Center
    )
    {
        using Font yazi = new Font(yaziTipi, punto, stil);
        using SolidBrush firca = new SolidBrush(renk);
        using StringFormat bicim = Bicim(hiza, dikey);
        if (boy < 2 * yazi.GetHeight(g))
            bicim.FormatFlags = StringFormatFlags.NoWrap;
        g.DrawString(metin, yazi, firca, new RectangleF(x, y, en, boy), bicim);
        return y + boy;
    }

    /// <summary>
    /// Yazının verilen genişlikte kaç birim yükseklik tuttuğunu ölçer (alt satıra kayan yazı dahil).
    /// </summary>
    public static float Olc(
        Graphics g,
        string metin,
        float en,
        float punto,
        FontStyle stil = FontStyle.Regular
    )
    {
        using Font yazi = new Font(yaziTipi, punto, stil);
        using StringFormat bicim = Bicim(StringAlignment.Near, StringAlignment.Near);
        return g.MeasureString(metin, yazi, new SizeF(en, 100000), bicim).Height;
    }

    /// <summary>
    /// Dikdörtgeni zemin rengiyle boyar; altına (ya da <paramref name="cerceve"/> ise dört yanına) çizgi çeker.
    /// </summary>
    public static void Kutu(
        Graphics g,
        RectangleF r,
        Color zemin,
        Color cizgi,
        bool cerceve = false
    )
    {
        using (SolidBrush firca = new SolidBrush(zemin))
            g.FillRectangle(firca, r);
        if (cerceve)
            Cizgi(g, r.Left, r.Top, r.Right, r.Bottom, cizgi, true);
        else
            Cizgi(g, r.Left, r.Bottom, r.Right, r.Bottom, cizgi);
    }

    /// <summary>
    /// İki nokta arasına (ya da <paramref name="dikdortgen"/> ise o köşelerle bir çerçeve) 1 birimlik çizgi.
    /// </summary>
    public static void Cizgi(
        Graphics g,
        float x1,
        float y1,
        float x2,
        float y2,
        Color renk,
        bool dikdortgen = false
    )
    {
        using Pen kalem = new Pen(renk, 1);
        if (dikdortgen)
            g.DrawRectangle(kalem, x1, y1, x2 - x1, y2 - y1);
        else
            g.DrawLine(kalem, x1, y1, x2, y2);
    }

    private static StringFormat Bicim(StringAlignment hiza, StringAlignment dikey) =>
        new StringFormat
        {
            Alignment = hiza,
            LineAlignment = dikey,
            Trimming = StringTrimming.EllipsisWord,
            FormatFlags = StringFormatFlags.LineLimit,
        };

    /// <summary>
    /// Seçili yazıcının kâğıt listesinden A4 ya da A5'i bulur; yazıcı yoksa ya da listede yoksa ölçüsünü verir.
    /// </summary>
    private PaperSize KagitBul()
    {
        try
        {
            foreach (PaperSize boyut in PrinterSettings.PaperSizes)
                if (boyut.Kind == kagit)
                    return boyut;
        }
        catch (InvalidPrinterException)
        {
            // Yazıcı yoksa önizleme/kayıt anında anlaşılır ileti verilir; burada yalnız ölçü gerekir.
        }
        return kagit == PaperKind.A5
            ? new PaperSize("A5", 583, 827)
            : new PaperSize("A4", 827, 1169);
    }

    /// <summary>
    /// Yazıcı kuyruğu dosyayı Print() döndükten biraz sonra bitirebilir; açmadan önce yazılmasını bekler.
    /// </summary>
    private static void DosyayiBekle(string yol)
    {
        for (int i = 0; i < 75; i++)
        {
            if (File.Exists(yol))
            {
                try
                {
                    using FileStream dosya = File.Open(
                        yol,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.None
                    );
                    if (dosya.Length > 0)
                        return;
                }
                catch (IOException)
                {
                    // Yazıcı hâlâ yazıyor.
                }
            }
            Thread.Sleep(200);
        }
        throw new IOException("PDF dosyası 15 saniyede oluşmadı: " + yol);
    }
}
