using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Items;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Paket listesi: süre, fiyat, haklar ve satış sayılarıyla HTML kartlar.
/// </summary>
/// <remarks>
/// Paket sayısı az (onlarca) olduğu için liste her yenilemede baştan bağlanır;
/// üye listesindeki gecikmeli arama burada gerekmez.
/// </remarks>
public class PaketlerModulu : ModulTemeli
{
    private readonly PaketServisi servis = new PaketServisi();
    private readonly GridControl grid = new GridControl();
    private readonly ItemsView liste = new ItemsView();
    private readonly PanelControl ustSerit = new PanelControl();
    private readonly CheckEdit satisDisiKutusu = new CheckEdit();
    private readonly LabelControl sayac = new LabelControl();

    /// <summary>
    /// Veritabanından okunan bütün kartlar.
    /// </summary>
    private List<PaketKarti> kartlar = new List<PaketKarti>();

    /// <summary>
    /// Listede görünen kartlar (grid'in veri kaynağı).
    /// </summary>
    private List<PaketKarti> gorunen = new List<PaketKarti>();

    public PaketlerModulu()
    {
        UstSeridiKur();

        grid.Dock = DockStyle.Fill;
        grid.MainView = liste;
        liste.GridControl = grid;
        Sablon.Yukle(liste.HtmlTemplate, "PaketListesi");
        liste.CustomizeItem += Liste_CustomizeItem;

        Controls.Add(grid);
        Controls.Add(ustSerit);
    }

    public override string Baslik => "Paketler";

    public override string Aciklama => "Satılan paketlerin süresi, fiyatı ve dondurma hakkı";

    /// <summary>
    /// Kartları veritabanından yeniden okur.
    /// </summary>
    public override void Yenile()
    {
        kartlar = servis.KartlariGetir();
        Suz();
    }

    /// <summary>
    /// Listenin üstündeki "satış dışı paketleri göster" kutusunu ve sayacı yerleştirir.
    /// </summary>
    private void UstSeridiKur()
    {
        ustSerit.Dock = DockStyle.Top;
        ustSerit.Height = 60;
        ustSerit.BorderStyle = BorderStyles.NoBorder;

        satisDisiKutusu.Location = new Point(16, 20);
        satisDisiKutusu.Width = 220;
        satisDisiKutusu.Text = "Satış dışı paketleri de göster";
        satisDisiKutusu.CheckedChanged += (s, e) => Suz();

        sayac.Location = new Point(252, 22);
        sayac.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;

        ustSerit.Controls.Add(satisDisiKutusu);
        ustSerit.Controls.Add(sayac);
    }

    /// <summary>
    /// Satış dışı paketleri kutuya göre gizler ya da gösterir.
    /// </summary>
    private void Suz()
    {
        gorunen = kartlar.Where(k => k.Aktif || satisDisiKutusu.Checked).ToList();
        grid.DataSource = gorunen;
        int satistaki = kartlar.Count(k => k.Aktif);
        sayac.Text = $"{satistaki} paket satışta · {kartlar.Count - satistaki} satış dışı";
    }

    /// <summary>
    /// Her kart çizilirken rozetin rengini ve adın soluk olup olmayacağını ayarlar.
    /// </summary>
    /// <remarks>
    /// Sınıf öğenin kendisine verilir; üst öğenin sınıfını değiştirmek iç öğeleri yenilemiyor (VM'de görüldü).
    /// </remarks>
    private void Liste_CustomizeItem(object? sender, CustomizeItemArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not PaketKarti kart)
            return;
        var rozet = e.Element.FindElementById("rozet");
        if (rozet != null)
            rozet.ClassName = kart.DurumSinifi;
        var ad = e.Element.FindElementById("ad");
        if (ad != null)
            ad.ClassName = kart.Aktif ? "ad" : "ad-pasif";
    }
}
