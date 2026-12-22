using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DevExpress.XtraSplashScreen;

namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// Girişten sonra, Pano'nun verisi veritabanından okunurken menünün sağındaki alanın (üst başlık + içerik)
/// üstüne açılan yarı saydam katman:
/// ortada vurgu renginde dönen halka, altında "Veriler yükleniyor…" ve karşılama yazısı.
/// </summary>
/// <remarks>
/// Önceden giriş ekranı kapanınca ana pencere veri okunana kadar boş görünüyordu; kullanıcı programın
/// donduğunu sanabilir (hocanın önerisi, 21.12). Katman DevExpress'in hazır Overlay Form'udur
/// (<see cref="SplashScreenManager.ShowOverlayForm(Control, OverlayWindowOptions)"/>): kendi iş parçacığında
/// çizildiği için ana iş parçacığı veriyi okurken de halka dönmeye devam eder. Yalnız verilen denetimi örter;
/// menü açık kalır. Yazılar yazı boyutu ayarından etkilenmez (giriş ekranı gibi), yalnız ekran ölçeğiyle büyür.
/// </remarks>
public sealed class YuklemeEkrani
{
    /// <summary>
    /// Katmanın ekranda en az kalacağı süre, milisaniye.
    /// </summary>
    /// <remarks>
    /// Pano'nun verisi ~0,4 sn'de geliyor (VM ölçümü, 21.12); katman o kadar kısa kalınca göz kırpması gibi
    /// görünüyor ve ne olduğu anlaşılmıyor. 0,8 sn halkanın bir tur dönüp yazının okunmasına yetiyor,
    /// veriyi gereksiz bekletmiyor. Veri daha geç gelirse katman veri gelince kapanır, ek bekleme olmaz.
    /// </remarks>
    public const int EnAzSure = 800;

    /// <summary>
    /// Halkanın çapı, 96 DPI'da.
    /// </summary>
    private const int HalkaCapi = 48;

    private readonly IOverlaySplashScreenHandle tutamac;

    private readonly Stopwatch sure = Stopwatch.StartNew();

    private YuklemeEkrani(IOverlaySplashScreenHandle tutamac)
    {
        this.tutamac = tutamac;
    }

    /// <summary>
    /// Verilen denetimin üstüne katmanı açar.
    /// </summary>
    /// <param name="alan">Örtülecek denetim; ana pencerenin üst başlığı ile içerik panelini taşıyan sağ alan.</param>
    /// <param name="kullaniciAdi">Giriş yapan kişinin adı, karşılama yazısında.</param>
    /// <remarks>Katman yarı saydamdır ve altındaki çizimi canlı gösterir; denetim katman açıkken de çizilebilir.</remarks>
    public static YuklemeEkrani Ac(Control alan, string kullaniciAdi)
    {
        Color vurgu = ColorTranslator.FromHtml(Vurgu.Secili.Renk);
        Color yazi = Tema.Koyu ? Color.White : ColorTranslator.FromHtml("#1B1B1B");
        OverlayWindowOptions secenekler = new OverlayWindowOptions
        {
            // Koyu temada içerik karartılır, açık temada soluklaştırılır; yazılar ikisinde de okunur kalır.
            BackColor = ColorTranslator.FromHtml(Tema.Koyu ? "#0E0E0E" : "#F3F3F3"),
            Opacity = Tema.Koyu ? 0.72 : 0.8,
            // Pencere zaten çizilmiş; katman hemen gelsin, kapanırken yavaşça solsun.
            FadeIn = false,
            FadeOut = true,
            StartupDelay = 0,
            Image = HalkaCiz(alan.LogicalToDeviceUnits(HalkaCapi), vurgu),
            CustomPainter = new Yazilar(
                "Veriler yükleniyor…",
                "Hoş geldiniz, " + kullaniciAdi,
                yazi,
                Tema.IkincilYaziRengi,
                alan.LogicalToDeviceUnits(15),
                alan.LogicalToDeviceUnits(12),
                alan.LogicalToDeviceUnits(14)
            ),
        };
        return new YuklemeEkrani(SplashScreenManager.ShowOverlayForm(alan, secenekler));
    }

    /// <summary>
    /// Katman en az <see cref="EnAzSure"/> açık kaldıysa hemen, kalmadıysa kalan süre dolunca kapanır.
    /// </summary>
    /// <remarks>Beklerken pencere donmaz: altındaki Pano yeni verisiyle çizilir, katman kalkınca dolu görünür.</remarks>
    public async Task KapatAsync()
    {
        int kalan = EnAzSure - (int)sure.ElapsedMilliseconds;
        if (kalan > 0)
            await Task.Delay(kalan);
        tutamac.Close();
    }

    /// <summary>
    /// Katmanı beklemeden kapatır; veri okunamadıysa hata iletisi katmanın altında kalmasın diye.
    /// </summary>
    public void HemenKapat()
    {
        tutamac.Close();
    }

    /// <summary>
    /// Dönen halkanın resmi: soluk tam çember üstünde vurgu renginde çeyrekten biraz uzun bir yay.
    /// </summary>
    /// <remarks>Katman resmi kendisi döndürür; burada yalnız tek kare çizilir.</remarks>
    private static Bitmap HalkaCiz(int cap, Color renk)
    {
        Bitmap resim = new Bitmap(cap, cap);
        using Graphics g = Graphics.FromImage(resim);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float kalinlik = Math.Max(3f, cap / 12f);
        RectangleF cember = new RectangleF(
            kalinlik / 2,
            kalinlik / 2,
            cap - kalinlik - 1,
            cap - kalinlik - 1
        );
        using Pen iz = new Pen(Color.FromArgb(48, renk), kalinlik);
        g.DrawEllipse(iz, cember);
        using Pen yay = new Pen(renk, kalinlik)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
        };
        g.DrawArc(yay, cember, -90, 120);
        return resim;
    }

    /// <summary>
    /// Katmanın zeminini ve halkayı DevExpress çizer; bu sınıf halkanın altına iki satır yazı ekler.
    /// </summary>
    private sealed class Yazilar : OverlayWindowPainterBase
    {
        private readonly string baslik;
        private readonly string alt;
        private readonly Color baslikRengi;
        private readonly Color altRengi;
        private readonly Font baslikYazisi;
        private readonly Font altYazisi;
        private readonly int bosluk;

        public Yazilar(
            string baslik,
            string alt,
            Color baslikRengi,
            Color altRengi,
            int baslikPiksel,
            int altPiksel,
            int bosluk
        )
        {
            this.baslik = baslik;
            this.alt = alt;
            this.baslikRengi = baslikRengi;
            this.altRengi = altRengi;
            // Piksel cinsinden: katmanın çizim yüzeyi ekran ölçeğini bilmeyebilir, boy dışarıda ölçeklenir.
            baslikYazisi = new Font("Segoe UI Semibold", baslikPiksel, GraphicsUnit.Pixel);
            altYazisi = new Font("Segoe UI", altPiksel, GraphicsUnit.Pixel);
            this.bosluk = bosluk;
        }

        protected override void Draw(OverlayWindowCustomDrawContext context)
        {
            context.DrawBackground();
            context.DrawImage();
            context.Handled = true;

            Graphics g = context.DrawArgs.Cache.Graphics;
            // Saydam zeminde ClearType renkli kenar bırakır; düz kenar yumuşatma kullanılır.
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            Rectangle alan = context.DrawArgs.Bounds;
            int y = context.DrawArgs.ImageBounds.Bottom + bosluk;
            using StringFormat ortala = new StringFormat { Alignment = StringAlignment.Center };
            using SolidBrush baslikFircasi = new SolidBrush(baslikRengi);
            using SolidBrush altFircasi = new SolidBrush(altRengi);
            g.DrawString(
                baslik,
                baslikYazisi,
                baslikFircasi,
                new RectangleF(alan.Left, y, alan.Width, baslikYazisi.Height * 1.5f),
                ortala
            );
            y += (int)Math.Ceiling(baslikYazisi.GetHeight(g)) + bosluk / 3;
            g.DrawString(
                alt,
                altYazisi,
                altFircasi,
                new RectangleF(alan.Left, y, alan.Width, altYazisi.Height * 1.5f),
                ortala
            );
        }

        protected override void Dispose()
        {
            baslikYazisi.Dispose();
            altYazisi.Dispose();
            base.Dispose();
        }
    }
}
