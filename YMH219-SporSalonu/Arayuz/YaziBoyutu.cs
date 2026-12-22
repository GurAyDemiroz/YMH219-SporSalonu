using System.Globalization;
using System.Text.RegularExpressions;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;

namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// Yazı boyutu: kullanıcının seçtiği %100–%140 (onar onar) ya da ekranın büyüklüğüne göre Otomatik (%100–%180).
/// </summary>
/// <remarks>
/// Seçilen oran üç yere birden uygulanır: DevExpress denetimlerinin varsayılan yazısı
/// (<see cref="WindowsFormsSettings.DefaultFont"/>), HTML şablonlarının CSS'indeki bütün px değerleri
/// (yazı, kutu, boşluk aynı oranla büyür; sayfa yakınlaştırılmış gibi olur) ve modüllerin koddan verdiği
/// konum/boyutlar (<c>ModulTemeli.Olcekli</c>). Üst sınır %140: Windows %125 ölçekte 1806x947 ekranda
/// en büyük pencere (program formu) bu oranda bile kaydırmayla açılabiliyor, menü ve şeritler sığıyor.
/// Otomatik seçenekte oran pencereden değil EKRANDAN (pencerenin bulunduğu monitörün çalışma alanı, mantıksal
/// piksel) hesaplanır: 32 inç ekranda her şey %100'de kalıp küçük görünmesin diye (hoca, 21.12). Elle seçimin
/// %140 sınırı küçük ekran içindir; otomatik değer yalnız büyük ekranda 140'ı aşar, orada yer de büyüktür.
/// Giriş ekranı kullanıcı tercihini bilmez, her zaman otomatik değerle açılır.
/// </remarks>
public static class YaziBoyutu
{
    /// <summary>
    /// En küçük oran (yüzde); bugünkü görünüm.
    /// </summary>
    public const int EnKucuk = 100;

    /// <summary>
    /// Elle seçilebilen en büyük oran (yüzde); Otomatik bunu büyük ekranda aşabilir (<see cref="OtomatikEnBuyuk"/>).
    /// </summary>
    public const int EnBuyuk = 140;

    /// <summary>
    /// Ayarlar ekranındaki adım.
    /// </summary>
    public const int Adim = 10;

    /// <summary>
    /// Otomatik oranın üst sınırı (yüzde): 32 inç 4K ekranda (%100 Windows ölçeği) erişilir.
    /// </summary>
    public const int OtomatikEnBuyuk = 180;

    /// <summary>
    /// Otomatik formülün referans ekranı, mantıksal piksel: bu alanda %110, Full HD (%100 ölçek) ekran da %110 olur.
    /// </summary>
    /// <remarks>
    /// Sayı tasarımın denendiği VM ekranından (1806x947) geliyor; o ölçü fiziksel pikseldir, Windows %125'te
    /// VM'nin mantıksal çalışma alanı ~1445x710'dur ve orada otomatik %100 çıkar (ölçüldü, 21.12). Referans
    /// yine de değiştirilmedi: 24" Full HD → %110, 32" QHD → %150, 32" 4K → %180 hedefleri bu sayıyla tutuyor;
    /// VM'yi referans almak QHD'yi de %180'e çıkarırdı.
    /// </remarks>
    public static readonly Size ReferansEkran = new Size(1806, 947);

    /// <summary>
    /// Referans ekrandaki oran (Güray'ın VM'de elle seçtiği %110).
    /// </summary>
    public const int ReferansYuzde = 110;

    /// <summary>
    /// Otomatik seçili mi; doğruysa <see cref="Yuzde"/> ekrana göre hesaplanmış değerdir.
    /// </summary>
    public static bool OtomatikMi { get; private set; }

    /// <summary>
    /// Son ölçülen ekranın otomatik oranı (yüzde); elle seçim varken de güncellenir, Ayarlar'da gösterilir.
    /// </summary>
    public static int EkranYuzdesi { get; private set; } = EnKucuk;

    /// <summary>
    /// Seçili oran, yüzde olarak (100 = bugünkü görünüm).
    /// </summary>
    public static int Yuzde { get; private set; } = EnKucuk;

    /// <summary>
    /// Seçili oran, çarpan olarak (1,0 – 1,8).
    /// </summary>
    public static float Oran => Yuzde / 100f;

    /// <summary>
    /// DevExpress denetimlerinin (düğme, kutu, açılır liste, etiket, grafik yazısı) %100'deki yazı boyutu, punto.
    /// </summary>
    /// <remarks>
    /// DevExpress'in varsayılan yazısı 8,25 punto; HTML kartların gövde yazısı (13–14 px) ~10 punto. Güray
    /// %100'de bile düğme ve kutu yazılarını küçük buldu (21.12, P2); taban 10 puntoya çıkarıldı, yazı boyutu
    /// ayarı bunun üstüne oranla uygulanır.
    /// </remarks>
    public const float TemelPunto = 10f;

    /// <summary>
    /// DevExpress denetimlerinin yazı ve kutu oranı: taban büyütmesi (8,25 → 10 punto) çarpı seçili oran.
    /// </summary>
    /// <remarks>
    /// Şeritteki kutu/düğme konumları ve boyutları bununla verilir ki büyüyen yazı kesilmesin.
    /// HTML şablonları (kartlar, menü, başlık) yalnız <see cref="Oran"/> ile büyür; onların yazısı zaten iri.
    /// </remarks>
    public static float DenetimOrani => DenetimOraniHesapla(TabanPunto, Yuzde);

    /// <summary>
    /// Denetim oranı: <see cref="TemelPunto"/> / taban punto × yüzde. Taban zaten büyükse küçültmez.
    /// </summary>
    /// <param name="tabanPunto">DevExpress'in değiştirilmemiş varsayılan yazı boyutu.</param>
    /// <param name="yuzde">Seçili yazı boyutu, yüzde olarak.</param>
    /// <returns>Çarpan; 8,25 punto tabanda %100 için ~1,21, %140 için ~1,70.</returns>
    public static float DenetimOraniHesapla(float tabanPunto, int yuzde) =>
        Math.Max(1f, TemelPunto / tabanPunto) * yuzde / 100f;

    /// <summary>
    /// Şeritteki kutu ve düğmelerin GENİŞLİK ve yatay konum oranı: taban büyütmesinin karekökü × seçili oran.
    /// </summary>
    /// <remarks>
    /// Tasarımdaki genişliklerde yazıya göre pay var (ör. arama kutusunun yazısı kutunun ~%85'i); genişlikler de
    /// yazıyla aynı oranda (%140'ta 1,70 kat) büyüyünce %125 ekranda (1806 px) Üyeler şeridinde sayaca yer
    /// kalmıyordu (VM, 21.12: "301 / 301 ü…"). Bu oranla %100'de ~1,10, %140'ta ~1,54 kat; yazılar yine sığar.
    /// </remarks>
    public static float GenislikOrani => GenislikOraniHesapla(TabanPunto, Yuzde);

    /// <summary>
    /// Genişlik oranı: √(<see cref="TemelPunto"/> / taban punto) × yüzde.
    /// </summary>
    /// <param name="tabanPunto">DevExpress'in değiştirilmemiş varsayılan yazı boyutu.</param>
    /// <param name="yuzde">Seçili yazı boyutu, yüzde olarak.</param>
    /// <returns>Çarpan; 8,25 punto tabanda %100 için ~1,10, %140 için ~1,54.</returns>
    public static float GenislikOraniHesapla(float tabanPunto, int yuzde) =>
        MathF.Sqrt(Math.Max(1f, TemelPunto / tabanPunto)) * yuzde / 100f;

    /// <summary>
    /// Bir genişliği (96 DPI'daki px) genişlik oranıyla büyütür.
    /// </summary>
    public static int GenislikOlcekle(int deger) => (int)Math.Round(deger * GenislikOrani);

    private static float TabanPunto => (taban ?? AppearanceObject.DefaultFont).Size;

    /// <summary>
    /// Oran değiştikten sonra tetiklenir; ana pencere menü genişliğini ve açık ekranları yeniler.
    /// </summary>
    public static event Action? Degisti;

    private static Font? taban;

    private static readonly Regex pikselDeseni = new Regex(
        @"(?<![\w.])(-?\d+(?:\.\d+)?)px",
        RegexOptions.CultureInvariant
    );

    /// <summary>
    /// Verilen yüzdeyi izin verilen aralığa ve en yakın adıma çeker (bozuk tercih dosyasına karşı).
    /// </summary>
    /// <param name="yuzde">İstenen oran, yüzde olarak.</param>
    /// <returns>100, 110, 120, 130 ya da 140.</returns>
    public static int Sinirla(int yuzde)
    {
        int sinirli = Math.Clamp(yuzde, EnKucuk, EnBuyuk);
        return (int)Math.Round(sinirli / (double)Adim, MidpointRounding.AwayFromZero) * Adim;
    }

    /// <summary>
    /// Ekranın mantıksal çalışma alanından otomatik oranı hesaplar.
    /// </summary>
    /// <remarks>
    /// yüzde = taban10(110 × min(G / 1806, Y / 947)), %100–%180 aralığında. En küçük oran (min) alınır ki geniş
    /// (21:9) ekranda yükseklik sınırlasın, dikeyde taşma olmasın. Tamsayı aritmetiği: sınırda (1806x947) kayan
    /// nokta yuvarlaması 109,99'a düşürmesin.
    /// </remarks>
    /// <param name="genislik">Çalışma alanının genişliği, mantıksal piksel (fiziksel px / Windows ölçeği).</param>
    /// <param name="yukseklik">Çalışma alanının yüksekliği, mantıksal piksel.</param>
    /// <returns>100, 110 … 180.</returns>
    public static int OtomatikHesapla(int genislik, int yukseklik)
    {
        long yatay = (long)ReferansYuzde * Math.Max(0, genislik) / ReferansEkran.Width;
        long dikey = (long)ReferansYuzde * Math.Max(0, yukseklik) / ReferansEkran.Height;
        long yuzde = Math.Min(yatay, dikey) / Adim * Adim;
        return (int)Math.Clamp(yuzde, EnKucuk, OtomatikEnBuyuk);
    }

    /// <summary>
    /// Ekranın ölçüsünü kaydeder; Otomatik seçiliyse oranı ona göre uygular.
    /// </summary>
    /// <param name="mantiksalAlan">Pencerenin bulunduğu monitörün çalışma alanı, mantıksal piksel.</param>
    public static void EkraniOlc(Size mantiksalAlan)
    {
        EkranYuzdesi = OtomatikHesapla(mantiksalAlan.Width, mantiksalAlan.Height);
        if (OtomatikMi)
            Kur(EkranYuzdesi, otomatik: true);
    }

    /// <summary>
    /// Otomatik'i seçer: son ölçülen ekranın oranı uygulanır, ekran değişince yeniden hesaplanır.
    /// </summary>
    public static void OtomatikSec() => Kur(EkranYuzdesi, otomatik: true);

    /// <summary>
    /// Ayarlar ekranında gösterilecek elle seçenekler: %100, %110 … %140.
    /// </summary>
    public static IEnumerable<int> Secenekler()
    {
        for (int yuzde = EnKucuk; yuzde <= EnBuyuk; yuzde += Adim)
            yield return yuzde;
    }

    /// <summary>
    /// Elle seçilen oranı uygular (Otomatik kapanır): DevExpress'in varsayılan yazısını büyütür, şablon
    /// stillerini yeniden kurar.
    /// </summary>
    /// <param name="yuzde">Yeni oran, yüzde olarak; aralık dışıysa sınırlanır.</param>
    public static void Uygula(int yuzde) => Kur(Sinirla(yuzde), otomatik: false);

    private static void Kur(int yuzde, bool otomatik)
    {
        OtomatikMi = otomatik;
        // İlk çağrı %100 olsa da uygulanır: denetimlerin taban yazısı 10 puntoya çıkar.
        if (taban != null && yuzde == Yuzde)
            return;
        // İlk çağrıda DevExpress'in değiştirilmemiş varsayılan yazısı saklanır; oranlar hep ona göre hesaplanır.
        taban ??= (Font)AppearanceObject.DefaultFont.Clone();
        Yuzde = yuzde;
        WindowsFormsSettings.DefaultFont = new Font(
            taban.FontFamily,
            taban.Size * DenetimOrani,
            taban.Style
        );
        Sablon.StilleriYenile();
        Degisti?.Invoke();
    }

    /// <summary>
    /// Bir sayıyı (96 DPI'daki px) seçili oranla büyütür.
    /// </summary>
    public static int Olcekle(int deger) => (int)Math.Round(deger * Oran);

    /// <summary>
    /// Bir sayıyı (96 DPI'daki px) denetim oranıyla büyütür: şeritteki kutu ve düğmelerin konum ve boyutu için.
    /// </summary>
    public static int DenetimOlcekle(int deger) => (int)Math.Round(deger * DenetimOrani);

    /// <summary>
    /// Koddan verilen bir yazı tipini seçili oranla büyütür; %100'de aynısını döndürür.
    /// </summary>
    public static Font Olcekle(Font yazi) =>
        Yuzde == EnKucuk ? yazi : new Font(yazi.FontFamily, yazi.Size * Oran, yazi.Style);

    /// <summary>
    /// CSS metnindeki px değerlerini verilen oranla büyütür; 1px ve daha küçükleri (ince çizgiler) olduğu gibi bırakır.
    /// </summary>
    /// <param name="css">Şablonun stil metni.</param>
    /// <param name="oran">Çarpan; 1 ise metin değişmez.</param>
    /// <returns>Büyütülmüş stil metni.</returns>
    public static string CssOlcekle(string css, float oran)
    {
        if (oran == 1f)
            return css;
        return pikselDeseni.Replace(css, eslesme =>
        {
            double deger = double.Parse(eslesme.Groups[1].Value, CultureInfo.InvariantCulture);
            if (Math.Abs(deger) <= 1)
                return eslesme.Value;
            long yeni = (long)Math.Round(deger * oran, MidpointRounding.AwayFromZero);
            return yeni.ToString(CultureInfo.InvariantCulture) + "px";
        });
    }

    /// <summary>
    /// Menü için CSS büyütme: yazı boyutları (simgeler dahil) oranla büyür, dikey boşluklar aynı oranla
    /// küçülür, yatay boşluklar ve genişlikler değişmez.
    /// </summary>
    /// <remarks>
    /// Menü pencerenin bütün yüksekliğini kullanıyor (%125 ekranda 947 px'te %100 yazıyla bile ~%96'sı dolu);
    /// her şey oranla büyüseydi %110'da Personel ve Ayarlar pencerenin altında kalırdı. Satır yazıları büyür,
    /// satır araları daralır; %140'ta da menü aynı yüksekliğe sığar. Menünün genişliği sabittir (ana pencere,
    /// en büyük yazıya göre); önceden genişlik ve yatay boşluklar da oranla değiştiği için yazının panele oranı
    /// aynı kalıyor, menü yalnız genişliyormuş gibi görünüyordu (Güray, 21.12; %100→%110'da "Üyeler" 49→54 px
    /// büyümüştü, panel de 270→298 px).
    /// </remarks>
    /// <param name="css">Menü şablonunun stil metni.</param>
    /// <param name="oran">Çarpan; 1 ise metin değişmez.</param>
    /// <returns>Yazıları büyütülmüş, dikey boşlukları daraltılmış stil metni.</returns>
    public static string MenuCssOlcekle(string css, float oran)
    {
        if (oran == 1f)
            return css;
        return bildirimDeseni.Replace(css, bildirim =>
        {
            string ozellik = bildirim.Groups[1].Value;
            string deger = bildirim.Groups[3].Value;
            string yeni =
                ozellik == "font-size"
                    ? CssOlcekle(deger, oran)
                    : DikeyBosluguOlcekle(ozellik, deger, MenuDikeyCarpani(oran));
            return ozellik + bildirim.Groups[2].Value + yeni;
        });
    }

    /// <summary>
    /// Menünün dikey boşluk çarpanı: %140'a kadar 1 / oran (menü aynı yükseklikte kalır); üstünde (yalnız
    /// Otomatik, büyük ekran) %140'taki hâlinden itibaren her şey birlikte büyür.
    /// </summary>
    /// <remarks>
    /// Otomatik %180'e ancak mantıksal yüksekliği ≥ 1549 px olan ekranda çıkar; %140'taki menü 947 px'e
    /// sığıyor, 180/140 kat büyüyünce ~1220 px olur, sığar. 1 / oran sürseydi büyük ekranda satırlar
    /// sıkışıp altta boşluk kalırdı.
    /// </remarks>
    /// <param name="oran">Yazı boyutu çarpanı.</param>
    public static float MenuDikeyCarpani(float oran) =>
        oran <= ElleEnBuyukOran ? 1f / oran : oran / (ElleEnBuyukOran * ElleEnBuyukOran);

    /// <summary>
    /// Elle seçilebilen en büyük oran, çarpan olarak (1,4); menü genişliği ve dikey boşluklar bu orana göre
    /// tasarlandı, otomatik değer bunu aşınca onlar da oranla büyür.
    /// </summary>
    public const float ElleEnBuyukOran = EnBuyuk / 100f;

    /// <summary>
    /// Bir padding/margin bildiriminde yalnız üst ve alt değerleri çarpar; sol ve sağ değerler kalır.
    /// </summary>
    /// <param name="ozellik">padding, margin ya da padding-top gibi tek kenarlı hâli.</param>
    /// <param name="deger">Bildirimin değeri, örneğin "12px 14px".</param>
    /// <param name="carpan">Dikey değerlere uygulanacak çarpan.</param>
    /// <returns>Yeni değer metni.</returns>
    public static string DikeyBosluguOlcekle(string ozellik, string deger, float carpan)
    {
        if (ozellik.EndsWith("-left") || ozellik.EndsWith("-right"))
            return deger;
        if (ozellik.EndsWith("-top") || ozellik.EndsWith("-bottom"))
            return CssOlcekle(deger, carpan);
        string[] parcalar = deger.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string Dikey(string parca) => CssOlcekle(parca, carpan);
        string sonuc = parcalar.Length switch
        {
            1 => Dikey(parcalar[0]) + " " + parcalar[0],
            2 => Dikey(parcalar[0]) + " " + parcalar[1],
            3 => Dikey(parcalar[0]) + " " + parcalar[1] + " " + Dikey(parcalar[2]),
            4 => Dikey(parcalar[0])
                + " "
                + parcalar[1]
                + " "
                + Dikey(parcalar[2])
                + " "
                + parcalar[3],
            _ => deger.Trim(),
        };
        // Bildirimin sonundaki boşluk (";" ya da "}" öncesi) korunur.
        return sonuc + deger.Substring(deger.TrimEnd().Length);
    }

    private static readonly Regex bildirimDeseni = new Regex(
        @"(?<![\w-])(font-size|padding(?:-[a-z]+)?|margin(?:-[a-z]+)?)(\s*:\s*)([^;}]+)",
        RegexOptions.CultureInvariant
    );

    /// <summary>
    /// Modüldeki ya da penceredeki düğme ve giriş kutularının yazısını seçili yazı boyutuna getirir.
    /// </summary>
    /// <remarks>
    /// WXI teması düğme (SimpleButton) ve kutu (TextEdit, ComboBoxEdit …) yazısını kendisi veriyor,
    /// <see cref="WindowsFormsSettings.DefaultFont"/>'u izlemiyor (VM'de %140'ta etiketler büyüdü, düğmeler
    /// ve kutular aynı kaldı). Bu yüzden onlara varsayılan yazı açıkça verilir. Koddan kendi yazısı
    /// verilmiş denetime dokunulmaz. %100'de de uygulanır (taban 10 punto).
    /// </remarks>
    /// <param name="kok">Modül ya da form; bütün alt denetimleri gezilir.</param>
    public static void DenetimlereUygula(Control kok)
    {
        if (taban == null)
            return;
        Font yazi = AppearanceObject.DefaultFont;
        foreach (Control denetim in kok.Controls)
        {
            if (denetim is SimpleButton dugme && !dugme.Appearance.Options.UseFont)
            {
                dugme.Appearance.Font = yazi;
                dugme.Appearance.Options.UseFont = true;
            }
            else if (denetim is BaseEdit kutu && !kutu.Properties.Appearance.Options.UseFont)
            {
                kutu.Properties.Appearance.Font = yazi;
                kutu.Properties.Appearance.Options.UseFont = true;
                if (kutu.Properties is RepositoryItemComboBox liste)
                {
                    liste.AppearanceDropDown.Font = yazi;
                    liste.AppearanceDropDown.Options.UseFont = true;
                }
            }
            DenetimlereUygula(denetim);
        }
    }

    /// <summary>
    /// Grafiğin başlık, gösterge ve eksen yazılarını denetim oranıyla büyütür (öbür DevExpress yazılarıyla aynı boy).
    /// </summary>
    /// <remarks>
    /// ChartControl kendi yazı tiplerini kullanır, DevExpress'in varsayılan yazısını izlemez.
    /// Grafik kurulduktan sonra (başlıklar ve eksenler eklendikten sonra) bir kez çağrılır.
    /// </remarks>
    public static void GrafigiOlcekle(ChartControl grafik)
    {
        float oran = DenetimOrani;
        if (taban == null || oran == 1f)
            return;
        Font Buyut(Font yazi) => new Font(yazi.FontFamily, yazi.Size * oran, yazi.Style);
        foreach (ChartTitle baslik in grafik.Titles)
            baslik.Font = Buyut(baslik.Font);
        grafik.Legend.Font = Buyut(grafik.Legend.Font);
        if (grafik.Diagram is not XYDiagram diyagram)
            return;
        List<Axis2D> eksenler = new List<Axis2D> { diyagram.AxisX, diyagram.AxisY };
        eksenler.AddRange(diyagram.SecondaryAxesY.Cast<Axis2D>());
        foreach (Axis2D eksen in eksenler)
        {
            eksen.Label.Font = Buyut(eksen.Label.Font);
            eksen.Title.Font = Buyut(eksen.Title.Font);
        }
    }
}
