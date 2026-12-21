using System.Drawing.Printing;
using System.Globalization;
using System.Text.RegularExpressions;
using DevExpress.XtraEditors;
using YMH219_SporSalonu.Varliklar;
using Parca = YMH219_SporSalonu.Servisler.BaskiBelgesi.Parca;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Antrenman programını A4 dikey sayfaya çizer ve .NET'in baskı önizleme penceresinde açar.
/// </summary>
/// <remarks>
/// Üye listesi PDF'indeki yol kullanılır (<see cref="UyeListesiPdf"/>): PrintDocument (GDI+), belge parçalardan
/// kurulur (<see cref="BaskiBelgesi"/>). Önizlemedeki yazdır düğmesine basılınca Windows'un yazıcı seçme
/// penceresi açılır; PDF isteyen orada "Microsoft Print to PDF"i seçer. Sağlık notu ve modele giden istem
/// basılmaz; yalnız üyenin adı, numarası ve program bilgileri yazar.
/// </remarks>
public static class ProgramYazdirici
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");
    private static readonly Color yaziRengi = BaskiBelgesi.YaziRengi;
    private static readonly Color solukRenk = BaskiBelgesi.SolukRenk;
    private static readonly Color cizgiRengi = BaskiBelgesi.CizgiRengi;
    private static readonly Color baslikZemini = BaskiBelgesi.BaslikZemini;
    private static readonly Color satirZemini = BaskiBelgesi.SatirZemini;
    private static readonly Color onayliRenk = Color.FromArgb(43, 138, 62);
    private static readonly Color taslakRenk = Color.FromArgb(232, 89, 12);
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
    /// <returns>Program yoksa, kullanıcı göremiyorsa (antrenörün başka üyesi) ya da yazıcı yoksa <see langword="false"/>.</returns>
    public static bool OnizlemeAc(int programId, IWin32Window sahip)
    {
        // Getir yetkiyi süzer: antrenör yalnız kendi üyesinin programını alır.
        AntrenmanProgrami? program = new ProgramServisi().Getir(programId);
        if (program == null)
            return false;

        // Önizleme sayfayı seçili yazıcının kâğıdına göre kurar; hiç yazıcı yoksa açılamaz.
        if (PrinterSettings.InstalledPrinters.Count == 0)
        {
            XtraMessageBox.Show(
                sahip,
                "Bu bilgisayarda yazıcı yok, önizleme açılamadı. Windows Ayarlar > Yazıcılar ve tarayıcılar "
                    + "bölümünden bir yazıcı (örneğin Microsoft Print to PDF) eklenebilir.",
                "Programı yazdır",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return false;
        }

        using BaskiBelgesi belge = new BaskiBelgesi(
            $"program-{program.Uye.UyeNo}-{program.OlusturmaTarihi:yyyy-MM-dd}",
            PaperKind.A4,
            false,
            new Margins(50, 50, 45, 55),
            true,
            (olcer, genislik) => Parcalar(olcer, genislik, program)
        );
        // Önizlemenin yazdır düğmesi doğrudan varsayılan yazıcıya basar; önce yazıcıyı seçtir.
        belge.BeginPrint += (s, e) =>
        {
            if (e.PrintAction != PrintAction.PrintToPrinter)
                return;
            using PrintDialog secim = new PrintDialog
            {
                Document = belge,
                UseEXDialog = true,
                AllowPrintToFile = false,
                AllowSomePages = false,
            };
            if (secim.ShowDialog() != DialogResult.OK)
                e.Cancel = true;
        };

        using PrintPreviewDialog onizleme = new PrintPreviewDialog
        {
            Document = belge,
            Text = $"Baskı önizleme · Antrenman programı · {program.Uye.AdSoyad}",
            WindowState = FormWindowState.Maximized,
            UseAntiAlias = true,
        };
        // A4 dikey: 8,27 inç.
        OnizlemeKolayligi.Kur(onizleme, 827);
        onizleme.ShowDialog(sahip);
        return true;
    }

    /// <summary>
    /// Belgenin parçaları: başlık, gün gün egzersiz tabloları ve sonda antrenörün notu; satır yoksa modelin
    /// cevabı düz metin.
    /// </summary>
    private static List<Parca> Parcalar(Graphics olcer, float genislik, AntrenmanProgrami program)
    {
        // Başlık 96 boyunda: çizgi 86'da, altında 10 birim boşluk.
        List<Parca> parcalar = new List<Parca>
        {
            new Parca(96, (g, y) => BaslikCiz(g, y, genislik, program)),
        };
        string[] aciklama = ProgramAyristirici
            .Aciklama(program.Cevap)
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        if (program.Satirlar.Count == 0)
        {
            parcalar.Add(
                new Parca(26, (g, y) =>
                    Yaz(
                        g,
                        "Modelin cevabı egzersiz tablosuna ayrılamadı; olduğu gibi basılıyor.",
                        0,
                        y,
                        genislik,
                        20,
                        9,
                        FontStyle.Italic,
                        solukRenk
                    )
                )
            );
            parcalar.AddRange(Paragraflar(olcer, aciklama, genislik));
            return parcalar;
        }

        foreach (
            IGrouping<int, ProgramSatiri> gun in program
                .Satirlar.GroupBy(r => r.Gun)
                .OrderBy(r => r.Key)
        )
        {
            string baslik = (
                aciklama.FirstOrDefault(o => o.StartsWith($"{gun.Key}. gün:")) ?? $"{gun.Key}. gün"
            ).ToUpper(turkce);
            parcalar.Add(
                new Parca(
                    26,
                    (g, y) => Yaz(g, baslik, 0, y, genislik, 24, 10.5f, FontStyle.Bold, yaziRengi),
                    SonrakiyleKalsin: true
                )
            );
            // Gün tablosu sonraki sayfaya taşarsa sütun adları orada yinelenir.
            Parca sutunAdlari = new Parca(
                satirBoyu,
                (g, y) => SutunAdlariniCiz(g, y, genislik),
                SonrakiyleKalsin: true
            );
            parcalar.Add(sutunAdlari);
            int i = 0;
            foreach (ProgramSatiri satir in gun.OrderBy(r => r.Sira))
            {
                bool cift = i++ % 2 == 1;
                float boy = SatirBoyunuOlc(olcer, satir, genislik);
                parcalar.Add(
                    new Parca(
                        boy,
                        (g, y) => SatiriCiz(g, satir, cift, y, boy, genislik),
                        sutunAdlari
                    )
                );
            }
            parcalar.Add(new Parca(16, null));
        }

        string? not = aciklama.LastOrDefault(o => !Regex.IsMatch(o, @"^\d+\. gün:"));
        if (!string.IsNullOrWhiteSpace(not))
        {
            parcalar.Add(
                new Parca(
                    24,
                    (g, y) => Yaz(g, "NOT", 0, y, genislik, 22, 10.5f, FontStyle.Bold, yaziRengi),
                    SonrakiyleKalsin: true
                )
            );
            parcalar.AddRange(Paragraflar(olcer, new[] { not }, genislik));
        }
        return parcalar;
    }

    /// <summary>
    /// İlk sayfanın başı: salon adı, belge adı, üye, durum, hedef, seviye, gün sayısı ve hazırlanma tarihi.
    /// </summary>
    private static void BaslikCiz(Graphics g, float y, float genislik, AntrenmanProgrami program)
    {
        float yarim = genislik / 2;

        Yaz(g, Ayarlar.SalonAdi, 0, y, yarim, 28, 15, FontStyle.Bold, yaziRengi);
        Yaz(
            g,
            "ANTRENMAN PROGRAMI",
            yarim,
            y + 4,
            yarim,
            24,
            11,
            FontStyle.Bold,
            yaziRengi,
            StringAlignment.Far
        );

        Yaz(
            g,
            $"{program.Uye.AdSoyad} · {program.Uye.UyeNo}",
            0,
            y + 36,
            genislik * 0.7f,
            22,
            12,
            FontStyle.Bold,
            yaziRengi
        );
        Yaz(
            g,
            program.Onaylandi ? "Onaylı" : "Taslak (antrenör onayı yok)",
            genislik * 0.5f,
            y + 36,
            genislik * 0.5f,
            22,
            10,
            FontStyle.Bold,
            program.Onaylandi ? onayliRenk : taslakRenk,
            StringAlignment.Far
        );

        string ayrinti =
            $"Hedef: {ProgramServisi.HedefAdi(program.Hedef)} · Seviye: {program.Seviye} · Haftada {program.HaftalikGun} gün";
        Yaz(g, ayrinti, 0, y + 60, genislik * 0.65f, 18, 9.5f, FontStyle.Regular, yaziRengi);
        Yaz(
            g,
            "Hazırlandı: " + program.OlusturmaTarihi.ToString("dd.MM.yyyy", turkce),
            genislik * 0.65f,
            y + 60,
            genislik * 0.35f,
            18,
            9.5f,
            FontStyle.Regular,
            solukRenk,
            StringAlignment.Far
        );
        BaskiBelgesi.Cizgi(g, 0, y + 86, genislik, y + 86, cizgiRengi);
    }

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
    /// Uzun egzersiz adı ("Dumbbell Incline Press (Eğimli Sehpada …)") iki satıra kayar; satır onu alacak kadar uzar.
    /// </summary>
    private static float SatirBoyunuOlc(Graphics olcer, ProgramSatiri satir, float genislik)
    {
        float boy = satirBoyu;
        foreach (var sutun in sutunlar)
        {
            float en = genislik * sutun.Pay - 6;
            boy = Math.Max(boy, BaskiBelgesi.Olc(olcer, sutun.Deger(satir), en, 9) + 6);
        }
        return boy;
    }

    private static void SatiriCiz(
        Graphics g,
        ProgramSatiri satir,
        bool cift,
        float y,
        float boy,
        float genislik
    )
    {
        BaskiBelgesi.Kutu(
            g,
            new RectangleF(0, y, genislik, boy),
            cift ? satirZemini : Color.White,
            cizgiRengi
        );
        float x = 0;
        foreach (var sutun in sutunlar)
        {
            float en = genislik * sutun.Pay;
            Yaz(g, sutun.Deger(satir), x + 6, y, en - 6, boy, 9, FontStyle.Regular, yaziRengi);
            x += en;
        }
    }

    /// <summary>
    /// Uzun metni paragraf paragraf, sayfa genişliğinde kaydırarak yazar; her paragraf kendi yüksekliğinde.
    /// </summary>
    private static IEnumerable<Parca> Paragraflar(
        Graphics olcer,
        IEnumerable<string> paragraflar,
        float genislik
    )
    {
        foreach (string paragraf in paragraflar)
        {
            float boy = BaskiBelgesi.Olc(olcer, paragraf, genislik, 9.5f) + 4;
            yield return new Parca(boy + 4, (g, y) =>
                BaskiBelgesi.Yaz(
                    g,
                    paragraf,
                    0,
                    y,
                    genislik,
                    boy,
                    9.5f,
                    FontStyle.Regular,
                    yaziRengi,
                    StringAlignment.Near,
                    StringAlignment.Near
                )
            );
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
