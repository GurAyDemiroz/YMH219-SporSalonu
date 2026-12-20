using DevExpress.LookAndFeel;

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

    /// <summary>
    /// Tema düğmesinde gösterilecek Segoe MDL2 Assets simgesi: koyu temada güneş, açık temada ay.
    /// </summary>
    public static string DugmeSimgesi => Koyu ? "" : "";

    /// <summary>
    /// Verilen temayı bütün uygulamaya uygular.
    /// </summary>
    /// <param name="koyu">Koyu tema için <see langword="true"/>.</param>
    public static void Uygula(bool koyu)
    {
        Koyu = koyu;
        UserLookAndFeel.Default.SetSkinStyle(TemaAdi, koyu ? KoyuPalet : AcikPalet);
        // Vurgunun yazı tonu zemine göre seçildiği için stiller de yenilenir.
        Sablon.StilleriYenile();
    }

    /// <summary>
    /// Açık temadan koyuya ya da koyudan açığa geçer.
    /// </summary>
    public static void Degistir()
    {
        Uygula(!Koyu);
    }
}
