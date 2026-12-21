using System.Globalization;
using System.Text.RegularExpressions;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;

namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// Kullanıcının seçtiği yazı boyutu: %100 (bugünkü görünüm) ile %140 arasında, onar onar.
/// </summary>
/// <remarks>
/// Seçilen oran üç yere birden uygulanır: DevExpress denetimlerinin varsayılan yazısı
/// (<see cref="WindowsFormsSettings.DefaultFont"/>), HTML şablonlarının CSS'indeki bütün px değerleri
/// (yazı, kutu, boşluk aynı oranla büyür; sayfa yakınlaştırılmış gibi olur) ve modüllerin koddan verdiği
/// konum/boyutlar (<c>ModulTemeli.Olcekli</c>). Üst sınır %140: Windows %125 ölçekte 1806x947 ekranda
/// en büyük pencere (program formu) bu oranda bile kaydırmayla açılabiliyor, menü ve şeritler sığıyor.
/// Giriş ekranı bu ayardan etkilenmez; tercih giriş yapıldıktan sonra uygulanır.
/// </remarks>
public static class YaziBoyutu
{
    /// <summary>
    /// En küçük oran (yüzde); bugünkü görünüm.
    /// </summary>
    public const int EnKucuk = 100;

    /// <summary>
    /// En büyük oran (yüzde).
    /// </summary>
    public const int EnBuyuk = 140;

    /// <summary>
    /// Ayarlar ekranındaki adım.
    /// </summary>
    public const int Adim = 10;

    /// <summary>
    /// Seçili oran, yüzde olarak (100 = bugünkü görünüm).
    /// </summary>
    public static int Yuzde { get; private set; } = EnKucuk;

    /// <summary>
    /// Seçili oran, çarpan olarak (1,0 – 1,4).
    /// </summary>
    public static float Oran => Yuzde / 100f;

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
    /// Ayarlar ekranında gösterilecek seçenekler: %100, %110 … %140.
    /// </summary>
    public static IEnumerable<int> Secenekler()
    {
        for (int yuzde = EnKucuk; yuzde <= EnBuyuk; yuzde += Adim)
            yield return yuzde;
    }

    /// <summary>
    /// Oranı uygular: DevExpress'in varsayılan yazısını büyütür, şablon stillerini yeniden kurar.
    /// </summary>
    /// <param name="yuzde">Yeni oran, yüzde olarak; aralık dışıysa sınırlanır.</param>
    public static void Uygula(int yuzde)
    {
        yuzde = Sinirla(yuzde);
        if (yuzde == Yuzde)
            return;
        // İlk değişiklikte bugünkü varsayılan yazı saklanır; oranlar hep ona göre hesaplanır.
        taban ??= (Font)AppearanceObject.DefaultFont.Clone();
        Yuzde = yuzde;
        WindowsFormsSettings.DefaultFont = new Font(
            taban.FontFamily,
            taban.Size * Oran,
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
    /// Menü için CSS büyütme: yazı boyutları oranla büyür, iç ve dış boşluklar aynı oranla küçülür.
    /// </summary>
    /// <remarks>
    /// Menü pencerenin bütün yüksekliğini kullanıyor (%125 ekranda 947 px'te %100 yazıyla bile ~%96'sı dolu);
    /// her şey oranla büyüseydi %110'da Personel ve Ayarlar pencerenin altında kalırdı. Satır yazıları büyür,
    /// satır araları daralır; %140'ta da menü aynı yüksekliğe sığar. Boşluklar oranın karesiyle daraltıldığında
    /// (ilk deneme) yatay boşluklar da çok sıkışıyordu, menünün altında ~150 px boş kalıyordu. Genişlik ve
    /// logo gibi öbür px değerleri değişmez (menünün genişliği koddan, oranla verilir).
    /// </remarks>
    /// <param name="css">Menü şablonunun stil metni.</param>
    /// <param name="oran">Çarpan; 1 ise metin değişmez.</param>
    /// <returns>Yazıları büyütülmüş, boşlukları daraltılmış stil metni.</returns>
    public static string MenuCssOlcekle(string css, float oran)
    {
        if (oran == 1f)
            return css;
        return bildirimDeseni.Replace(css, bildirim =>
        {
            bool yazi = bildirim.Groups[1].Value == "font-size";
            float carpan = yazi ? oran : 1f / oran;
            return bildirim.Groups[1].Value
                + bildirim.Groups[2].Value
                + CssOlcekle(bildirim.Groups[3].Value, carpan);
        });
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
    /// verilmiş denetime dokunulmaz. %100'de hiçbir şey değişmez.
    /// </remarks>
    /// <param name="kok">Modül ya da form; bütün alt denetimleri gezilir.</param>
    public static void DenetimlereUygula(Control kok)
    {
        if (Yuzde == EnKucuk)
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
    /// Grafiğin başlık, gösterge ve eksen yazılarını seçili oranla büyütür.
    /// </summary>
    /// <remarks>
    /// ChartControl kendi yazı tiplerini kullanır, DevExpress'in varsayılan yazısını izlemez.
    /// Grafik kurulduktan sonra (başlıklar ve eksenler eklendikten sonra) bir kez çağrılır.
    /// </remarks>
    public static void GrafigiOlcekle(ChartControl grafik)
    {
        if (Yuzde == EnKucuk)
            return;
        foreach (ChartTitle baslik in grafik.Titles)
            baslik.Font = Olcekle(baslik.Font);
        grafik.Legend.Font = Olcekle(grafik.Legend.Font);
        if (grafik.Diagram is not XYDiagram diyagram)
            return;
        List<Axis2D> eksenler = new List<Axis2D> { diyagram.AxisX, diyagram.AxisY };
        eksenler.AddRange(diyagram.SecondaryAxesY.Cast<Axis2D>());
        foreach (Axis2D eksen in eksenler)
        {
            eksen.Label.Font = Olcekle(eksen.Label.Font);
            eksen.Title.Font = Olcekle(eksen.Title.Font);
        }
    }
}
