using System.Globalization;
using DevExpress.Utils.Html;
using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Moduller;

namespace YMH219_SporSalonu;

/// <summary>
/// Uygulamanın ana penceresi: solda HTML menü, üstte başlık, ortada seçili modül.
/// </summary>
/// <remarks>
/// Her modül ilk açıldığında bir kez oluşturulur ve saklanır; menüde geri dönüldüğünde
/// aynı nesne yeniden gösterilir ve yalnız verisi yenilenir.
/// </remarks>
public partial class AnaForm : XtraForm
{
    /// <summary>
    /// Menü öğesinin id'si → o modülü oluşturan fonksiyon. Menüdeki sıra HTML şablonundadır.
    /// </summary>
    private readonly Dictionary<string, Func<ModulTemeli>> modulUreticileri;

    private readonly Dictionary<string, ModulTemeli> acilanModuller =
        new Dictionary<string, ModulTemeli>();

    private string? seciliModulId;

    /// <summary>
    /// Pencerenin en küçük boyutu, ekran pikseli olarak (100% ölçekte): bu genişlikte üye kartının
    /// bütün sütunları ve üst şeritteki denetimler üst üste binmeden sığar.
    /// </summary>
    private static readonly Size EnKucukBoyut = new Size(1000, 640);

    /// <summary>
    /// Sol menünün genişliği, 96 DPI'da; yazı boyutuyla DEĞİŞMEZ (%125 ekranda 310 px). En büyük yazıda (%140)
    /// "Spor Salonu" ve "Programlar" satırları sığacak kadar, %100'de de aynı genişlik (Güray: "baştan geniş, sabit").
    /// Önceden 224 birimdi ve yazı boyutuyla genişliyordu; 248 = Güray'ın %110'da gördüğü genişlik.
    /// </summary>
    private const int MenuGenisligi = 248;

    /// <summary>
    /// Üst başlığın (ekran adı ve açıklaması) yüksekliği, 96 DPI'da ve %100 yazıda.
    /// </summary>
    private const int UstBaslikYuksekligi = 72;

    public AnaForm()
    {
        InitializeComponent();
        EkranaSigdir();
        Logo.SimgeyiKoy(this);
        modulUreticileri = new Dictionary<string, Func<ModulTemeli>>
        {
            ["pano"] = () => new PanoModulu(),
            ["uyeler"] = () => new UyelerModulu(),
            ["paketler"] = () => new PaketlerModulu(),
            ["uyelikler"] = () => new UyeliklerModulu(),
            ["odemeler"] = () => new OdemelerModulu(),
            ["turnike"] = () => new TurnikeModulu(),
            ["programlar"] = () => new ProgramlarModulu(),
            ["olcumler"] = () => new OlcumlerModulu(),
            ["personel"] = () => new PersonelModulu(),
            ["ayarlar"] = () => new AyarlarModulu(),
        };
        menu.HtmlImages = Logo.Resimler;
        Sablon.Yukle(menu.HtmlTemplate, "AnaMenu");
        // Kullanıcının rolüne göre açamayacağı satırlar menüde hiç görünmez.
        menu.HtmlTemplate.Template = Yetki.MenuyuSuz(menu.HtmlTemplate.Template);
        menu.DataContext = Oturum.Kullanici; // Menünün altındaki ad ve rol.
        Sablon.Yukle(ustBaslik.HtmlTemplate, "UstBaslik");
        YaziBoyutu.Degisti += YaziBoyutuDegisti;
        menu.ElementMouseClick += Menu_ElementMouseClick;
        Sablon.StillerYenilendi += () =>
        {
            if (seciliModulId != null)
                MenuSeciminiGoster(seciliModulId);
        };
    }

    /// <summary>
    /// Pencere büyütülmüş açılır; "Geri yükle"de dönülen boyut ve en küçük boyut ekranın çalışma alanını aşmasın
    /// (1024 px genişliğindeki ekranda 1200 px'lik pencerenin sağı ekran dışında kalıyordu).
    /// </summary>
    private void EkranaSigdir()
    {
        Rectangle alan = Screen.FromPoint(Cursor.Position).WorkingArea;
        MinimumSize = new Size(
            Math.Min(MinimumSize.Width, alan.Width),
            Math.Min(MinimumSize.Height, alan.Height)
        );
        Size = new Size(Math.Min(Width, alan.Width), Math.Min(Height, alan.Height));
        // Büyütülmüş açılışta CenterScreen geri yükleme konumunu ortalamıyor; konum elle verilir.
        StartPosition = FormStartPosition.Manual;
        Location = new Point(
            alan.Left + (alan.Width - Width) / 2,
            alan.Top + (alan.Height - Height) / 2
        );
    }

    /// <summary>
    /// Pencere yüklenince ilk modülü verisiz açar; verisi pencere ekrana gelince okunur (<see cref="OnShown"/>).
    /// </summary>
    /// <remarks>
    /// Kurucuda açılırsa menü şablonu henüz çizilmediği için seçili öğe vurgulanamıyor.
    /// </remarks>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        CerceveyiOlcekle();
        ModulAc("pano", veriyiOku: false);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        YaziBoyutu.Degisti -= YaziBoyutuDegisti;
        base.OnFormClosed(e);
    }

    /// <summary>
    /// Sol menünün genişliği (yalnız ekran ölçeğiyle) ve üst başlığın yüksekliği (yazı boyutu ve ekran ölçeğiyle).
    /// </summary>
    /// <remarks>
    /// Tasarımcıdaki değerler form yazısına göre ölçekleniyordu (DevExpress'in varsayılan yazısı Tahoma 8,25);
    /// %125 ekranda menü 240 px (~192 mantıksal) kalıyordu. Burada açıkça verilir ki yazı boyutu
    /// uygulama açıkken değişince de aynı sonucu versin.
    /// </remarks>
    private void CerceveyiOlcekle()
    {
        menu.Width = LogicalToDeviceUnits(MenuGenisligi);
        ustBaslik.Height = LogicalToDeviceUnits(YaziBoyutu.Olcekle(UstBaslikYuksekligi));
    }

    /// <summary>
    /// Yazı boyutu Ayarlar'dan değişince: çerçeve yeniden ölçülür, açılmış öbür modüller atılır
    /// (denetimleri eski yazıyla kurulmuştu; bir sonraki açılışta yeni yazıyla kurulurlar).
    /// Ekrandaki modül (Ayarlar) kendini yeniden çizer.
    /// </summary>
    private void YaziBoyutuDegisti()
    {
        CerceveyiOlcekle();
        foreach (string id in acilanModuller.Keys.Where(id => id != seciliModulId).ToList())
        {
            acilanModuller[id].Dispose();
            acilanModuller.Remove(id);
        }
    }

    /// <summary>
    /// Pencere ilk gösterildiğinde en küçük boyutu gerçek piksel olarak yeniden verir.
    /// </summary>
    /// <remarks>
    /// Designer'daki MinimumSize (1000) AutoScaleMode.Font yüzünden çalışırken 6/7'ye (~857 px) küçülüyordu;
    /// o genişlikte üye kartının paket sütunu kayboluyor, üst şeritte PDF düğmesi sayacın üstüne biniyordu.
    /// Ölçekleme bu ana kadar bittiği için değer burada verilir; ekran daha darsa çalışma alanına kırpılır.
    /// Ardından ilk modülün verisi yükleme katmanının altında okunur.
    /// </remarks>
    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Rectangle alan = Screen.FromControl(this).WorkingArea;
        MinimumSize = new Size(
            Math.Min(LogicalToDeviceUnits(EnKucukBoyut.Width), alan.Width),
            Math.Min(LogicalToDeviceUnits(EnKucukBoyut.Height), alan.Height)
        );
        await IlkVeriyiOku();
    }

    /// <summary>
    /// Girişten sonraki ilk veriyi okur; okunurken menünün sağındaki alanın tamamında (üst başlık + içerik)
    /// dönen halkalı katman görünür.
    /// </summary>
    /// <remarks>
    /// Veri ana iş parçacığında okunduğu için okuma sürerken pencere boyanamaz; bu yüzden veri okunmadan önce
    /// pencere elle çizdirilir (Refresh). Katman çizimden önce açılır: pencerenin ilk çizimi ~0,7 sn sürüyor,
    /// yarı saydam katman altındaki çizimi canlı gösterdiği için halka bu sürede de dönüyor (VM ölçümü, 21.12).
    /// Okuma hata verirse katman hemen kapanır ki hata iletisi katmanın arkasında kalmasın.
    /// Katman üst başlık ile içerik panelini birlikte taşıyan <c>sagAlan</c>'ın üstüne açılır: başlık da
    /// kararır, menü net kalır (Güray, 21.12: "pano kısmı da örtülsün"). Sekme değiştirirken katman açılmaz
    /// (veri anında geliyor).
    /// </remarks>
    private async Task IlkVeriyiOku()
    {
        if (seciliModulId == null)
            return;
        YuklemeEkrani katman = YuklemeEkrani.Ac(sagAlan, Oturum.Kullanici?.AdSoyad ?? "");
        Refresh();
        try
        {
            acilanModuller[seciliModulId].Yenile();
        }
        catch
        {
            katman.HemenKapat();
            throw;
        }
        await katman.KapatAsync();
    }

    /// <summary>
    /// Menüde bir öğeye tıklanınca o öğenin modülünü açar.
    /// </summary>
    private void Menu_ElementMouseClick(object? sender, DxHtmlElementMouseEventArgs e)
    {
        // Tıklama öğenin içindeki simgeye ya da yazıya gelebilir; id'si olan ilk üst öğe aranır.
        DxHtmlElement? oge = e.Element;
        while (oge != null && !modulUreticileri.ContainsKey(oge.Id ?? ""))
            oge = oge.ParentElement;
        if (oge != null)
            ModulAc(oge.Id);
    }

    /// <summary>
    /// Verilen id'deki modülü içerik alanına yerleştirir, menüde seçili gösterir ve başlığı günceller.
    /// </summary>
    /// <param name="id">Menü öğesinin id'si, örneğin uyeler.</param>
    /// <param name="veriyiOku">Yanlışsa modül verisiz yerleştirilir; ilk açılışta veri sonra okunur.</param>
    /// <remarks>Yetkisiz modül açılmaz; menüde zaten görünmez, bu denetim başka yoldan çağrılırsa diye.</remarks>
    public void ModulAc(string id, bool veriyiOku = true)
    {
        if (!Yetki.ModulAcabilir(id))
            return;
        if (!acilanModuller.TryGetValue(id, out ModulTemeli? modul))
        {
            modul = modulUreticileri[id]();
            modul.Dock = DockStyle.Fill;
            acilanModuller[id] = modul;
        }

        icerikPaneli.SuspendLayout();
        icerikPaneli.Controls.Clear();
        icerikPaneli.Controls.Add(modul);
        icerikPaneli.ResumeLayout();

        MenuSeciminiGoster(id);
        BasligiGuncelle();
        if (veriyiOku)
            modul.Yenile();
    }

    /// <summary>
    /// Üst başlığa seçili modülün adını, bugünün tarihini ve tema düğmesinin simgesini yazar.
    /// </summary>
    private void BasligiGuncelle()
    {
        if (seciliModulId == null)
            return;
        ModulTemeli modul = acilanModuller[seciliModulId];
        ustBaslik.DataContext = new UstBilgi(
            modul.Baslik,
            modul.Aciklama,
            DateTime.Today.ToString("d MMMM yyyy, dddd", new CultureInfo("tr-TR"))
        );
    }

    /// <summary>
    /// Önceki seçili öğeyi normale döndürür, yenisini vurgular.
    /// </summary>
    private void MenuSeciminiGoster(string id)
    {
        if (seciliModulId != null)
        {
            DxHtmlElement? eski = menu.FindElementById(seciliModulId);
            if (eski != null)
                eski.ClassName = "oge";
        }
        DxHtmlElement? yeni = menu.FindElementById(id);
        if (yeni != null)
            yeni.ClassName = "oge-secili";
        seciliModulId = id;
        menu.Invalidate();
    }

    /// <summary>
    /// Üst başlık şablonundaki ${...} alanlarına bağlanan veri.
    /// </summary>
    private record UstBilgi(string Baslik, string Aciklama, string Tarih);
}
