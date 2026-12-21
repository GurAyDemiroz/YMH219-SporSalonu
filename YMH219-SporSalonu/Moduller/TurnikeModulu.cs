using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Items;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Turnike ekranı: üye numarası yazılır ya da okutulur, büyük kart yeşil (kabul), mavi (çıkış) ya da kırmızı (ret)
/// yanar; altta bugünkü bütün denemeler listelenir. İçerideki üye numarasını yeniden okutursa çıkış sayılır.
/// </summary>
/// <remarks>
/// Gerçek turnikede kart okuyucu klavye gibi davranır: numarayı yazar ve Enter'a basar. Bu yüzden kutu
/// Enter'la çalışır ve her denemeden sonra temizlenip yeniden odaklanır.
/// </remarks>
public class TurnikeModulu : ModulTemeli
{
    private readonly GirisServisi servis = new GirisServisi();
    private readonly PanelControl ustSerit = new PanelControl();
    private readonly TextEdit uyeNoKutusu = new TextEdit();
    private readonly SimpleButton girisDugmesi = new SimpleButton();
    private readonly LabelControl sayac = new LabelControl();
    private readonly HtmlContentControl sonucKarti = new HtmlContentControl();
    private readonly GridControl grid = new GridControl();
    private readonly ItemsView liste = new ItemsView();

    private List<GirisKarti> kartlar = new List<GirisKarti>();

    public TurnikeModulu()
    {
        UstSeridiKur();

        sonucKarti.Dock = DockStyle.Top;
        sonucKarti.Height = LogicalToDeviceUnits(150);
        SonucuGoster(null);

        grid.Dock = DockStyle.Fill;
        grid.MainView = liste;
        liste.GridControl = grid;
        Sablon.Yukle(liste.HtmlTemplate, "GirisListesi");
        liste.CustomizeItem += Liste_CustomizeItem;

        Controls.Add(grid);
        Controls.Add(sonucKarti);
        Controls.Add(ustSerit);
    }

    public override string Baslik => "Turnike";

    public override string Aciklama => "Giriş-çıkış kontrolü ve bugünkü girişler";

    /// <summary>
    /// Bugünkü girişleri, salondaki kişi sayısını ve sayacı yeniden okur, numara kutusuna odaklanır.
    /// </summary>
    public override void Yenile()
    {
        kartlar = servis.BugunkuGirisler();
        grid.DataSource = kartlar;
        int ret = kartlar.Count(k => !k.Kabul);
        int salonda = servis.SalondakiKisiSayisi();
        sayac.Text = $"Salonda {salonda} kişi · bugün {kartlar.Count - ret} giriş · {ret} ret";
        uyeNoKutusu.Focus();
    }

    /// <summary>
    /// Üstte numara kutusunu, Giriş / Çıkış düğmesini ve günün sayacını yerleştirir.
    /// </summary>
    private void UstSeridiKur()
    {
        ustSerit.Dock = DockStyle.Top;
        ustSerit.Height = LogicalToDeviceUnits(60);
        ustSerit.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

        // Kutu düğmeyle aynı yükseklikte: kendi yüksekliğini yazıya göre seçerse ikisi ayrı boyda kalıyordu.
        uyeNoKutusu.Properties.AutoHeight = false;
        uyeNoKutusu.Location = Konum(16, 15);
        uyeNoKutusu.Size = Boyut(220, 30);
        uyeNoKutusu.Properties.NullValuePrompt = "Üye no, örn. SS-0042";
        uyeNoKutusu.Properties.CharacterCasing = CharacterCasing.Upper;
        uyeNoKutusu.KeyDown += (s, e) =>
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;
            GirisYap();
        };

        girisDugmesi.Text = "Giriş / Çıkış";
        girisDugmesi.Size = Boyut(110, 30);
        girisDugmesi.Location = Konum(246, 15);
        Vurgu.DugmeyiBoya(girisDugmesi);
        girisDugmesi.Click += (s, e) => GirisYap();

        // Salondaki kişi sayısı turnikenin baş bilgisi; öbür ekranların sayacından iki punto büyük.
        sayac.Appearance.FontSizeDelta = 2;
        sayac.Appearance.Options.UseFont = true;
        sayac.Location = Konum(376, 20);
        Tema.IkincilYaziyaBoya(sayac);

        ustSerit.Controls.Add(uyeNoKutusu);
        ustSerit.Controls.Add(girisDugmesi);
        ustSerit.Controls.Add(sayac);
    }

    /// <summary>
    /// Kutudaki numarayla turnikeden geçmeyi (ya da içerideyse çıkmayı) dener, sonucu kartta gösterir, listeyi yeniler.
    /// </summary>
    /// <remarks>
    /// Yeni deneme listenin en üstüne girer; günde en çok birkaç yüz satır olduğu için liste baştan bağlanır.
    /// </remarks>
    private void GirisYap()
    {
        string no = uyeNoKutusu.Text.Trim();
        if (no.Length == 0)
            return;
        SonucuGoster(servis.GirisYap(no));
        uyeNoKutusu.Text = "";
        Yenile();
    }

    /// <summary>
    /// Sonuç kartını çizer; <see langword="null"/> ise "numara bekleniyor" gri kartı.
    /// </summary>
    /// <remarks>
    /// Kartın rengi şablondaki SONUC_SINIFI yazısının yerine sınıf adı konarak verilir: HtmlContentControl'de
    /// öğenin sınıfını sonradan değiştirmek yerine şablonu yeniden yüklemek tek ve güvenilir yol.
    /// </remarks>
    private void SonucuGoster(TurnikeSonucu? sonuc)
    {
        string sinif =
            sonuc == null ? "bekliyor"
            : sonuc.Cikis ? "cikis"
            : sonuc.Kabul ? "kabul"
            : "ret";
        sonucKarti.HtmlTemplate.Template = Sablon
            .Oku("TurnikeSonucu.html")
            .Replace("SONUC_SINIFI", sinif);
        Sablon.StilYukle(sonucKarti.HtmlTemplate, "TurnikeSonucu");
        sonucKarti.DataContext =
            sonuc == null
                ? new SonucGorunumu(
                    "",
                    "Üye numarası bekleniyor",
                    "Numarayı yazıp Enter'a basın",
                    "İçerideki üye numarasını yeniden okutursa çıkış sayılır."
                )
                : new SonucGorunumu(
                    sonuc.Cikis ? ""
                        : sonuc.Kabul ? ""
                        : "",
                    sonuc.Mesaj,
                    sonuc.Baslik,
                    sonuc.Ayrinti
                );
    }

    /// <summary>
    /// Her satır çizilirken durum noktasını kabulde yeşil, retde kırmızı yapar.
    /// </summary>
    private void Liste_CustomizeItem(object? sender, CustomizeItemArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not GirisKarti kart)
            return;
        var rozet = e.Element.FindElementById("rozet");
        if (rozet != null)
            rozet.ClassName = kart.Kabul ? "nokta-yesil" : "nokta-kirmizi";
    }

    /// <summary>
    /// Sonuç kartının şablona bağlanan verisi.
    /// </summary>
    private record SonucGorunumu(string Simge, string Mesaj, string Baslik, string Ayrinti);
}
