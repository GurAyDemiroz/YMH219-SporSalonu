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
/// Pano: üstte dört sayı kutusu (HTML), ortada aylık gelir grafiği (ChartControl), altta yenilemeyebilecek üyeler.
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
    private readonly ChartControl grafik = new ChartControl();
    private readonly Series gelirSerisi = new Series("Net tahsilat", ViewType.Bar);
    private readonly PanelControl riskPaneli = new PanelControl();
    private readonly LabelControl riskBasligi = new LabelControl();
    private readonly LabelControl modelBilgisi = new LabelControl();
    private readonly GridControl riskGrid = new GridControl();
    private readonly ItemsView riskListesi = new ItemsView();
    private bool hesaplaniyor;

    public PanoModulu()
    {
        serit.Dock = DockStyle.Top;
        serit.Height = Olcekli(164);
        Sablon.Yukle(serit.HtmlTemplate, "Pano");

        RiskPaneliniKur();

        bool gelirGorunur = Yetki.GelirGorebilir;
        if (gelirGorunur)
        {
            GrafigiKur();
            Controls.Add(grafik);
            Resize += (s, e) => RiskYuksekliginiAyarla();
        }
        else
            riskPaneli.Dock = DockStyle.Fill;
        Controls.Add(riskPaneli);
        Controls.Add(serit);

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
        grafik.Dock = DockStyle.Fill;
        grafik.BorderOptions.Visibility = DefaultBoolean.False;
        grafik.Legend.Visibility = DefaultBoolean.False;
        grafik.Titles.Add(
            new ChartTitle
            {
                Text = "Aylık gelir (son 12 ay, iadeler düşülmüş)",
                Alignment = StringAlignment.Near,
            }
        );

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
    /// Sayı kutularının altında kalan yüksekliğin %55'ini risk paneline verir; kalanını grafik doldurur.
    /// </summary>
    private void RiskYuksekliginiAyarla()
    {
        riskPaneli.Height = Math.Max(0, (ClientSize.Height - serit.Height) * 55 / 100);
    }

    private void RiskPaneliniKur()
    {
        riskPaneli.Dock = DockStyle.Bottom;
        riskPaneli.BorderStyle = BorderStyles.NoBorder;

        riskBasligi.Dock = DockStyle.Top;
        riskBasligi.AutoSizeMode = LabelAutoSizeMode.None;
        riskBasligi.Height = Olcekli(34);
        riskBasligi.Padding = new Padding(10, 8, 0, 0);
        riskBasligi.Appearance.Font = YaziBoyutu.Olcekle(new Font("Segoe UI", 11F, FontStyle.Bold));
        riskBasligi.Text = "Yenilemeyebilecek üyeler";

        modelBilgisi.Dock = DockStyle.Bottom;
        modelBilgisi.AutoSizeMode = LabelAutoSizeMode.Vertical;
        modelBilgisi.Padding = new Padding(10, 6, 10, 10);
        Tema.IkincilYaziyaBoya(modelBilgisi);
        modelBilgisi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        riskGrid.Dock = DockStyle.Fill;
        riskGrid.MainView = riskListesi;
        riskListesi.GridControl = riskGrid;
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
        riskPaneli.Controls.Add(modelBilgisi);
        riskPaneli.Controls.Add(riskBasligi);
    }

    /// <summary>
    /// Son tahmine göre en riskli 30 üyeyi ve modelin ölçütlerini gösterir.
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
        modelBilgisi.Text =
            "Yüzde, süren üyeliğin bitince yenilenmeme olasılığıdır (≥%60 kırmızı, ≥%35 turuncu). "
            + olcut
            + " Veriler sentetik örnek veridir; sayılar gerçek bir salonu göstermez.";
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
        riskBasligi.Text = "Yenilemeyebilecek üyeler · hesaplanıyor…";
        try
        {
            await Task.Run(() =>
            {
                if (tahminVar)
                    tahminServisi.Egit();
                else
                    tahminServisi.RiskleriHesapla();
            });
            riskBasligi.Text = "Yenilemeyebilecek üyeler";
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
            riskBasligi.Text = "Yenilemeyebilecek üyeler";
            modelBilgisi.Text = "Tahmin hesaplanamadı: " + hata.Message;
        }
        finally
        {
            hesaplaniyor = false;
        }
    }
}
