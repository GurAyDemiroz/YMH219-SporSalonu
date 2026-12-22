using DevExpress.Utils;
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
    /// 96 DPI'ya göre verilen bir uzunluğu denetim oranıyla (taban 10 punto × yazı boyutu), sonra ekran ölçeğiyle
    /// büyütür: şerit yüksekliği, kutu ve düğme konum/boyutları için.
    /// </summary>
    /// <remarks>
    /// Düğme ve kutu yazısı %100'de de 8,25'ten 10 puntoya büyüdüğü için (<see cref="YaziBoyutu.TemelPunto"/>)
    /// onları taşıyan kutular da aynı oranla büyür, yazı kesilmez. HTML alanları <see cref="Olcekli"/> ile kalır.
    /// </remarks>
    protected int DenetimOlcekli(int deger) =>
        LogicalToDeviceUnits(YaziBoyutu.DenetimOlcekle(deger));

    /// <summary>
    /// 96 DPI'ya göre verilen genişliği ya da yatay konumu genişlik oranıyla (<see cref="YaziBoyutu.GenislikOrani"/>),
    /// sonra ekran ölçeğiyle büyütür: kutu/düğme genişlikleri ve şeritteki x konumları için.
    /// </summary>
    protected int YatayOlcekli(int deger) =>
        LogicalToDeviceUnits(YaziBoyutu.GenislikOlcekle(deger));

    /// <summary>
    /// 96 DPI'ya göre verilen konumu büyütür: x genişlik oranıyla, y denetim oranıyla, sonra ekran ölçeğiyle.
    /// </summary>
    /// <remarks>
    /// Kodda yerleştirilen denetimlerin yazısı ve HTML içerik ölçekle büyüyor, piksel konumları büyümüyor;
    /// şeritteki kutular bu yüzden yan yana dizilirken birbirinin üstüne biniyordu.
    /// </remarks>
    protected Point Konum(int x, int y) => new Point(YatayOlcekli(x), DenetimOlcekli(y));

    /// <summary>
    /// 96 DPI'ya göre verilen boyutu büyütür: genişlik genişlik oranıyla, yükseklik denetim oranıyla.
    /// </summary>
    protected Size Boyut(int genislik, int yukseklik) =>
        new Size(YatayOlcekli(genislik), DenetimOlcekli(yukseklik));

    /// <summary>
    /// Sağa yaslı denetimin konumu: şeridin sağ kenarından <paramref name="sagdan"/> birim içeride.
    /// </summary>
    protected Point SagKonum(Control serit, int sagdan, int y) =>
        new Point(serit.Width - YatayOlcekli(sagdan), DenetimOlcekli(y));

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
    /// ikincil renk ve varsayılan yazıdan bir punto büyük.
    /// </summary>
    /// <remarks>
    /// Varsayılan yazı seçili yazı boyutuyla büyüdüğü için sayaç da onunla birlikte büyür.
    /// Önceden yalnız Turnike'nin sayacı büyüktü; öbür ekranlarınki düğme yazısıyla aynı boydaydı.
    /// Fark 21.12'de iki puntodan bire indi: düğme yazısı 8,25 → 10 punto oldu, sayaç yine ondan büyük
    /// (%100'de 10,25 → 11 punto) ama dar ekranda sağdaki düğmelere yer kalır.
    /// </remarks>
    protected static void SayacBicimle(LabelControl sayac)
    {
        Tema.IkincilYaziyaBoya(sayac);
        sayac.Appearance.FontSizeDelta = 1;
        sayac.Appearance.Options.UseFont = true;
    }

    /// <summary>
    /// Şeritteki sayacın genişliğini sağındaki denetime kadar sınırlar; yer yetmezse yazı "…" ile kısalır.
    /// </summary>
    /// <remarks>
    /// Büyük yazıda dar ekranda (ör. 1024 px ya da %140) sayaç sağdaki düğmelerin altına giriyordu.
    /// Sağdaki denetim sağa yaslı olduğu için pencere boyutu değişince yer değiştirir; genişlik o an yeniden hesaplanır.
    /// </remarks>
    /// <param name="sayac">Şeritteki sayaç ya da özet yazısı.</param>
    /// <param name="sagdaki">Sayacın sağındaki ilk denetim (düğme ya da etiket).</param>
    protected void SayaciSigdir(LabelControl sayac, Control sagdaki)
    {
        sayac.AutoSizeMode = LabelAutoSizeMode.None;
        sayac.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
        sayac.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
        sayac.Height = DenetimOlcekli(26); // Bir satır sayaç yazısı (varsayılan + 1 punto) rahat sığar.
        void Sigdir() => sayac.Width = Math.Max(0, sagdaki.Left - YatayOlcekli(12) - sayac.Left);
        sagdaki.LocationChanged += (s, e) => Sigdir();
        sayac.LocationChanged += (s, e) => Sigdir();
        Sigdir();
    }

    /// <summary>
    /// Bütünüyle dikey kaydırılan bir sayfa kurar: <paramref name="icerik"/> sayfanın genişliğinde, yüksekliği
    /// modülün verdiği kadar; fare tekeri sayfanın her yerinde (liste, grafik, kartlar üstünde de) sayfayı kaydırır.
    /// </summary>
    /// <remarks>
    /// Pano ve Ölçümler bölümleri alt alta dizer; ekrana sığdırmak yerine sayfa kayar (Güray, 21.12).
    /// Listeler, grafikler ve HTML kartlar tekeri kendileri tüketiyor (liste kendi içinde kaymaya çalışıyor),
    /// bu yüzden teker olayı bütün alt denetimlerden sayfaya yönlendirilir.
    /// </remarks>
    /// <param name="icerik">Bölümleri (Dock = Top) taşıyan panel; yüksekliğini modül verir.</param>
    /// <param name="yerlestir">Sayfanın boyutu değişince çağrılır: modül bölüm yüksekliklerini ve içeriğin
    /// yüksekliğini burada hesaplar.</param>
    /// <returns>Modüle Dock = Fill eklenecek sayfa.</returns>
    protected static XtraScrollableControl KaydirilanSayfaKur(Control icerik, Action yerlestir)
    {
        XtraScrollableControl sayfa = new XtraScrollableControl
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            // Listedeki bir karta tıklanınca sayfa o denetimi göstermek için kendi kendine kaymasın.
            AlwaysScrollActiveControlIntoView = false,
        };
        icerik.Location = Point.Empty;
        sayfa.Controls.Add(icerik);
        bool yerlesiyor = false;
        void Yerlestir()
        {
            if (yerlesiyor)
                return;
            yerlesiyor = true;
            try
            {
                yerlestir();
                icerik.Width = sayfa.ClientSize.Width;
            }
            finally
            {
                yerlesiyor = false;
            }
        }
        sayfa.Resize += (s, e) => Yerlestir();
        sayfa.ClientSizeChanged += (s, e) => Yerlestir();

        void Tekerlek(object? gonderen, MouseEventArgs e)
        {
            DXMouseEventArgs.GetMouseArgs(e).Handled = true;
            int y = -sayfa.AutoScrollPosition.Y - e.Delta;
            sayfa.AutoScrollPosition = new Point(0, Math.Max(0, y));
        }
        void Bagla(Control denetim)
        {
            denetim.MouseWheel += Tekerlek;
            denetim.ControlAdded += (s, e) =>
            {
                if (e.Control != null)
                    Bagla(e.Control);
            };
            foreach (Control alt in denetim.Controls)
                Bagla(alt);
        }
        Bagla(icerik);
        return sayfa;
    }

    /// <summary>
    /// Bölüm başlığı: kalın, bölümün en üstünde, solda biraz boşlukla. Pano'nun ve Ölçümler'in bölümleri aynı biçimde.
    /// </summary>
    protected void BolumBasligiKur(LabelControl baslik, string metin)
    {
        baslik.Dock = DockStyle.Top;
        baslik.AutoSizeMode = LabelAutoSizeMode.None;
        baslik.Height = Olcekli(34);
        baslik.Padding = new Padding(Olcekli(10), Olcekli(8), 0, 0);
        baslik.Appearance.Font = YaziBoyutu.Olcekle(new Font("Segoe UI", 11F, FontStyle.Bold));
        baslik.Text = metin;
    }
}
