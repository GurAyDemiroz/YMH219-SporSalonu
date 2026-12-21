using System.Globalization;
using System.Text.RegularExpressions;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Antrenman programını A4 dikey sayfaya çizer ve DevExpress'in baskı önizlemesinde açar.
/// </summary>
/// <remarks>
/// Üye listesi PDF'indeki yol kullanılır (<see cref="UyeListesiPdf"/>): belge bölümleri Link olaylarında çizilir.
/// Fark: burada PrintingSystemBase yerine WinForms'un PrintingSystem'i var; önizleme penceresinin araç
/// çubuğundan hem yazıcıya gönderilir hem PDF kaydedilir (DevExpress.Win.Printing, Grid paketiyle zaten gelir).
/// Sağlık notu ve modele giden istem basılmaz; yalnız üyenin adı, numarası ve program bilgileri yazar.
/// </remarks>
public static class ProgramYazdirici
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");
    private static readonly Color yaziRengi = Color.FromArgb(33, 37, 41);
    private static readonly Color solukRenk = Color.FromArgb(134, 142, 150);
    private static readonly Color cizgiRengi = Color.FromArgb(222, 226, 230);
    private static readonly Color baslikZemini = Color.FromArgb(241, 243, 245);
    private static readonly Color satirZemini = Color.FromArgb(248, 249, 250);
    private static readonly Color onayliRenk = Color.FromArgb(43, 138, 62);
    private static readonly Color taslakRenk = Color.FromArgb(232, 89, 12);
    private const string yaziTipi = "Segoe UI";
    private const float satirBoyu = 22;

    /// <summary>
    /// Egzersiz tablosunun sütunları: başlık, sayfa genişliğindeki payı ve satırdan okunan değer.
    /// </summary>
    private static readonly (
        string Baslik,
        float Pay,
        Func<ProgramSatiri, string> Deger
    )[] sutunlar =
    {
        ("#", 0.05f, r => r.Sira.ToString(turkce)),
        ("Egzersiz", 0.47f, r => r.Egzersiz),
        ("Set", 0.09f, r => r.Set.ToString(turkce)),
        ("Tekrar", 0.13f, r => r.Tekrar),
        ("Ağırlık", 0.12f, r =>
            r.AgirlikKg is double kg ? kg.ToString("0.#", turkce) + " kg" : "—"
        ),
        ("Dinlenme", 0.14f, r => r.DinlenmeSn.ToString(turkce) + " sn"),
    };

    /// <summary>
    /// Programı okur ve baskı önizlemesini açar.
    /// </summary>
    /// <param name="programId">Yazdırılacak program.</param>
    /// <param name="sahip">Önizlemenin üstünde açılacağı pencere.</param>
    /// <returns>Program yoksa ya da kullanıcı göremiyorsa (antrenörün başka üyesi) <see langword="false"/>.</returns>
    public static bool OnizlemeAc(int programId, IWin32Window sahip)
    {
        // Getir yetkiyi süzer: antrenör yalnız kendi üyesinin programını alır.
        AntrenmanProgrami? program = new ProgramServisi().Getir(programId);
        if (program == null)
            return false;

        using PrintingSystem ps = new PrintingSystem();
        Link link = new Link(ps)
        {
            PaperKind = DXPaperKind.A4,
            Landscape = false,
            Margins = new DXMargins(50, 50, 45, 55),
        };
        link.CreateReportHeaderArea += (s, e) => BaslikCiz(e.Graph, program);
        link.CreateDetailArea += (s, e) => ProgramiCiz(e.Graph, program);
        link.CreateMarginalFooterArea += (s, e) => AltBilgiCiz(e.Graph);
        link.CreateDocument();

        // Önizlemeden "PDF olarak kaydet" seçilince önerilen ad ve belge başlığı.
        ps.ExportOptions.PrintPreview.DefaultFileName =
            $"program-{program.Uye.UyeNo}-{program.OlusturmaTarihi:yyyy-MM-dd}";
        ps.ExportOptions.Pdf.DocumentOptions.Title = $"Antrenman programı · {program.Uye.AdSoyad}";
        link.ShowPreviewDialog(sahip);
        return true;
    }

    /// <summary>
    /// İlk sayfanın başı: salon adı, belge adı, üye, durum, hedef, seviye, gün sayısı ve hazırlanma tarihi.
    /// </summary>
    private static void BaslikCiz(BrickGraphics g, AntrenmanProgrami program)
    {
        float genislik = g.ClientPageSize.Width;
        float yarim = genislik / 2;
        g.BackColor = Color.Transparent;

        Yaz(g, Ayarlar.SalonAdi, 0, 0, yarim, 28, 15, DXFontStyle.Bold, yaziRengi);
        Yaz(
            g,
            "ANTRENMAN PROGRAMI",
            yarim,
            4,
            yarim,
            24,
            11,
            DXFontStyle.Bold,
            yaziRengi,
            DXStringAlignment.Far
        );

        Yaz(
            g,
            $"{program.Uye.AdSoyad} · {program.Uye.UyeNo}",
            0,
            36,
            genislik * 0.7f,
            22,
            12,
            DXFontStyle.Bold,
            yaziRengi
        );
        Yaz(
            g,
            program.Onaylandi ? "Onaylı" : "Taslak (antrenör onayı yok)",
            genislik * 0.5f,
            36,
            genislik * 0.5f,
            22,
            10,
            DXFontStyle.Bold,
            program.Onaylandi ? onayliRenk : taslakRenk,
            DXStringAlignment.Far
        );

        string ayrinti =
            $"Hedef: {ProgramServisi.HedefAdi(program.Hedef)} · Seviye: {program.Seviye} · Haftada {program.HaftalikGun} gün";
        Yaz(g, ayrinti, 0, 60, genislik * 0.65f, 18, 9.5f, DXFontStyle.Regular, yaziRengi);
        Yaz(
            g,
            "Hazırlandı: " + program.OlusturmaTarihi.ToString("dd.MM.yyyy", turkce),
            genislik * 0.65f,
            60,
            genislik * 0.35f,
            18,
            9.5f,
            DXFontStyle.Regular,
            solukRenk,
            DXStringAlignment.Far
        );
        g.DrawLine(new PointF(0, 86), new PointF(genislik, 86), cizgiRengi, 1);
        g.DrawEmptyBrick(new RectangleF(0, 86, genislik, 10));
    }

    /// <summary>
    /// Gün gün egzersiz tabloları ve sonda antrenörün notu; satır yoksa modelin cevabı düz metin.
    /// </summary>
    /// <remarks>
    /// Her şey tek bölüme alt alta çizilir; sayfaya sığmayan satırı yazdırma çekirdeği sonraki sayfaya taşır.
    /// </remarks>
    private static void ProgramiCiz(BrickGraphics g, AntrenmanProgrami program)
    {
        float genislik = g.ClientPageSize.Width;
        string[] aciklama = ProgramAyristirici
            .Aciklama(program.Cevap)
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        if (program.Satirlar.Count == 0)
        {
            float yDuz = Yaz(
                g,
                "Modelin cevabı egzersiz tablosuna ayrılamadı; olduğu gibi basılıyor.",
                0,
                0,
                genislik,
                20,
                9,
                DXFontStyle.Italic,
                solukRenk
            );
            ParagraflariCiz(g, aciklama, yDuz + 6, genislik);
            return;
        }

        float y = 0;
        foreach (
            IGrouping<int, ProgramSatiri> gun in program
                .Satirlar.GroupBy(r => r.Gun)
                .OrderBy(r => r.Key)
        )
        {
            string baslik = aciklama.FirstOrDefault(o => o.StartsWith($"{gun.Key}. gün:"))
                ?? $"{gun.Key}. gün";
            Yaz(g, baslik.ToUpper(turkce), 0, y, genislik, 24, 10.5f, DXFontStyle.Bold, yaziRengi);
            y += 26;
            y = SutunAdlariniCiz(g, y, genislik);
            int i = 0;
            foreach (ProgramSatiri satir in gun.OrderBy(r => r.Sira))
                y = SatiriCiz(g, satir, i++ % 2 == 1, y, genislik);
            y += 16;
        }

        string? not = aciklama.LastOrDefault(o => !Regex.IsMatch(o, @"^\d+\. gün:"));
        if (!string.IsNullOrWhiteSpace(not))
        {
            Yaz(g, "NOT", 0, y, genislik, 22, 10.5f, DXFontStyle.Bold, yaziRengi);
            ParagraflariCiz(g, new[] { not }, y + 24, genislik);
        }
    }

    private static float SutunAdlariniCiz(BrickGraphics g, float y, float genislik)
    {
        g.DrawRect(
            new RectangleF(0, y, genislik, satirBoyu),
            BorderSide.Bottom,
            baslikZemini,
            cizgiRengi
        );
        float x = 0;
        foreach (var sutun in sutunlar)
        {
            float en = genislik * sutun.Pay;
            Yaz(g, sutun.Baslik, x + 6, y, en - 6, satirBoyu, 9, DXFontStyle.Bold, solukRenk);
            x += en;
        }
        return y + satirBoyu;
    }

    private static float SatiriCiz(
        BrickGraphics g,
        ProgramSatiri satir,
        bool cift,
        float y,
        float genislik
    )
    {
        // Uzun egzersiz adı ("Dumbbell Incline Press (Eğimli Sehpada …)") iki satıra kayar; satır onu alacak kadar uzar.
        float boy = satirBoyu;
        g.Font = new DXFont(yaziTipi, 9, DXFontStyle.Regular);
        foreach (var sutun in sutunlar)
        {
            int en = (int)(genislik * sutun.Pay) - 6;
            boy = Math.Max(boy, g.MeasureString(sutun.Deger(satir), en).Height + 6);
        }

        g.DrawRect(
            new RectangleF(0, y, genislik, boy),
            BorderSide.Bottom,
            cift ? satirZemini : Color.White,
            cizgiRengi
        );
        float x = 0;
        foreach (var sutun in sutunlar)
        {
            float en = genislik * sutun.Pay;
            Yaz(g, sutun.Deger(satir), x + 6, y, en - 6, boy, 9, DXFontStyle.Regular, yaziRengi);
            x += en;
        }
        return y + boy;
    }

    /// <summary>
    /// Uzun metni paragraf paragraf, sayfa genişliğinde kaydırarak yazar; her paragraf kendi yüksekliğinde.
    /// </summary>
    private static void ParagraflariCiz(
        BrickGraphics g,
        IEnumerable<string> paragraflar,
        float y,
        float genislik
    )
    {
        DXFont yazi = new DXFont(yaziTipi, 9.5f, DXFontStyle.Regular);
        foreach (string paragraf in paragraflar)
        {
            g.Font = yazi;
            g.StringFormat = new BrickStringFormat(DXStringAlignment.Near, DXStringAlignment.Near);
            float boy = g.MeasureString(paragraf, (int)genislik).Height + 4;
            g.DrawString(paragraf, yaziRengi, new RectangleF(0, y, genislik, boy), BorderSide.None);
            y += boy + 4;
        }
    }

    /// <summary>
    /// Her sayfanın altı: ortada "Sayfa 1 / 2" (üye listesi PDF'indeki gibi).
    /// </summary>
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
    /// <returns>Dikdörtgenin alt kenarı (sonraki satırın y'si).</returns>
    private static float Yaz(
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
        return y + boy;
    }
}
