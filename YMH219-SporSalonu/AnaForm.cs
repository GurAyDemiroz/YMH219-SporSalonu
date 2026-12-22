using System.Globalization;
using DevExpress.Utils.Html;
using DevExpress.XtraEditors;
using Microsoft.Win32;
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
    /// İlk modülün verisi okundu mu; okunmadan yazı boyutu değişirse yeniden kurulan modül verisiz açılır.
    /// </summary>
    private bool ilkVeriOkundu;

    /// <summary>
    /// Pencere ilk kez gösterildi mi (<see cref="OnShown"/>); ilk okuma bundan önce başlatılmaz.
    /// </summary>
    private bool gosterildi;

    /// <summary>
    /// İlk okuma sürüyor mu; pencere bu sırada yeniden etkinleşirse okuma ikinci kez başlatılmaz.
    /// </summary>
    private bool ilkOkumaSuruyor;

    /// <summary>
    /// İlk veri okunurken başka bir pencere öndeydi (ör. açılışta çıkan bir bildirim penceresi); ana pencereye
    /// dönülünce ekrandaki modül bir kez daha okunur.
    /// </summary>
    private bool ilkOkumaTekrarlanacak;

    /// <summary>
    /// Pencerenin en son ölçüldüğü ekranın adı; pencere başka monitöre geçince otomatik yazı boyutu yeniden hesaplanır.
    /// </summary>
    private string? olculenEkran;

    /// <summary>
    /// Açık bir iletişim penceresi varken ekran değiştiyse ölçüm o pencere kapanınca (ana pencere etkinleşince) yapılır.
    /// </summary>
    private bool olcumBekliyor;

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
        SystemEvents.DisplaySettingsChanged += EkranAyariDegisti;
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
        // Statik olay: bırakılmazsa kapanan pencere bellekte kalır ve olay ona gelmeye devam eder.
        SystemEvents.DisplaySettingsChanged -= EkranAyariDegisti;
        base.OnFormClosed(e);
    }

    /// <summary>
    /// Pencerenin bulunduğu ekranı ölçer; Otomatik yazı boyutu seçiliyse oran ekrana göre yeniden kurulur.
    /// </summary>
    /// <remarks>
    /// Ölçüt pencere değil ekran: pencere sürüklenip boyutlanırken yazı zıplamasın. Açık bir iletişim
    /// penceresi (üye formu …) varken modüller yeniden kurulmaz; ölçüm ana pencereye dönülünce yapılır.
    /// </remarks>
    /// <param name="zorla">Yanlışsa yalnız pencere başka bir ekrana geçtiyse ölçülür.</param>
    private void EkraniOlc(bool zorla)
    {
        Screen ekran = Screen.FromControl(this);
        if (!zorla && ekran.DeviceName == olculenEkran)
            return;
        if (OwnedForms.Length > 0 || Application.OpenForms.Count > 1)
        {
            olcumBekliyor = true;
            return;
        }
        olculenEkran = ekran.DeviceName;
        olcumBekliyor = false;
        YaziBoyutu.EkraniOlc(Ekran.MantiksalAlan(ekran));
    }

    /// <summary>
    /// Pencere taşınınca: başka monitöre geçtiyse yeniden ölçülür (aynı ekranda kaldıkça hiçbir şey yapılmaz).
    /// </summary>
    protected override void OnLocationChanged(EventArgs e)
    {
        base.OnLocationChanged(e);
        if (IsHandleCreated && Visible)
            EkraniOlc(zorla: false);
    }

    /// <summary>
    /// Pencere farklı ölçekli bir monitöre geçince (monitör başına DPI kipinde) yeniden ölçülür.
    /// </summary>
    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        BeginInvoke(() => EkraniOlc(zorla: true));
    }

    /// <summary>
    /// Bekleyen ölçüm (iletişim penceresi açıkken ekran değişmişti) ana pencere etkinleşince yapılır.
    /// İlk veri okunamadıysa ya da okunurken başka bir pencere öndeyse ekrandaki modül burada okunur.
    /// </summary>
    /// <remarks>
    /// Açılışta başka bir pencere öne geldiğinde Pano verisiz kalıyordu; menüden Pano'ya basınca
    /// doluyordu (VM ve Güray'ın makinesi, 21.12). Bu pencere kapanınca ana pencere etkinleşir.
    /// </remarks>
    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        if (olcumBekliyor)
            BeginInvoke(() => EkraniOlc(zorla: true));
        if (gosterildi && !ilkVeriOkundu && !ilkOkumaSuruyor)
            BeginInvoke(async () => await IlkVeriyiOku());
        else if (ilkOkumaTekrarlanacak)
        {
            ilkOkumaTekrarlanacak = false;
            BeginInvoke(() =>
            {
                if (seciliModulId != null)
                    acilanModuller[seciliModulId].Yenile();
            });
        }
    }

    /// <summary>
    /// Windows ekran ayarı (çözünürlük, ölçek, monitör takma/çıkarma) değişince; olay başka iş parçacığından
    /// gelebilir, ölçüm pencerenin iş parçacığında yapılır.
    /// </summary>
    private void EkranAyariDegisti(object? sender, EventArgs e)
    {
        if (IsHandleCreated && !IsDisposed)
            BeginInvoke(() => EkraniOlc(zorla: true));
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
        // %140'a kadar sabit; Otomatik daha büyükse (büyük ekran) menü de o kadar genişler ki yazı sığsın.
        float menuOrani = Math.Max(1f, YaziBoyutu.Oran / YaziBoyutu.ElleEnBuyukOran);
        menu.Width = LogicalToDeviceUnits((int)Math.Round(MenuGenisligi * menuOrani));
        ustBaslik.Height = LogicalToDeviceUnits(YaziBoyutu.Olcekle(UstBaslikYuksekligi));
    }

    /// <summary>
    /// Yazı boyutu değişince: çerçeve yeniden ölçülür, açılmış öbür modüller atılır (denetimleri eski yazıyla
    /// kurulmuştu; bir sonraki açılışta yeni yazıyla kurulurlar). Ekrandaki modül Ayarlar ise kendini yeniden
    /// çizer; başka bir modülse (Otomatik'te pencere başka ekrana geçti) yeni yazıyla yeniden kurulur.
    /// </summary>
    private void YaziBoyutuDegisti()
    {
        CerceveyiOlcekle();
        foreach (string id in acilanModuller.Keys.Where(id => id != seciliModulId).ToList())
        {
            acilanModuller[id].Dispose();
            acilanModuller.Remove(id);
        }
        string? ekrandaki = seciliModulId;
        if (ekrandaki == null || ekrandaki == "ayarlar")
            return;
        ModulTemeli eski = acilanModuller[ekrandaki];
        acilanModuller.Remove(ekrandaki);
        ModulAc(ekrandaki, veriyiOku: ilkVeriOkundu);
        eski.Dispose();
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
        // Giriş öncesi ölçüm imlecin ekranındandı; pencere başka ekranda açıldıysa oran burada düzelir.
        EkraniOlc(zorla: true);
        gosterildi = true;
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
        // Modül henüz yerleşmediyse okunmuş sayılmaz; pencere yeniden etkinleşince okunur (OnActivated).
        if (seciliModulId == null || ilkOkumaSuruyor)
            return;
        ilkOkumaSuruyor = true;
        YuklemeEkrani katman;
        try
        {
            katman = YuklemeEkrani.Ac(sagAlan, Oturum.Kullanici?.AdSoyad ?? "");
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
        }
        finally
        {
            ilkOkumaSuruyor = false;
        }
        ilkVeriOkundu = true;
        // Okurken başka bir pencere öndeydiyse ana pencereye dönülünce bir kez daha okunur.
        if (ActiveForm != this)
            ilkOkumaTekrarlanacak = true;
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
