using DevExpress.XtraEditors;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Ana penceredeki içerik alanında gösterilen ekranların (modüllerin) ortak temeli.
/// </summary>
/// <remarks>
/// Ana pencere modülleri yalnız bu sınıf üzerinden tanır; yeni bir ekran eklemek için
/// bu sınıftan türetmek ve ana penceredeki menü listesine bir satır eklemek yeterlidir.
/// </remarks>
public abstract class ModulTemeli : XtraUserControl
{
    /// <summary>
    /// Üst başlıkta gösterilen ekran adı.
    /// </summary>
    public abstract string Baslik { get; }

    /// <summary>
    /// Üst başlığın altında gösterilen kısa açıklama.
    /// </summary>
    public virtual string Aciklama => "";

    /// <summary>
    /// Modül her ekrana geldiğinde çağrılır; veriyi veritabanından yeniden okumak için ezilir.
    /// </summary>
    public virtual void Yenile() { }

    /// <summary>
    /// 96 DPI'ya göre verilen konumu ekran ölçeğine göre büyütür (%100'de aynı, %125'te 1,25 katı).
    /// </summary>
    /// <remarks>
    /// Kodda yerleştirilen denetimlerin yazısı ve HTML içerik ölçekle büyüyor, piksel konumları büyümüyor;
    /// şeritteki kutular bu yüzden yan yana dizilirken birbirinin üstüne biniyordu.
    /// </remarks>
    protected Point Konum(int x, int y) => new Point(LogicalToDeviceUnits(x), LogicalToDeviceUnits(y));

    /// <summary>
    /// 96 DPI'ya göre verilen boyutu ekran ölçeğine göre büyütür.
    /// </summary>
    protected Size Boyut(int genislik, int yukseklik) =>
        new Size(LogicalToDeviceUnits(genislik), LogicalToDeviceUnits(yukseklik));

    /// <summary>
    /// Sağa yaslı denetimin konumu: şeridin sağ kenarından <paramref name="sagdan"/> birim içeride.
    /// </summary>
    protected Point SagKonum(Control serit, int sagdan, int y) =>
        new Point(serit.Width - LogicalToDeviceUnits(sagdan), LogicalToDeviceUnits(y));
}
