using System.Text;
using DevExpress.Utils;
using DevExpress.Utils.Svg;

namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// Menüdeki logonun SVG resmini vurgu rengine boyayıp HTML şablonlarına verir.
/// </summary>
/// <remarks>
/// Logo.svg gömülü bir şablon dosyasıdır; dolgu rengi yerine VURGU_RENGI yazar. HTML şablonu logoyu
/// &lt;img src="logo"&gt; ile, denetimin HtmlImages özelliğine verilen <see cref="Resimler"/> koleksiyonundan alır.
/// Pencere ve görev çubuğu simgesi ise sabit logo.ico'dur (neon yeşil).
/// </remarks>
public static class Logo
{
    /// <summary>
    /// HTML şablonlarının resim koleksiyonu; içinde "logo" adlı tek resim var.
    /// </summary>
    public static readonly SvgImageCollection Resimler = new SvgImageCollection();

    static Logo()
    {
        Yenile();
    }

    /// <summary>
    /// Logoyu seçili vurgu rengiyle yeniden oluşturur.
    /// </summary>
    public static void Yenile()
    {
        string svg = Sablon.Oku("Logo.svg").Replace("VURGU_RENGI", Vurgu.Secili.Renk);
        using MemoryStream akis = new MemoryStream(Encoding.UTF8.GetBytes(svg));
        SvgImage resim = SvgImage.FromStream(akis);
        Resimler.Clear();
        Resimler.Add("logo", resim);
    }

    /// <summary>
    /// Pencerenin başlık ve görev çubuğu simgesini gömülü logo.ico yapar.
    /// </summary>
    public static void SimgeyiKoy(DevExpress.XtraEditors.XtraForm pencere)
    {
        using Stream? simge = typeof(Logo).Assembly.GetManifestResourceStream("logo.ico");
        if (simge != null)
            pencere.IconOptions.Icon = new Icon(simge);
    }
}
