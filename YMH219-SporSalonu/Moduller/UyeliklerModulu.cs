using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Items;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Üyelik listesi: kimin hangi paketi ne zamana kadar kullandığı, kalan hakları ve durumu HTML kartlarla.
/// </summary>
/// <remarks>
/// Üyelik sayısı yüzlerce olabilir; "bitenleri de göster" kutusu listeyi yeniden bağlar (yaklaşık yarım saniye,
/// K4 ölçümü). Bu yüzden süzgeç yalnız kutu değişince çalışır, kayıt sonrası güncellemeler tek satırla yapılır.
/// </remarks>
public class UyeliklerModulu : ModulTemeli
{
    private readonly UyelikServisi servis = new UyelikServisi();
    private readonly DondurmaServisi dondurmaServisi = new DondurmaServisi();
    private readonly GridControl grid = new GridControl();
    private readonly ItemsView liste = new ItemsView();
    private readonly PanelControl ustSerit = new PanelControl();
    private readonly CheckEdit bitenlerKutusu = new CheckEdit();
    private readonly LabelControl sayac = new LabelControl();
    private readonly SimpleButton yeniUyelikDugmesi = new SimpleButton();

    /// <summary>
    /// Veritabanından okunan bütün kartlar.
    /// </summary>
    private List<UyelikKarti> kartlar = new List<UyelikKarti>();

    /// <summary>
    /// Listede görünen kartlar (grid'in veri kaynağı).
    /// </summary>
    private List<UyelikKarti> gorunen = new List<UyelikKarti>();

    public UyeliklerModulu()
    {
        UstSeridiKur();

        grid.Dock = DockStyle.Fill;
        grid.MainView = liste;
        liste.GridControl = grid;
        Sablon.Yukle(liste.HtmlTemplate, "UyelikListesi");
        liste.CustomizeItem += Liste_CustomizeItem;
        liste.ElementMouseClick += Liste_ElementMouseClick;

        Controls.Add(grid);
        Controls.Add(ustSerit);
    }

    public override string Baslik => "Üyelikler";

    public override string Aciklama => "Satılan paketler, kalan günler ve yenileme zinciri";

    /// <summary>
    /// Kartları veritabanından yeniden okur.
    /// </summary>
    public override void Yenile()
    {
        kartlar = servis.KartlariGetir();
        Suz();
    }

    /// <summary>
    /// Listenin üstündeki "bitenleri de göster" kutusunu, sayacı ve yeni üyelik düğmesini yerleştirir.
    /// </summary>
    private void UstSeridiKur()
    {
        ustSerit.Dock = DockStyle.Top;
        ustSerit.Height = 60;
        ustSerit.BorderStyle = BorderStyles.NoBorder;

        bitenlerKutusu.Location = new Point(16, 20);
        bitenlerKutusu.Width = 260;
        bitenlerKutusu.Text = "Biten ve iptal edilenleri de göster";
        bitenlerKutusu.CheckedChanged += (s, e) => Suz();

        sayac.Location = new Point(292, 22);
        sayac.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;

        yeniUyelikDugmesi.Text = "+  Yeni üyelik";
        yeniUyelikDugmesi.Size = new Size(120, 32);
        yeniUyelikDugmesi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        yeniUyelikDugmesi.Location = new Point(ustSerit.Width - 136, 14);
        Vurgu.DugmeyiBoya(yeniUyelikDugmesi);
        yeniUyelikDugmesi.Click += (s, e) => SatisFormunuAc(null);

        ustSerit.Controls.Add(yeniUyelikDugmesi);
        ustSerit.Controls.Add(bitenlerKutusu);
        ustSerit.Controls.Add(sayac);
    }

    /// <summary>
    /// Biten ve iptal edilen üyelikleri kutuya göre gizler ya da gösterir.
    /// </summary>
    private void Suz()
    {
        gorunen = kartlar.Where(k => k.Suruyor || bitenlerKutusu.Checked).ToList();
        grid.DataSource = gorunen;
        int suren = kartlar.Count(k => k.Suruyor);
        sayac.Text = $"{suren} süren üyelik · {kartlar.Count - suren} biten ya da iptal";
    }

    /// <summary>
    /// Karttaki Yenile düğmesi yenileme penceresini, Dondur düğmesi dondurma penceresini açar.
    /// </summary>
    private void Liste_ElementMouseClick(object? sender, ItemsViewHtmlElementMouseEventArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not UyelikKarti kart)
            return;
        if (e.ElementId == "yenile" && kart.Yenilenebilir)
            SatisFormunuAc(kart.Id);
        else if (e.ElementId == "dondur" && kart.Dondurulabilir)
            DondurmaFormunuAc(kart.Id);
    }

    /// <summary>
    /// Dondurma penceresini açar; dondurma kaydedilirse listeyi yeniden okur.
    /// </summary>
    /// <remarks>
    /// Dondurma bitişi uzattığı için kart listedeki yerini değiştirir; satıştaki gibi liste baştan bağlanır.
    /// </remarks>
    private void DondurmaFormunuAc(int uyelikId)
    {
        DondurmaHakki? hak = dondurmaServisi.HakkiGetir(uyelikId);
        if (hak == null)
            return;
        using DondurmaFormu form = new DondurmaFormu(hak);
        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            Yenile();
    }

    /// <summary>
    /// Satış penceresini açar; satış kaydedilirse listeyi yeniden okur.
    /// </summary>
    /// <remarks>
    /// Yeni kart bitiş tarihine göre listenin ortasına bir yere oturur, yenilemede eski kartın Yenile düğmesi de
    /// kaybolmalı; tek satır eklemek yerine liste baştan bağlanır (satış elle yapılan seyrek bir iş, yarım saniyelik
    /// yenileme kabul edilebilir).
    /// </remarks>
    /// <param name="yenilenecekId">Yenilenecek üyelik; yeni satış için <see langword="null"/>.</param>
    private void SatisFormunuAc(int? yenilenecekId)
    {
        Uyelik? yenilenecek = yenilenecekId == null ? null : servis.Getir(yenilenecekId.Value);
        using UyelikSatisFormu form = new UyelikSatisFormu(yenilenecek);
        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            Yenile();
    }

    /// <summary>
    /// Her kart çizilirken durum noktasının rengini üyelik durumuna göre ayarlar; yenilenemeyen kartta Yenile,
    /// dondurulamayan kartta Dondur düğmesini gizler.
    /// </summary>
    /// <remarks>
    /// Sınıf öğenin kendisine verilir; üst öğenin sınıfını değiştirmek iç öğeleri yenilemiyor (VM'de görüldü).
    /// </remarks>
    private void Liste_CustomizeItem(object? sender, CustomizeItemArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not UyelikKarti kart)
            return;
        var rozet = e.Element.FindElementById("rozet");
        if (rozet != null)
            rozet.ClassName = kart.DurumSinifi.Replace("rozet-", "nokta-");
        var yenile = e.Element.FindElementById("yenile");
        if (yenile != null)
            yenile.Hidden = !kart.Yenilenebilir;
        var dondur = e.Element.FindElementById("dondur");
        if (dondur != null)
            dondur.Hidden = !kart.Dondurulabilir;
    }
}
