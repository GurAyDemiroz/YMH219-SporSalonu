using System.Globalization;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Items;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Üye listesi: HTML kartlar, arama kutusu ve durum süzgeci.
/// </summary>
/// <remarks>
/// Kartlar DevExpress ItemsView ile çizilir. K4 ölçümünde 300 kartı yeniden bağlamak ~0,5 sn sürdüğü için
/// arama her tuşta değil, yazma bittikten 300 ms sonra yapılır.
/// </remarks>
public class UyelerModulu : ModulTemeli
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    private readonly UyeServisi servis = new UyeServisi();
    private readonly GridControl grid = new GridControl();
    private readonly ItemsView liste = new ItemsView();
    private readonly PanelControl ustSerit = new PanelControl();
    private readonly TextEdit aramaKutusu = new TextEdit();
    private readonly ComboBoxEdit durumSuzgeci = new ComboBoxEdit();
    private readonly LabelControl sayac = new LabelControl();
    private readonly System.Windows.Forms.Timer aramaZamanlayicisi =
        new System.Windows.Forms.Timer();

    /// <summary>
    /// Veritabanından okunan bütün kartlar; arama ve süzgeç bu listeden süzer.
    /// </summary>
    private List<UyeKarti> kartlar = new List<UyeKarti>();

    public UyelerModulu()
    {
        UstSeridiKur();

        grid.Dock = DockStyle.Fill;
        grid.MainView = liste;
        liste.GridControl = grid;
        Sablon.Yukle(liste.HtmlTemplate, "UyeListesi");
        liste.CustomizeItem += Liste_CustomizeItem;

        aramaZamanlayicisi.Interval = 300;
        aramaZamanlayicisi.Tick += (s, e) =>
        {
            aramaZamanlayicisi.Stop();
            Suz();
        };

        Controls.Add(grid);
        Controls.Add(ustSerit);
    }

    public override string Baslik => "Üyeler";

    public override string Aciklama => "Üyeleri ara, ekle, düzenle ya da pasife al";

    /// <summary>
    /// Kartları veritabanından yeniden okur ve geçerli arama ile süzer.
    /// </summary>
    public override void Yenile()
    {
        kartlar = servis.KartlariGetir();
        Suz();
    }

    /// <summary>
    /// Listenin üstündeki arama kutusunu, durum süzgecini ve sayacı yerleştirir.
    /// </summary>
    private void UstSeridiKur()
    {
        ustSerit.Dock = DockStyle.Top;
        ustSerit.Height = 60;
        ustSerit.BorderStyle = BorderStyles.NoBorder;

        aramaKutusu.Location = new Point(16, 16);
        aramaKutusu.Width = 320;
        aramaKutusu.Properties.NullValuePrompt = "Ad, soyad, üye no ya da telefon ara";
        aramaKutusu.EditValueChanged += (s, e) =>
        {
            // Her tuşta zamanlayıcı baştan başlar; 300 ms yazılmazsa süzülür.
            aramaZamanlayicisi.Stop();
            aramaZamanlayicisi.Start();
        };

        durumSuzgeci.Location = new Point(348, 16);
        durumSuzgeci.Width = 160;
        durumSuzgeci.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        durumSuzgeci.Properties.Items.AddRange(
            new[]
            {
                "Bütün üyeler",
                "Aktif",
                "Donduruldu",
                "Bekliyor",
                "Süresi doldu",
                "Üyeliksiz",
                "Pasif",
            }
        );
        durumSuzgeci.SelectedIndex = 0;
        durumSuzgeci.SelectedIndexChanged += (s, e) => Suz();

        sayac.Location = new Point(524, 20);
        sayac.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;

        ustSerit.Controls.Add(aramaKutusu);
        ustSerit.Controls.Add(durumSuzgeci);
        ustSerit.Controls.Add(sayac);
    }

    /// <summary>
    /// Arama metnine ve seçili duruma uyan kartları listeye bağlar.
    /// </summary>
    private void Suz()
    {
        string aranan = (aramaKutusu.Text ?? "").Trim().ToLower(turkce).Replace(" ", "");
        string durum = durumSuzgeci.SelectedIndex > 0 ? durumSuzgeci.Text : "";

        List<UyeKarti> gorunen = kartlar
            .Where(k => aranan == "" || k.AramaMetni.Replace(" ", "").Contains(aranan))
            .Where(k => durum == "" || k.Durum == durum)
            .ToList();

        grid.DataSource = gorunen;
        int aktifSayisi = kartlar.Count(k => k.Durum == "Aktif");
        sayac.Text = $"{gorunen.Count} / {kartlar.Count} üye · {aktifSayisi} aktif üyelik";
    }

    /// <summary>
    /// Her kart çizilirken rozetin rengini üyenin durumuna göre ayarlar.
    /// </summary>
    private void Liste_CustomizeItem(object? sender, CustomizeItemArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not UyeKarti kart)
            return;
        var rozet = e.Element.FindElementById("rozet");
        if (rozet != null)
            rozet.ClassName = kart.DurumSinifi;
    }
}
