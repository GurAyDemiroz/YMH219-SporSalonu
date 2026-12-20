using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Items;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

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
    private readonly SimpleButton yeniPaketDugmesi = new SimpleButton();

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
        if (!Yetki.PaketDuzenleyebilir)
        {
            // Resepsiyon paketleri yalnız görür: yeni kayıt düğmesi ve karttaki düğmeler çıkar, çift tık bir şey açmaz.
            liste.HtmlTemplate.Template = Yetki.OgeyiCikar(
                liste.HtmlTemplate.Template,
                "<div class=\"islemler\">"
            );
            yeniPaketDugmesi.Visible = false;
        }
        liste.CustomizeItem += Liste_CustomizeItem;
        liste.ElementMouseClick += Liste_ElementMouseClick;
        liste.DoubleClick += Liste_DoubleClick;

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
    /// Listenin üstündeki "satış dışı paketleri göster" kutusunu, sayacı ve yeni paket düğmesini yerleştirir.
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

        yeniPaketDugmesi.Text = "+  Yeni paket";
        yeniPaketDugmesi.Size = new Size(120, 32);
        yeniPaketDugmesi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        yeniPaketDugmesi.Location = new Point(ustSerit.Width - 136, 14);
        Vurgu.DugmeyiBoya(yeniPaketDugmesi);
        yeniPaketDugmesi.Click += (s, e) => PaketFormunuAc(null);

        ustSerit.Controls.Add(yeniPaketDugmesi);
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
    /// Karttaki düğmelere tıklanınca ilgili işlemi yapar.
    /// </summary>
    private void Liste_ElementMouseClick(object? sender, ItemsViewHtmlElementMouseEventArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not PaketKarti kart)
            return;
        if (e.ElementId == "duzenle")
            PaketFormunuAc(kart.Id);
        else if (e.ElementId == "aktiflik")
            AktifligiDegistir(kart);
    }

    /// <summary>
    /// Onay alıp paketi satıştan kaldırır ya da satışa geri alır.
    /// </summary>
    /// <remarks>
    /// Satış dışı paketler gizliyse kaldırılan kart listeden çıkar; bu yüzden yalnız o satır değil liste yeniden bağlanır
    /// (paket sayısı az, maliyeti önemsiz).
    /// </remarks>
    private void AktifligiDegistir(PaketKarti kart)
    {
        string soru = kart.Aktif
            ? $"{kart.Ad} satıştan kaldırılsın mı?\n\nPaket silinmez; yeni üyelik satışında seçilemez."
            : $"{kart.Ad} yeniden satışa alınsın mı?";
        if (kart.Aktif && kart.SurenUyelik > 0)
            soru +=
                $"\n\nBu paketle süren {kart.SurenUyelik} üyelik var; bitişlerine kadar geçerli kalırlar.";

        DialogResult cevap = XtraMessageBox.Show(
            FindForm(),
            soru,
            kart.AktiflikIslemi,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );
        if (cevap != DialogResult.Yes)
            return;
        servis.AktifligiDegistir(kart.Id, !kart.Aktif);
        Yenile();
    }

    /// <summary>
    /// Karta çift tıklanınca paketi düzenleme penceresini açar.
    /// </summary>
    private void Liste_DoubleClick(object? sender, EventArgs e)
    {
        if (!Yetki.PaketDuzenleyebilir)
            return;
        if (liste.GetFocusedRow() is PaketKarti kart)
            PaketFormunuAc(kart.Id);
    }

    /// <summary>
    /// Paket formunu açar; kaydedilirse listeyi günceller.
    /// </summary>
    /// <param name="paketId">Düzenlenecek paket; yeni paket için <see langword="null"/>.</param>
    private void PaketFormunuAc(int? paketId)
    {
        Paket? paket = paketId == null ? null : servis.Getir(paketId.Value);
        using PaketFormu form = new PaketFormu(paket);
        if (form.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        if (paketId == null)
            Yenile(); // Yeni paket süre ve fiyat sırasında yerine otursun diye liste baştan okunur.
        else
            KartiYenile(form.PaketId);
    }

    /// <summary>
    /// Tek bir kartı veritabanından yeniden hesaplar ve yalnız o satırı yeniden çizer.
    /// </summary>
    private void KartiYenile(int paketId)
    {
        PaketKarti? yeni = servis.KartGetir(paketId);
        if (yeni == null)
            return;
        int tumIndeks = kartlar.FindIndex(k => k.Id == paketId);
        if (tumIndeks >= 0)
            kartlar[tumIndeks] = yeni;
        int gorunenIndeks = gorunen.FindIndex(k => k.Id == paketId);
        if (gorunenIndeks >= 0)
        {
            gorunen[gorunenIndeks] = yeni;
            liste.RefreshRow(liste.GetRowHandle(gorunenIndeks));
        }
    }

    /// <summary>
    /// Her kart çizilirken durum noktasının rengini ve adın soluk olup olmayacağını ayarlar.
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
            rozet.ClassName = kart.DurumSinifi.Replace("rozet-", "nokta-");
        var ad = e.Element.FindElementById("ad");
        if (ad != null)
            ad.ClassName = kart.Aktif ? "ad" : "ad-pasif";
    }
}
