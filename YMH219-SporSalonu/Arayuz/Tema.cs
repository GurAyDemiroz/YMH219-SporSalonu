using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// Uygulamanın açık ve koyu teması arasında geçiş yapar.
/// </summary>
/// <remarks>
/// İkisi de DevExpress'in Windows 11 görünümlü WXI temasıdır, yalnız renk paleti değişir.
/// HTML şablonlarındaki @ ile başlayan renkler temadan okunduğu için ekranlar kendiliğinden uyar.
/// </remarks>
public static class Tema
{
    private const string TemaAdi = "WXI";
    private const string AcikPalet = "Clearness";
    private const string KoyuPalet = "Darkness";

    /// <summary>
    /// Şu an koyu tema mı kullanılıyor.
    /// </summary>
    public static bool Koyu { get; private set; }

    private static readonly List<LabelControl> ikincilEtiketler = new List<LabelControl>();

    /// <summary>
    /// İkincil yazının (kart altı satırı, açıklama, sayaç) rengi, #RRGGBB biçiminde.
    /// </summary>
    /// <remarks>
    /// DevExpress'in DisabledText rengi devre dışı denetim içindir; koyu temada kart zemininde
    /// karşıtlığı 2,2:1 kalıyordu. Bu iki ton zeminde en az 4,5:1 verir (koyuda #2C2C2C üstünde ~5,9:1,
    /// açıkta beyaz üstünde ~6,1:1) ve ana yazıdan yine ayırt edilir.
    /// </remarks>
    public static string IkincilYazi => Koyu ? "#A8A8A8" : "#5F6368";

    /// <summary>
    /// <see cref="IkincilYazi"/> rengi <see cref="Color"/> olarak.
    /// </summary>
    public static Color IkincilYaziRengi => ColorTranslator.FromHtml(IkincilYazi);

    /// <summary>
    /// Etiketi ikincil yazı rengine boyar; tema değişince yeniden boyanır.
    /// </summary>
    /// <param name="etiket">Sayaç ya da açıklama etiketi.</param>
    public static void IkincilYaziyaBoya(LabelControl etiket)
    {
        ikincilEtiketler.Add(etiket);
        etiket.Disposed += (s, e) => ikincilEtiketler.Remove(etiket);
        etiket.Appearance.ForeColor = IkincilYaziRengi;
        etiket.Appearance.Options.UseForeColor = true;
    }

    /// <summary>
    /// Verilen temayı bütün uygulamaya uygular.
    /// </summary>
    /// <param name="koyu">Koyu tema için <see langword="true"/>.</param>
    public static void Uygula(bool koyu)
    {
        Koyu = koyu;
        UserLookAndFeel.Default.SetSkinStyle(TemaAdi, koyu ? KoyuPalet : AcikPalet);
        foreach (LabelControl etiket in ikincilEtiketler)
            etiket.Appearance.ForeColor = IkincilYaziRengi;
        // Vurgunun yazı tonu zemine göre seçildiği için stiller de yenilenir.
        Sablon.StilleriYenile();
    }
}
