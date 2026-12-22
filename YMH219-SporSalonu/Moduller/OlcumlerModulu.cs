using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Items;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Vücut ölçümleri: üst şeritte üye seçimi; altında bütünüyle kayan sayfada seçili üyenin özeti (HTML kutular:
/// son değerler, ilk ölçüme göre değişim ve anlamı), gelişim grafiği (ChartControl) ve "Geçmiş ölçümler"
/// başlıklı ölçüm kartları (HTML, en yeni üstte).
/// </summary>
/// <remarks>
/// Yönetici bütün aktif üyeleri, antrenör yalnız kendine bağlı üyeleri seçebilir (OlcumServisi süzer).
/// Kilo ve yağ oranı yan yana iki ayrı grafikte: birimleri farklı; önceden tek grafikte iki Y ekseniyle
/// çiziliyordu, iki çizgi birbirini kesince hangisinin hangi eksene ait olduğu karışıyordu.
/// </remarks>
public class OlcumlerModulu : ModulTemeli
{
    private readonly OlcumServisi servis = new OlcumServisi();
    private readonly PanelControl ustSerit = new PanelControl();
    private readonly ComboBoxEdit uyeSecici = new ComboBoxEdit();
    private readonly LabelControl ozet = new LabelControl();
    private readonly SimpleButton yeniDugmesi = new SimpleButton();
    private readonly PanelControl grafikler = new PanelControl();
    private readonly LabelControl gelisimBasligi = new LabelControl();
    private readonly ChartControl kiloGrafigi = new ChartControl();
    private readonly ChartControl yagGrafigi = new ChartControl();
    private readonly Series kiloSerisi = new Series("Kilo (kg)", ViewType.Line);
    private readonly Series yagSerisi = new Series("Yağ oranı (%)", ViewType.Line);
    private readonly GridControl grid = new GridControl();
    private readonly ItemsView liste = new ItemsView();
    private readonly PanelControl icerik = new PanelControl();
    private readonly PanelControl ara = new PanelControl();
    private readonly LabelControl gecmisBasligi = new LabelControl();
    private readonly LabelControl ozetBasligi = new LabelControl();
    private readonly HtmlContentControl ozetKutulari = new HtmlContentControl();
    private readonly XtraScrollableControl sayfa;

    /// <summary>
    /// Bir ölçüm kartının yüksekliği, 96 DPI'da ve %100 yazıda, kartlar arası boşluk dahil. Liste kendi içinde
    /// kaymadığı için yüksekliği kart sayısı × bu değerle verilir. Hesap 124 (ızgara 86, iç boşluk 12+12, çerçeve,
    /// kartlar arası 6+6); VM'de %140'ta kart başına 127 birim ölçüldü (yazı satırları orandan biraz fazla büyüyor),
    /// 126 ile liste yine az kayıyordu. 132: her oranda pay kalır, sonda en çok birkaç birim boşluk.
    /// </summary>
    private const int KartYuksekligi = 132;

    private List<OlcumKarti> kartlar = new List<OlcumKarti>();

    /// <summary>
    /// Seçili üyenin id'si; liste yeniden okununca seçim korunur.
    /// </summary>
    private int? seciliUyeId;

    public OlcumlerModulu()
    {
        UstSeridiKur();
        GrafikleriKur();

        grid.Dock = DockStyle.Top;
        grid.MainView = liste;
        liste.GridControl = grid;
        // Liste çerçevesiz ve kendi içinde kaymaz: kartlar sayfayla birlikte akar.
        liste.BorderStyle = BorderStyles.NoBorder;
        Sablon.Yukle(liste.HtmlTemplate, "OlcumListesi");
        liste.CustomizeItem += Liste_CustomizeItem;

        // Grafik ile geçmiş ölçümler bitişik durmasın: aralarında boş bir şerit, sonra bölüm başlığı.
        ara.Dock = DockStyle.Top;
        ara.Height = Olcekli(16);
        ara.BorderStyle = BorderStyles.NoBorder;
        BolumBasligiKur(gecmisBasligi, "Geçmiş ölçümler");
        BolumBasligiKur(ozetBasligi, "Özet");
        ozetKutulari.Dock = DockStyle.Top;
        ozetKutulari.Height = Olcekli(120);
        Sablon.Yukle(ozetKutulari.HtmlTemplate, "OlcumOzeti");

        // Sayfanın bölümleri (hepsi Dock = Top): önce eklenen en altta kalır.
        icerik.BorderStyle = BorderStyles.NoBorder;
        icerik.Controls.Add(grid);
        icerik.Controls.Add(gecmisBasligi);
        icerik.Controls.Add(ara);
        icerik.Controls.Add(grafikler);
        icerik.Controls.Add(gelisimBasligi);
        icerik.Controls.Add(ozetKutulari);
        icerik.Controls.Add(ozetBasligi);
        sayfa = KaydirilanSayfaKur(icerik, Yerlestir);

        // Üye seçimi şeridi sayfanın dışında: aşağı kayınca da görünür.
        Controls.Add(sayfa);
        Controls.Add(ustSerit);

        StilDegisince(SeriRenkleriniVer);
    }

    public override string Baslik => "Vücut ölçümleri";

    public override string Aciklama =>
        Yetki.AntrenorSuzgeci != null
            ? "Size bağlı üyelerin ölçümleri ve gelişimi"
            : "Üyelerin ölçümleri ve gelişimi";

    /// <summary>
    /// Üye listesini (ölçüm sayılarıyla) yeniden okur; seçili üye yoksa ölçümü olan ilk üyeyi seçer.
    /// </summary>
    public override void Yenile()
    {
        List<(Uye Uye, int OlcumSayisi)> uyeler = servis.Uyeler();
        uyeSecici.SelectedIndexChanged -= UyeSecici_SelectedIndexChanged;
        uyeSecici.Properties.Items.Clear();
        foreach ((Uye uye, int sayi) in uyeler)
            uyeSecici.Properties.Items.Add(
                new Secenek<int>(
                    uye.Id,
                    $"{uye.AdSoyad} · {uye.UyeNo} · {(sayi == 0 ? "ölçüm yok" : sayi + " ölçüm")}"
                )
            );

        seciliUyeId ??= uyeler
            .Where(x => x.OlcumSayisi > 0)
            .Select(x => (int?)x.Uye.Id)
            .FirstOrDefault();
        uyeSecici.SelectedItem = uyeSecici
            .Properties.Items.OfType<Secenek<int>>()
            .FirstOrDefault(s => s.Deger == seciliUyeId);
        uyeSecici.SelectedIndexChanged += UyeSecici_SelectedIndexChanged;
        OlcumleriGoster();
    }

    private void UstSeridiKur()
    {
        ustSerit.Dock = DockStyle.Top;
        ustSerit.Height = DenetimOlcekli(60);
        ustSerit.BorderStyle = BorderStyles.NoBorder;

        uyeSecici.Location = Konum(16, 18);
        uyeSecici.Width = YatayOlcekli(300);
        uyeSecici.Properties.AutoComplete = true;
        uyeSecici.Properties.CaseSensitiveSearch = false;
        uyeSecici.Properties.NullValuePrompt = "Üye seçin ya da adını yazın";

        ozet.Location = Konum(332, 20);
        SayacBicimle(ozet);

        yeniDugmesi.Text = "+  Yeni ölçüm";
        yeniDugmesi.Size = Boyut(124, 32);
        yeniDugmesi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        yeniDugmesi.Location = SagKonum(ustSerit, 140, 14);
        SayaciSigdir(ozet, yeniDugmesi);
        yeniDugmesi.Enabled = false;
        Vurgu.DugmeyiBoya(yeniDugmesi);
        yeniDugmesi.Click += (s, e) => YeniOlcum();

        ustSerit.Controls.Add(yeniDugmesi);
        ustSerit.Controls.Add(uyeSecici);
        ustSerit.Controls.Add(ozet);
    }

    /// <summary>
    /// Kilo çizgisi vurgu renginde, yağ oranı turuncu (panodaki orta risk rengi).
    /// Vurgu turuncu ya da kırmızıysa iki çizgi karışmasın diye yağ oranı mavi çizilir.
    /// Her grafiğin başlığı ve eksen yazısı kendi çizgisinin renginde.
    /// </summary>
    private void SeriRenkleriniVer()
    {
        kiloSerisi.View.Color = ColorTranslator.FromHtml(Vurgu.Secili.Renk);
        bool karisir = Vurgu.Secili.Kod is "turuncu" or "kirmizi";
        yagSerisi.View.Color = ColorTranslator.FromHtml(karisir ? "#1C7ED6" : "#F08C00");
        foreach (
            (ChartControl g, Series seri) in new[]
            {
                (kiloGrafigi, kiloSerisi),
                (yagGrafigi, yagSerisi),
            }
        )
        {
            if (g.Diagram is XYDiagram diyagram)
                diyagram.AxisY.Label.TextColor = seri.View.Color;
            foreach (ChartTitle baslik in g.Titles)
                baslik.TextColor = seri.View.Color;
        }
    }

    /// <summary>
    /// "Gelişim" bölümü: solda kilo, sağda yağ oranı; ikisi aynı yükseklikte, panelin yarısı genişliğinde.
    /// </summary>
    private void GrafikleriKur()
    {
        BolumBasligiKur(gelisimBasligi, "Gelişim · soldan sağa eskiden yeniye");
        grafikler.Dock = DockStyle.Top;
        grafikler.Height = Olcekli(260);
        grafikler.BorderStyle = BorderStyles.NoBorder;
        GrafikKur(kiloGrafigi, kiloSerisi, nameof(OlcumKarti.KiloKg), "Kilo (kg)", "{V:0.#} kg");
        kiloSerisi.CrosshairLabelPattern = "{A:dd.MM.yyyy}: {V:0.#} kg";
        GrafikKur(yagGrafigi, yagSerisi, nameof(OlcumKarti.YagOrani), "Yağ oranı (%)", "%{V:0.#}");
        yagSerisi.CrosshairLabelPattern = "{A:dd.MM.yyyy}: %{V:0.#}";
        kiloGrafigi.Dock = DockStyle.Left;
        yagGrafigi.Dock = DockStyle.Fill;
        grafikler.Controls.Add(yagGrafigi);
        grafikler.Controls.Add(kiloGrafigi);
        grafikler.Resize += (s, e) => kiloGrafigi.Width = grafikler.ClientSize.Width / 2;
        SeriRenkleriniVer();
    }

    /// <summary>
    /// Tek ölçünün çizgi grafiği: başlık solda üstte, gösterge yok; tarih ekseni gün gün, gruplamasız.
    /// </summary>
    private static void GrafikKur(
        ChartControl grafik,
        Series seri,
        string deger,
        string baslik,
        string eksenDeseni
    )
    {
        grafik.BorderOptions.Visibility = DefaultBoolean.False;
        grafik.Legend.Visibility = DefaultBoolean.False;
        grafik.Titles.Add(
            new ChartTitle
            {
                Text = baslik,
                Alignment = StringAlignment.Near,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            }
        );
        seri.ArgumentDataMember = nameof(OlcumKarti.Tarih);
        seri.ArgumentScaleType = ScaleType.DateTime;
        seri.ValueDataMembers.AddRange(deger);
        seri.LabelsVisibility = DefaultBoolean.False;
        if (seri.View is LineSeriesView cizgi)
            cizgi.MarkerVisibility = DefaultBoolean.True;
        grafik.Series.Add(seri);
        if (grafik.Diagram is XYDiagram diyagram)
        {
            // Ölçümler düzensiz aralıklı; gruplama (ay ay ortalama) kapalı, her ölçüm kendi gününde.
            diyagram.AxisX.DateTimeScaleOptions.ScaleMode = ScaleMode.Continuous;
            diyagram.AxisX.Label.TextPattern = "{A:dd.MM.yy}";
            diyagram.AxisY.Label.TextPattern = eksenDeseni;
            diyagram.AxisY.WholeRange.AlwaysShowZeroLevel = false;
            diyagram.AxisY.GridLines.Visible = true;
        }
        grafik.CrosshairOptions.ShowArgumentLine = false;
        YaziBoyutu.GrafigiOlcekle(grafik);
    }

    private void UyeSecici_SelectedIndexChanged(object? sender, EventArgs e)
    {
        seciliUyeId = (uyeSecici.SelectedItem as Secenek<int>)?.Deger;
        OlcumleriGoster();
    }

    /// <summary>
    /// Seçili üyenin ölçümlerini listeye ve grafiğe bağlar, üstteki özeti yazar.
    /// </summary>
    private void OlcumleriGoster()
    {
        kartlar = seciliUyeId is int uyeId ? servis.KartlariGetir(uyeId) : new List<OlcumKarti>();
        grid.DataSource = kartlar;
        yeniDugmesi.Enabled = seciliUyeId != null;
        // Grafik soldan sağa eskiden yeniye; kartlar en yeni üstte.
        List<OlcumKarti> sirali = kartlar.OrderBy(k => k.Tarih).ToList();
        kiloGrafigi.DataSource = sirali;
        yagGrafigi.DataSource = sirali;
        TarihEkseniniSinirla(kiloGrafigi, sirali);
        TarihEkseniniSinirla(yagGrafigi, sirali.Where(k => k.YagOrani != null).ToList());
        yagGrafigi.Titles[0].Text = sirali.Any(k => k.YagOrani != null)
            ? "Yağ oranı (%)"
            : "Yağ oranı (%) · ölçülmedi";
        ozet.Text = OzetMetni();
        OlcumOzeti ozeti = seciliUyeId is int secili
            ? servis.OzetGetir(secili)
            : OlcumOzeti.Olustur(Array.Empty<Varliklar.VucutOlcumu>());
        ozetBasligi.Text = seciliUyeId == null ? "Özet · üye seçilmedi" : ozeti.Baslik;
        ozetKutulari.DataContext = ozeti;
        ozetKutulari.Visible = !ozeti.Bos;
        gecmisBasligi.Text =
            kartlar.Count == 0 ? "Geçmiş ölçümler" : "Geçmiş ölçümler · en yeni üstte";
        Yerlestir();
    }

    /// <summary>
    /// Sayfanın bölüm yüksekliklerini verir: liste bütün kartları gösterecek kadar, içerik paneli bunların toplamı.
    /// </summary>
    private void Yerlestir()
    {
        grid.Height = Math.Max(1, kartlar.Count) * Olcekli(KartYuksekligi) + Olcekli(8);
        icerik.Height =
            ozetBasligi.Height
            + (ozetKutulari.Visible ? ozetKutulari.Height : 0)
            + gelisimBasligi.Height
            + grafikler.Height
            + ara.Height
            + gecmisBasligi.Height
            + grid.Height
            + Olcekli(12);
    }

    /// <summary>
    /// Tarih ekseni ilk ölçümle başlar, son ölçümde biter; otomatik aralık ay başına yuvarlayıp veriden
    /// aylarca ileri gidiyordu (01.01.27). Tek ölçümde aralık otomatik kalır.
    /// </summary>
    private static void TarihEkseniniSinirla(ChartControl grafik, List<OlcumKarti> sirali)
    {
        if (grafik.Diagram is not XYDiagram diyagram)
            return;
        AxisX eksen = diyagram.AxisX;
        if (sirali.Count < 2)
        {
            eksen.WholeRange.Auto = true;
            eksen.VisualRange.Auto = true;
            return;
        }
        DateTime ilk = sirali[0].Tarih;
        DateTime son = sirali[^1].Tarih;
        eksen.WholeRange.AutoSideMargins = false;
        eksen.WholeRange.SideMarginsValue = 0;
        eksen.WholeRange.SetMinMaxValues(ilk, son);
        eksen.VisualRange.SetMinMaxValues(ilk, son);
    }

    /// <summary>
    /// Seçili üye için yeni ölçüm penceresini açar; kaydedilirse üye listesi (ölçüm sayısı) ve grafik yenilenir.
    /// </summary>
    private void YeniOlcum()
    {
        if (seciliUyeId is not int uyeId || uyeSecici.SelectedItem is not Secenek<int> secim)
            return;
        string uyeMetni = secim.Ad[..secim.Ad.LastIndexOf(" · ")];
        using OlcumFormu form = new OlcumFormu(uyeId, uyeMetni);
        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            Yenile();
    }

    /// <summary>
    /// "6 ölçüm · kilo −4,2 kg" gibi kısa özet (tarihler grafikte; dar pencerede düğmeye taşmasın diye kısa).
    /// </summary>
    private string OzetMetni()
    {
        if (seciliUyeId == null)
            return "Ölçümlerini görmek için bir üye seçin.";
        if (kartlar.Count == 0)
            return "Bu üyenin henüz ölçümü yok.";
        OlcumKarti ilk = kartlar[^1];
        OlcumKarti son = kartlar[0];
        double fark = Math.Round(son.KiloKg - ilk.KiloKg, 1);
        string degisim =
            kartlar.Count == 1 ? ""
            : fark == 0 ? " · kilo değişmedi"
            : $" · kilo {(fark > 0 ? "+" : "−")}{Math.Abs(fark):0.#} kg";
        return $"{kartlar.Count} ölçüm{degisim}";
    }

    /// <summary>
    /// Notu olmayan kartta not satırını gizler.
    /// </summary>
    private void Liste_CustomizeItem(object? sender, CustomizeItemArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not OlcumKarti kart)
            return;
        var not = e.Element.FindElementById("not");
        if (not != null)
            not.Hidden = kart.Not.Length == 0;
    }
}
