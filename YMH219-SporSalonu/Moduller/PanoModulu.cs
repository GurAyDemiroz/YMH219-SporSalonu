using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Items;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Pano: üstte dört sayı kutusu (HTML), ortada aylık gelir grafiği (ChartControl), altta yenilemeyebilecek
/// üyeler. Gelir ve tahmin iki ayrı bölümdür: her birinin kendi başlığı var, aralarında boşluk bırakılır.
/// Sayfa bütünüyle dikey kayar (Güray, 21.12): grafik ekrana sığdırılmaz, büyük çizilir; tahmin listesinin kendi
/// kaydırması yoktur, bütün kartlar sayfayla birlikte akar.
/// </summary>
/// <remarks>
/// Riskli üyeler ML.NET tahmininden gelir (TahminServisi). Bugün tahmin yapılmadıysa model arka planda
/// (Task.Run) eğitilip tahminler kaydedilir; pencere bu sırada donmaz. Gelir grafiğini yalnız Yönetici görür
/// (Yetki.GelirGorebilir); Resepsiyon ve Antrenörde risk paneli o alanı doldurur. Antrenörün riskli üye
/// listesi ve sayıları yalnız kendi üyelerinden oluşur.
/// </remarks>
public class PanoModulu : ModulTemeli
{
    private readonly PanoServisi servis = new PanoServisi();
    private readonly TahminServisi tahminServisi = new TahminServisi();
    private readonly HtmlContentControl serit = new HtmlContentControl();
    private readonly PanelControl gelirPaneli = new PanelControl();
    private readonly LabelControl gelirBasligi = new LabelControl();
    private readonly PanelControl bolumArasi = new PanelControl();
    private readonly ChartControl grafik = new ChartControl();
    private readonly Series gelirSerisi = new Series("Net tahsilat", ViewType.Bar);
    private readonly PanelControl riskPaneli = new PanelControl();
    private readonly LabelControl riskBasligi = new LabelControl();
    private readonly LabelControl ipucu = new LabelControl();
    private readonly PanelControl icerik = new PanelControl();
    private readonly XtraScrollableControl sayfa;
    private readonly GridControl riskGrid = new GridControl();
    private readonly ItemsView riskListesi = new ItemsView();
    private bool hesaplaniyor;

    /// <summary>
    /// Tahmin bölümünün başlığı.
    /// </summary>
    private const string RiskBasligiMetni = "Yenilemeyebilecek üyeler";

    /// <summary>
    /// Bir tahmin kartının yüksekliği, 96 DPI'da ve %100 yazıda (RiskListesi.css: dış boşluk 3+3, iç boşluk 8+8,
    /// çerçeve 1+1, içerik 32; VM'de %125 ekranda 70 px ölçüldü). Liste kendi içinde kaymadığı için yüksekliği
    /// kart sayısı × bu değerle verilir.
    /// </summary>
    private const int KartYuksekligi = 56;

    public PanoModulu()
    {
        serit.Dock = DockStyle.Top;
        serit.Height = Olcekli(164);
        Sablon.Yukle(serit.HtmlTemplate, "Pano");

        RiskPaneliniKur();

        bool gelirGorunur = Yetki.GelirGorebilir;
        // Yerleştirme sırası: önce eklenen Fill en altta kalır, Top olanlar sonradan eklenen en üstte olacak biçimde dizilir.
        // Hepsi Dock = Top; kaydırılan sayfanın içindeki panelde alt alta dizilir.
        icerik.BorderStyle = BorderStyles.NoBorder;
        icerik.Controls.Add(riskPaneli);
        if (gelirGorunur)
        {
            GrafigiKur();
            bolumArasi.Dock = DockStyle.Top;
            bolumArasi.Height = Olcekli(14);
            bolumArasi.BorderStyle = BorderStyles.NoBorder;
            icerik.Controls.Add(bolumArasi);
            icerik.Controls.Add(gelirPaneli);
        }
        icerik.Controls.Add(serit);
        sayfa = KaydirilanSayfaKur(icerik, Yerlestir);
        Controls.Add(sayfa);

        StilDegisince(() => gelirSerisi.View.Color = SeciliRenk());
    }

    public override string Baslik => "Pano";

    public override string Aciklama =>
        Yetki.GelirGorebilir
            ? "Günün özeti, aylık gelir ve yenilemeyebilecek üyeler"
            : "Günün özeti ve yenilemeyebilecek üyeler";

    public override void Yenile()
    {
        serit.DataContext = servis.OzetGetir();
        if (Yetki.GelirGorebilir)
            grafik.DataSource = servis.AylikGelirler();
        RiskleriGoster();
        _ = TahminleriHazirlaAsync();
    }

    private static Color SeciliRenk()
    {
        return ColorTranslator.FromHtml(Vurgu.Secili.Renk);
    }

    private void GrafigiKur()
    {
        gelirPaneli.Dock = DockStyle.Top;
        gelirPaneli.BorderStyle = BorderStyles.NoBorder;
        BolumBasligiKur(gelirBasligi, "Aylık gelir · son 12 ay, iadeler düşülmüş");

        grafik.Dock = DockStyle.Fill;
        grafik.BorderOptions.Visibility = DefaultBoolean.False;
        grafik.Legend.Visibility = DefaultBoolean.False;
        // Uyarlamalı yerleşim kapalı: alan daralınca (büyük yazı boyutunda) ay etiketleri gizlenmesin.
        grafik.AutoLayout = false;

        gelirPaneli.Controls.Add(grafik);
        gelirPaneli.Controls.Add(gelirBasligi);

        gelirSerisi.ArgumentDataMember = nameof(AylikGelir.Ay);
        gelirSerisi.ValueDataMembers.AddRange(nameof(AylikGelir.Tutar));
        gelirSerisi.ArgumentScaleType = ScaleType.Qualitative;
        gelirSerisi.LabelsVisibility = DefaultBoolean.False;
        gelirSerisi.View.Color = SeciliRenk();
        grafik.Series.Add(gelirSerisi);

        if (grafik.Diagram is XYDiagram diyagram)
        {
            diyagram.AxisY.Label.TextPattern = "{V:N0} ₺";
            diyagram.AxisY.GridLines.Visible = true;
        }
        grafik.CrosshairOptions.ShowArgumentLine = false;
        gelirSerisi.CrosshairLabelPattern = "{A}: {V:N0} ₺";
        YaziBoyutu.GrafigiOlcekle(grafik);
    }

    /// <summary>
    /// Bölüm yüksekliklerini verir: gelir bölümü (başlık + grafik) en az 360 birim ya da görünen sayfanın %55'i;
    /// tahmin listesi bütün kartları gösterecek kadar; içerik paneli bunların toplamı (sayfa buna göre kayar).
    /// </summary>
    /// <remarks>
    /// Önceden her şey ekrana sığdırılıyordu: grafik sayı kutularının altındaki alanın %60'ını alıyor (~240 birim),
    /// tahmin listesi kalan yerde kendi içinde kayıyordu; %140 yazıda listeye bir kart yer kalıyordu.
    /// </remarks>
    private void Yerlestir()
    {
        int yukseklik = serit.Height;
        if (Yetki.GelirGorebilir)
        {
            gelirPaneli.Height = Math.Max(Olcekli(360), sayfa.ClientSize.Height * 55 / 100);
            yukseklik += gelirPaneli.Height + bolumArasi.Height;
        }
        int kartSayisi = Math.Max(
            1,
            (riskGrid.DataSource as System.Collections.ICollection)?.Count ?? 0
        );
        // Liste paneli doldurur (Dock = Fill); yüksekliği listeye değil panele verilir. Listeye verilen değer
        // yerleşimde hemen panelin kalanına dönüyordu, geri okununca liste ~300 px kalıyordu (VM, 21.12).
        int listeYuksekligi = kartSayisi * Olcekli(KartYuksekligi) + Olcekli(8);
        riskPaneli.Height = riskBasligi.Height + ipucu.Height + listeYuksekligi;
        yukseklik += riskPaneli.Height + Olcekli(12);
        icerik.Height = yukseklik;
    }

    /// <summary>
    /// Bölüm başlığı: kalın, bölümün en üstünde, solda biraz boşlukla. Gelir ve tahmin bölümleri aynı biçimde.
    /// </summary>
    private void BolumBasligiKur(LabelControl baslik, string metin)
    {
        baslik.Dock = DockStyle.Top;
        baslik.AutoSizeMode = LabelAutoSizeMode.None;
        baslik.Height = Olcekli(34);
        baslik.Padding = new Padding(Olcekli(10), Olcekli(8), 0, 0);
        baslik.Appearance.Font = YaziBoyutu.Olcekle(new Font("Segoe UI", 11F, FontStyle.Bold));
        baslik.Text = metin;
    }

    private void RiskPaneliniKur()
    {
        riskPaneli.Dock = DockStyle.Top;
        riskPaneli.BorderStyle = BorderStyles.NoBorder;

        BolumBasligiKur(riskBasligi, RiskBasligiMetni);

        // Yüzdenin ne olduğu başlığın hemen altında, listeden ayrı; önceden listenin altına bitişikti
        // ve son kartı yarıya kadar örtüyordu.
        ipucu.Dock = DockStyle.Top;
        ipucu.AutoSizeMode = LabelAutoSizeMode.Vertical;
        ipucu.Padding = new Padding(Olcekli(10), 0, Olcekli(10), Olcekli(6));
        Tema.IkincilYaziyaBoya(ipucu);
        ipucu.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        riskGrid.Dock = DockStyle.Fill;
        riskGrid.MainView = riskListesi;
        riskListesi.GridControl = riskGrid;
        // Liste çerçevesiz: bölümün içinde ikinci bir kutu gibi (iç içe) görünmesin.
        riskListesi.BorderStyle = BorderStyles.NoBorder;
        Sablon.Yukle(riskListesi.HtmlTemplate, "RiskListesi");
        riskListesi.CustomizeItem += (s, e) =>
        {
            if (
                riskListesi.GetRow(e.RowHandle) is RiskKarti kart
                && e.Element.FindElementById("rozet") is { } rozet
            )
                rozet.ClassName = kart.Yuksek ? "rozet-kirmizi-dolu" : "rozet-turuncu";
        };

        riskPaneli.Controls.Add(riskGrid);
        riskPaneli.Controls.Add(ipucu);
        riskPaneli.Controls.Add(riskBasligi);
    }

    /// <summary>
    /// Son tahmine göre en riskli 30 üyeyi ve modelin ölçütlerini gösterir; liste yüksekliği kart sayısına göre
    /// yeniden hesaplanır.
    /// </summary>
    private void RiskleriGoster()
    {
        riskGrid.DataSource = tahminServisi.RiskliUyeler(30);
        TahminOlcutleri? o = TahminServisi.SonOlcutler;
        string olcut =
            o == null
                ? "Model bu oturumda henüz eğitilmedi."
                : FormattableString.Invariant(
                    $"Model: ML.NET lojistik regresyon, {o.OrnekSayisi} bitmiş üyelikle eğitildi. Sınama: doğruluk {o.Dogruluk:0.00}, AUC {o.Auc:0.00}, F1 {o.F1:0.00}."
                );
        ipucu.Text =
            "Yüzde, süren üyeliğin bitince yenilenmeme olasılığıdır (≥%60 kırmızı, ≥%35 turuncu). "
            + olcut
            + " Veriler sentetik örnek veridir; sayılar gerçek bir salonu göstermez.";
        Yerlestir();
    }

    /// <summary>
    /// Bugün tahmin yoksa (ya da model bu oturumda eğitilmediyse) arka planda eğitir ve hesaplar.
    /// </summary>
    private async Task TahminleriHazirlaAsync()
    {
        bool tahminVar = tahminServisi.BugunHesaplandi();
        if (hesaplaniyor || (tahminVar && TahminServisi.SonOlcutler != null))
            return;
        hesaplaniyor = true;
        riskBasligi.Text = RiskBasligiMetni + " · hesaplanıyor…";
        try
        {
            await Task.Run(() =>
            {
                if (tahminVar)
                    tahminServisi.Egit();
                else
                    tahminServisi.RiskleriHesapla();
            });
            riskBasligi.Text = RiskBasligiMetni;
            RiskleriGoster();
            if (!tahminVar)
                serit.DataContext = servis.OzetGetir();
        }
        catch (Exception hata)
            when (hata
                    is InvalidOperationException
                        or ArgumentException
                        or IOException
                        or DllNotFoundException
            )
        {
            riskBasligi.Text = RiskBasligiMetni;
            ipucu.Text = "Tahmin hesaplanamadı: " + hata.Message;
        }
        finally
        {
            hesaplaniyor = false;
        }
    }
}
