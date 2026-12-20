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
}
