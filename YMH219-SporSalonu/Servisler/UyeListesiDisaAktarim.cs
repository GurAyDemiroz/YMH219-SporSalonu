using System.Diagnostics;
using System.Globalization;
using System.Text;
using DevExpress.Export.Xl;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Üye listesinin dışa aktarılabildiği biçimler.
/// </summary>
public enum DisaAktarmaBicimi
{
    Pdf,
    Excel,
    Csv,
}

/// <summary>
/// Üyeler ekranındaki listeyi (arama ve süzgeç uygulanmış) PDF, Excel ya da CSV olarak kaydeder ve açar.
/// </summary>
/// <remarks>
/// Sütunlar ve satırlar bir kez burada üretilir (<see cref="Sutunlar"/>, <see cref="Satirlar"/>); üç yazıcı aynı
/// tabloyu yazar, üç dosyada aynı üyeler aynı sütunlarla çıkar. PDF'i <see cref="UyeListesiPdf"/> çizer; Excel
/// dosyası DevExpress'in projede zaten bulunan dışa aktarma kütüphanesiyle (DevExpress.Export.Xl, ek paket yok),
/// CSV düz metin olarak yazılır. Dosyalar Belgelerim\SporSalonu\Listeler klasörüne, oluşturma saatini taşıyan
/// adla kaydedilir (eski listelerin üzerine yazılmaz).
/// </remarks>
public static class UyeListesiDisaAktarim
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    /// <summary>
    /// Listenin bir sütunu: başlığı ve karttan okunan değeri (metin ya da tarih).
    /// </summary>
    /// <param name="Baslik">Sütun adı; üç dosyada da aynı.</param>
    /// <param name="Deger">Karttan okunan değer; tarih sütununda <see cref="DateTime"/> ya da boş.</param>
    public sealed record Sutun(string Baslik, Func<UyeKarti, object?> Deger);

    /// <summary>
    /// Dışa aktarılan sütunlar, sırasıyla.
    /// </summary>
    /// <remarks>
    /// "Bitiş" gösterilen üyeliğin bitiş tarihidir (Excel'de tarih hücresi; sıralanabilir, süzülebilir). Bekleyen
    /// üyelikte de bitiş tarihidir, başlamadığı "Kalan" sütununda yazar ("Henüz başlamadı").
    /// </remarks>
    public static IReadOnlyList<Sutun> Sutunlar { get; } =
        new[]
        {
            new Sutun("Üye no", k => k.UyeNo),
            new Sutun("Ad soyad", k => k.AdSoyad),
            new Sutun("Telefon", k => k.Telefon),
            new Sutun("Paket", k => k.PaketAdi),
            new Sutun("Bitiş", k => k.Bitis),
            new Sutun("Kalan", k => k.KalanYazisi),
            new Sutun("Durum", k => k.Durum),
        };

    /// <summary>
    /// Kartlardan tablo satırları: her kart için <see cref="Sutunlar"/> sırasında bir değer dizisi.
    /// </summary>
    public static List<object?[]> Satirlar(IEnumerable<UyeKarti> kartlar) =>
        kartlar.Select(k => Sutunlar.Select(s => s.Deger(k)).ToArray()).ToList();

    /// <summary>
    /// Bir hücre değerinin metin hâli (PDF ve CSV için): tarih gg.aa.yyyy, boş değer boş metin.
    /// </summary>
    public static string Metin(object? deger) =>
        deger switch
        {
            null => "",
            DateTime tarih => tarih.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
            IFormattable sayi => sayi.ToString(null, turkce),
            _ => deger.ToString() ?? "",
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
    /// Listeyi istenen biçimde kaydeder ve Windows'un o uzantıya bağlı programıyla açar.
    /// </summary>
    /// <param name="bicim">PDF, Excel ya da CSV.</param>
    /// <param name="kartlar">Listede o an görünen kartlar (arama ve süzgeç uygulanmış).</param>
    /// <param name="suzgec">PDF başlığının altında yazacak süzgeç açıklaması, örneğin "Durum: Aktif".</param>
    /// <returns>Kaydedilen dosyanın tam yolu.</returns>
    /// <exception cref="IOException">Dosya yazılamadı (ör. aynı adlı dosya başka programda açık) ya da PDF yazıcısı yok.</exception>
    /// <exception cref="DosyaAcilamadiException">Dosya kaydedildi ama açacak program yok.</exception>
    public static string KaydetVeAc(
        DisaAktarmaBicimi bicim,
        IReadOnlyList<UyeKarti> kartlar,
        string suzgec
    )
    {
        Directory.CreateDirectory(Klasor);
        DateTime simdi = DateTime.Now;
        string yol = Path.Combine(Klasor, $"uye-listesi-{simdi:yyyy-MM-dd-HHmmss}.{Uzanti(bicim)}");
        switch (bicim)
        {
            case DisaAktarmaBicimi.Pdf:
                UyeListesiPdf.Kaydet(yol, kartlar, suzgec, simdi);
                break;
            case DisaAktarmaBicimi.Excel:
                using (FileStream akis = File.Create(yol))
                    ExcelYaz(akis, Satirlar(kartlar));
                break;
            default:
                File.WriteAllBytes(yol, CsvBaytlari(Csv(Satirlar(kartlar))));
                break;
        }
        try
        {
            Process.Start(new ProcessStartInfo(yol) { UseShellExecute = true });
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            throw new DosyaAcilamadiException(yol, ex);
        }
        return yol;
    }

    /// <summary>
    /// Biçimin dosya uzantısı: pdf, xlsx ya da csv.
    /// </summary>
    public static string Uzanti(DisaAktarmaBicimi bicim) =>
        bicim switch
        {
            DisaAktarmaBicimi.Pdf => "pdf",
            DisaAktarmaBicimi.Excel => "xlsx",
            _ => "csv",
        };

    /// <summary>
    /// CSV ayracı: noktalı virgül. Türkçe Windows'ta Excel liste ayracı olarak bunu bekler; virgülle yazılan
    /// dosya çift tıklanınca bütün satır tek sütuna düşer.
    /// </summary>
    public const char CsvAyraci = ';';

    /// <summary>
    /// Tabloyu CSV metnine çevirir: başlık satırı + her satır, ayraç noktalı virgül, satır sonu CRLF,
    /// tarih gg.aa.yyyy. Saf fonksiyon (dosyaya yazmaz); BOM <see cref="CsvBaytlari"/>'nda eklenir.
    /// </summary>
    /// <param name="satirlar"><see cref="Satirlar"/>'ın çıktısı.</param>
    public static string Csv(IEnumerable<object?[]> satirlar)
    {
        StringBuilder metin = new StringBuilder();
        void SatirYaz(IEnumerable<string> alanlar) =>
            metin.Append(string.Join(CsvAyraci, alanlar.Select(CsvAlani))).Append("\r\n");
        SatirYaz(Sutunlar.Select(s => s.Baslik));
        foreach (object?[] satir in satirlar)
            SatirYaz(satir.Select(Metin));
        return metin.ToString();
    }

    /// <summary>
    /// Bir CSV alanı: ayraç, tırnak, satır sonu ya da baştaki/sondaki boşluk varsa tırnak içine alınır,
    /// içindeki tırnaklar ikilenir (RFC 4180).
    /// </summary>
    public static string CsvAlani(string alan)
    {
        bool tirnakli =
            alan.IndexOfAny(new[] { CsvAyraci, '"', '\r', '\n' }) >= 0
            || (alan.Length > 0 && (char.IsWhiteSpace(alan[0]) || char.IsWhiteSpace(alan[^1])));
        return tirnakli ? "\"" + alan.Replace("\"", "\"\"") + "\"" : alan;
    }

    /// <summary>
    /// CSV metninin dosyaya yazılacak baytları: UTF-8, başında BOM.
    /// </summary>
    /// <remarks>
    /// BOM olmadan Excel dosyayı Windows-1254 sanıyor, "Güray" "GÃ¼ray" görünüyor; BOM'la Türkçe harfler doğru açılır.
    /// </remarks>
    public static byte[] CsvBaytlari(string csv) =>
        new UTF8Encoding(true).GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray();

    /// <summary>
    /// Tabloyu .xlsx olarak yazar: kalın ve sabitlenmiş başlık satırı, süzgeç düğmeleri, içeriğe göre sütun
    /// genişlikleri, tarihler tarih hücresi (gg.aa.yyyy).
    /// </summary>
    /// <param name="hedef">Yazılacak akış (dosya).</param>
    /// <param name="satirlar"><see cref="Satirlar"/>'ın çıktısı.</param>
    public static void ExcelYaz(Stream hedef, IReadOnlyList<object?[]> satirlar)
    {
        IXlExporter disaAktarici = XlExport.CreateExporter(XlDocumentFormat.Xlsx);
        using IXlDocument belge = disaAktarici.CreateDocument(hedef);
        belge.Options.Culture = turkce;
        using IXlSheet sayfa = belge.CreateSheet();
        sayfa.Name = "Üye listesi";
        // Başlık satırı kaydırırken yerinde kalır.
        sayfa.SplitPosition = new XlCellPosition(0, 1);

        XlFont kalinYazi = XlFont.BodyFont();
        kalinYazi.Bold = true;
        XlCellFormatting baslikBicimi = new XlCellFormatting { Font = kalinYazi };
        XlCellFormatting tarihBicimi = new XlCellFormatting { NumberFormat = "dd.mm.yyyy" };

        // Sütunlar satırlardan önce kurulmalı (dosya akış olarak yazılıyor). Genişlik = en uzun metin + pay.
        for (int i = 0; i < Sutunlar.Count; i++)
        {
            int enUzun = satirlar
                .Select(s => Metin(s[i]).Length)
                .Append(Sutunlar[i].Baslik.Length + 3) // Başlıktaki süzgeç düğmesi için pay.
                .Max();
            using IXlColumn sutun = sayfa.CreateColumn();
            sutun.WidthInCharacters = Math.Min(enUzun + 2, 60);
        }

        using (IXlRow satir = sayfa.CreateRow())
        {
            foreach (Sutun s in Sutunlar)
            {
                using IXlCell hucre = satir.CreateCell();
                hucre.Value = s.Baslik;
                hucre.ApplyFormatting(baslikBicimi);
            }
        }
        foreach (object?[] degerler in satirlar)
        {
            using IXlRow satir = sayfa.CreateRow();
            foreach (object? deger in degerler)
            {
                using IXlCell hucre = satir.CreateCell();
                if (deger == null)
                    continue;
                hucre.Value = XlVariantValue.FromObject(deger);
                if (deger is DateTime)
                    hucre.ApplyFormatting(tarihBicimi);
            }
        }
        sayfa.AutoFilterRange = XlCellRange.FromLTRB(0, 0, Sutunlar.Count - 1, satirlar.Count);
    }
}

/// <summary>
/// Dosya kaydedildi ama Windows'ta o uzantıyı açacak program yok (ör. Excel kurulu değil).
/// </summary>
public sealed class DosyaAcilamadiException : Exception
{
    /// <summary>
    /// Kaydedilen dosyanın yolu; kullanıcıya gösterilir.
    /// </summary>
    public string Yol { get; }

    public DosyaAcilamadiException(string yol, Exception ic)
        : base("Dosya kaydedildi ama açılamadı: " + ic.Message, ic)
    {
        Yol = yol;
    }
}
