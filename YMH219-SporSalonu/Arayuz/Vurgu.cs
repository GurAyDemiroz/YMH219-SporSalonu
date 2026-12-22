using System.Globalization;
using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// Seçilebilen bir vurgu rengi: kayıtta tutulan kod, ekranda görünen ad ve rengin kendisi.
/// </summary>
/// <param name="Kod">Ayarlarda saklanan kısa ad, örneğin "yesil".</param>
/// <param name="Ad">Ayarlar ekranında görünen Türkçe ad.</param>
/// <param name="Renk">Rengin #RRGGBB biçiminde değeri.</param>
public record VurguRengi(string Kod, string Ad, string Renk);

/// <summary>
/// Uygulamanın vurgu rengini tek yerden verir.
/// </summary>
/// <remarks>
/// CSS şablonlarında renk elle yazılmaz; yerine aşağıdaki yer tutucular yazılır ve <see cref="Sablon"/>
/// dosyayı okurken bunları seçili renkle değiştirir:
/// VURGU_RENGI (zemin ve kenarlık), VURGU_USTU (vurgu zeminin üstündeki yazı),
/// VURGU_KOYU (üzerine gelinince biraz koyusu), VURGU_SOLUK (%12 saydam zemin),
/// VURGU_YAZI (vurgu rengi yazı olarak kullanılacaksa temanın zemininde okunan tonu),
/// VURGU_KAROLARI (Ayarlar ekranı için dokuz rengin .renk-kod sınıfları),
/// IKINCIL_YAZI (vurgu değil ama aynı yolla: temaya göre ikincil yazı rengi, bkz. <see cref="Tema.IkincilYazi"/>).
/// Neon yeşil gibi açık bir renk beyaz zeminde yazı olarak okunmaz; VURGU_YAZI o zaman rengi koyulaştırır.
/// </remarks>
public static class Vurgu
{
    /// <summary>
    /// Ayarlar ekranındaki dokuz renk, ekrandaki sırasıyla.
    /// </summary>
    public static readonly IReadOnlyList<VurguRengi> Renkler = new List<VurguRengi>
    {
        new VurguRengi("limon", "Limon sarısı", "#FFF000"),
        new VurguRengi("yesil", "Neon yeşil", "#B4FF1A"),
        new VurguRengi("turuncu", "Turuncu", "#FF7A00"),
        new VurguRengi("kirmizi", "Kırmızı", "#FF3B30"),
        new VurguRengi("pembe", "Neon pembe", "#FF3D9A"),
        new VurguRengi("mor", "Mor", "#B06BFF"),
        new VurguRengi("kobalt", "Kobalt", "#2E5BFF"),
        new VurguRengi("turkuaz", "Turkuaz", "#00DCFF"),
        new VurguRengi("nane", "Nane yeşili", "#1DF2A4"),
    };

    /// <summary>
    /// İlk açılışta kullanılan renk: logodaki neon yeşil.
    /// </summary>
    public const string VarsayilanKod = "yesil";

    private const string Siyah = "#0B0C0E";
    private const string Beyaz = "#FFFFFF";
    private const string AcikZemin = "#FFFFFF";
    private const string KoyuZemin = "#202020";

    private static readonly List<SimpleButton> dugmeler = new List<SimpleButton>();

    /// <summary>
    /// Şu an seçili vurgu rengi.
    /// </summary>
    public static VurguRengi Secili { get; private set; } = Bul(VarsayilanKod);

    /// <summary>
    /// Koda göre rengi bulur; bilinmeyen kodda varsayılan renk döner.
    /// </summary>
    /// <param name="kod">Rengin kodu, örneğin "kobalt".</param>
    public static VurguRengi Bul(string? kod)
    {
        return Renkler.FirstOrDefault(r => r.Kod == kod)
            ?? Renkler.First(r => r.Kod == VarsayilanKod);
    }

    /// <summary>
    /// Vurgu rengini değiştirir ve açık ekranların stillerini yeniler.
    /// </summary>
    /// <param name="kod">Yeni rengin kodu.</param>
    public static void Uygula(string? kod)
    {
        Secili = Bul(kod);
        Logo.Yenile();
        Sablon.StilleriYenile();
        foreach (SimpleButton dugme in dugmeler)
            Boya(dugme);
    }

    /// <summary>
    /// HTML dışındaki bir düğmeyi (örneğin "+ Yeni üye") vurgu rengine boyar; renk değişince yeniden boyanır.
    /// </summary>
    /// <param name="dugme">Boyanacak düğme.</param>
    public static void DugmeyiBoya(SimpleButton dugme)
    {
        dugmeler.Add(dugme);
        dugme.Disposed += (s, e) => dugmeler.Remove(dugme);
        dugme.EnabledChanged += (s, e) => Boya(dugme);
        Boya(dugme);
    }

    private static void Boya(SimpleButton dugme)
    {
        // Devre dışı düğme (örneğin istek sürerken "Hazırla") vurgu renginde kalırsa basılabilir sanılır.
        // Deri (skin) AppearanceDisabled'ı yok sayıp Appearance rengiyle çiziyor; bu yüzden renk
        // Enabled durumuna göre burada seçilir ve EnabledChanged'de yeniden boyanır.
        string zemin = dugme.Enabled ? Secili.Renk : Karistir(Secili.Renk, "#808080", 0.7);
        string yazi = dugme.Enabled
            ? UstundekiYazi(zemin)
            : Karistir(UstundekiYazi(zemin), zemin, 0.45);
        foreach (AppearanceObject gorunum in new[] { dugme.Appearance, dugme.AppearanceDisabled })
        {
            gorunum.BackColor = ColorTranslator.FromHtml(zemin);
            gorunum.ForeColor = ColorTranslator.FromHtml(yazi);
            gorunum.Options.UseBackColor = true;
            gorunum.Options.UseForeColor = true;
        }
    }

    /// <summary>
    /// Vurgu zemininin üstüne yazılacak yazının rengi: siyah ya da beyazdan hangisi daha okunaklıysa.
    /// </summary>
    public static string UstundekiYazi(string renk)
    {
        return Karsitlik(renk, Siyah) >= Karsitlik(renk, Beyaz) ? Siyah : Beyaz;
    }

    /// <summary>
    /// CSS metnindeki vurgu yer tutucularını seçili renkle ve temaya göre değiştirir.
    /// </summary>
    /// <param name="css">Şablonun CSS metni.</param>
    /// <returns>Renkleri yerine konmuş CSS.</returns>
    public static string CssUygula(string css)
    {
        string renk = Secili.Renk;
        (int r, int g, int b) = Ayristir(renk);
        return css.Replace("VURGU_RENGI", renk)
            .Replace("VURGU_USTU", UstundekiYazi(renk))
            .Replace("VURGU_KOYU", Karistir(renk, Siyah, 0.15))
            .Replace("VURGU_SOLUK", $"rgba({r}, {g}, {b}, 0.14)")
            .Replace("VURGU_YAZI", YaziTonu)
            .Replace("VURGU_KAROLARI", KaroSiniflari())
            .Replace("IKINCIL_YAZI", Tema.IkincilYazi);
    }

    /// <summary>
    /// Seçili rengin, temanın zemininde yazı olarak okunan tonu (#RRGGBB).
    /// </summary>
    public static string YaziTonu => OkunanTon(Secili.Renk, Tema.Koyu ? KoyuZemin : AcikZemin);

    /// <summary>
    /// Her renk için ".renk-kod { zemin; yazı }" sınıfını üretir; Ayarlar ekranının karoları kullanır.
    /// </summary>
    private static string KaroSiniflari()
    {
        return string.Join(
            Environment.NewLine,
            Renkler.Select(r =>
                $".renk-{r.Kod} {{ background-color: {r.Renk}; color: {UstundekiYazi(r.Renk)}; }}"
            )
        );
    }

    /// <summary>
    /// Rengi zeminde okunana (karşıtlık en az 4,5) kadar zeminin tersine doğru kaydırır.
    /// </summary>
    private static string OkunanTon(string renk, string zemin)
    {
        string hedef = Parlaklik(zemin) > 0.5 ? Siyah : Beyaz;
        string ton = renk;
        for (double oran = 0.1; Karsitlik(ton, zemin) < 4.5 && oran <= 1.0; oran += 0.1)
            ton = Karistir(renk, hedef, oran);
        return ton;
    }

    /// <summary>
    /// İki rengi verilen oranda karıştırır: 0 ilk renk, 1 ikinci renk.
    /// </summary>
    private static string Karistir(string renk1, string renk2, double oran)
    {
        (int r1, int g1, int b1) = Ayristir(renk1);
        (int r2, int g2, int b2) = Ayristir(renk2);
        int Ara(int a, int b) => (int)Math.Round(a + (b - a) * oran);
        return $"#{Ara(r1, r2):X2}{Ara(g1, g2):X2}{Ara(b1, b2):X2}";
    }

    /// <summary>
    /// WCAG karşıtlık oranı: 1 (aynı) ile 21 (siyah-beyaz) arası.
    /// </summary>
    private static double Karsitlik(string renk1, string renk2)
    {
        double l1 = Parlaklik(renk1);
        double l2 = Parlaklik(renk2);
        return (Math.Max(l1, l2) + 0.05) / (Math.Min(l1, l2) + 0.05);
    }

    /// <summary>
    /// WCAG göreli parlaklığı: 0 siyah, 1 beyaz.
    /// </summary>
    private static double Parlaklik(string renk)
    {
        (int r, int g, int b) = Ayristir(renk);
        double Kanal(int c)
        {
            double s = c / 255.0;
            return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4);
        }
        return 0.2126 * Kanal(r) + 0.7152 * Kanal(g) + 0.0722 * Kanal(b);
    }

    private static (int R, int G, int B) Ayristir(string renk)
    {
        int deger = int.Parse(renk.TrimStart('#'), NumberStyles.HexNumber);
        return ((deger >> 16) & 0xFF, (deger >> 8) & 0xFF, deger & 0xFF);
    }
}
