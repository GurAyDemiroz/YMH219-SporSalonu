using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;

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

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // Düğme ve kutuların yazısı temadan geliyor; seçili yazı boyutu burada verilir.
        YaziBoyutu.DenetimlereUygula(this);
    }

    /// <summary>
    /// Modül her ekrana geldiğinde çağrılır; veriyi veritabanından yeniden okumak için ezilir.
    /// </summary>
    public virtual void Yenile() { }

    /// <summary>
    /// 96 DPI'ya göre verilen bir uzunluğu önce yazı boyutu oranıyla, sonra ekran ölçeğiyle büyütür.
    /// </summary>
    /// <remarks>
    /// %100 yazıda ve %100 ekranda sayı aynı kalır; %125 ekranda 1,25 katı, %120 yazıyla birlikte 1,5 katı olur.
    /// Şerit yükseklikleri, kutu genişlikleri ve grafik yükseklikleri bununla verilir ki yazı büyüyünce
    /// kutuya sığsın.
    /// </remarks>
    protected int Olcekli(int deger) => LogicalToDeviceUnits(YaziBoyutu.Olcekle(deger));

    /// <summary>
    /// 96 DPI'ya göre verilen konumu yazı boyutu ve ekran ölçeğine göre büyütür (%100'de aynı, %125'te 1,25 katı).
    /// </summary>
    /// <remarks>
    /// Kodda yerleştirilen denetimlerin yazısı ve HTML içerik ölçekle büyüyor, piksel konumları büyümüyor;
    /// şeritteki kutular bu yüzden yan yana dizilirken birbirinin üstüne biniyordu.
    /// </remarks>
    protected Point Konum(int x, int y) => new Point(Olcekli(x), Olcekli(y));

    /// <summary>
    /// 96 DPI'ya göre verilen boyutu yazı boyutu ve ekran ölçeğine göre büyütür.
    /// </summary>
    protected Size Boyut(int genislik, int yukseklik) =>
        new Size(Olcekli(genislik), Olcekli(yukseklik));

    /// <summary>
    /// Sağa yaslı denetimin konumu: şeridin sağ kenarından <paramref name="sagdan"/> birim içeride.
    /// </summary>
    protected Point SagKonum(Control serit, int sagdan, int y) =>
        new Point(serit.Width - Olcekli(sagdan), Olcekli(y));

    /// <summary>
    /// Renk, tema ya da yazı boyutu değişip şablon stilleri yenilenince çalışacak işi kaydeder.
    /// </summary>
    /// <remarks>
    /// Yazı boyutu değişince ana pencere açık modülleri atıp yeniden kurar; kayıt modül atılınca silinir,
    /// atılmış modülün grafiğine renk verilmeye çalışılmaz.
    /// </remarks>
    protected void StilDegisince(Action eylem)
    {
        Sablon.StillerYenilendi += eylem;
        Disposed += (s, e) => Sablon.StillerYenilendi -= eylem;
    }

    /// <summary>
    /// Şeritteki sayaç/özet yazısını ('301 / 301 üye · 96 aktif' gibi) bütün ekranlarda aynı biçime getirir:
    /// ikincil renk ve varsayılan yazıdan iki punto büyük.
    /// </summary>
    /// <remarks>
    /// Varsayılan yazı seçili yazı boyutuyla büyüdüğü için sayaç da onunla birlikte büyür.
    /// Önceden yalnız Turnike'nin sayacı büyüktü; öbür ekranlarınki düğme yazısıyla aynı boydaydı.
    /// </remarks>
    protected static void SayacBicimle(LabelControl sayac)
    {
        Tema.IkincilYaziyaBoya(sayac);
        sayac.Appearance.FontSizeDelta = 2;
        sayac.Appearance.Options.UseFont = true;
    }
}
