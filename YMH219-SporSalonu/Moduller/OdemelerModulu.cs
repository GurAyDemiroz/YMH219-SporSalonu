using System.Globalization;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Items;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Ödeme listesi: seçilen dönemdeki ödeme ve iadeler HTML kartlarla, üstte dönem tahsilatı ve toplam açık borç.
/// </summary>
/// <remarks>
/// Ödeme sayısı üyelikten fazla (her üyelikte 1–3); bütün kayıtları bağlamak yavaş olacağı için
/// liste varsayılan olarak son 30 günle sınırlanır, dönem seçiciyle genişletilir.
/// </remarks>
public class OdemelerModulu : ModulTemeli
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");
    private readonly OdemeServisi servis = new OdemeServisi();
    private readonly GridControl grid = new GridControl();
    private readonly ItemsView liste = new ItemsView();
    private readonly PanelControl ustSerit = new PanelControl();
    private readonly ComboBoxEdit donemSecici = new ComboBoxEdit();
    private readonly LabelControl ozet = new LabelControl();
    private readonly LabelControl borc = new LabelControl();
    private readonly SimpleButton odemeAlDugmesi = new SimpleButton();

    private List<OdemeKarti> kartlar = new List<OdemeKarti>();

    public OdemelerModulu()
    {
        UstSeridiKur();

        grid.Dock = DockStyle.Fill;
        grid.MainView = liste;
        liste.GridControl = grid;
        Sablon.Yukle(liste.HtmlTemplate, "OdemeListesi");
        liste.CustomizeItem += Liste_CustomizeItem;
        liste.ElementMouseClick += Liste_ElementMouseClick;

        Controls.Add(grid);
        Controls.Add(ustSerit);
    }

    public override string Baslik => "Ödemeler";

    public override string Aciklama => "Tahsilatlar, iadeler ve açık borç";

    /// <summary>
    /// Seçili dönemin kartlarını ve açık borcu veritabanından yeniden okur.
    /// </summary>
    public override void Yenile()
    {
        DateTime? baslangic = (donemSecici.SelectedItem as Secenek<int?>)?.Deger is int gun
            ? DateTime.Today.AddDays(-gun)
            : null;
        kartlar = servis.KartlariGetir(baslangic);
        grid.DataSource = kartlar;
        ozet.Text = OdemeServisi.DonemOzeti(kartlar);

        (int sayi, decimal tutar) = servis.AcikBorc();
        borc.Text = $"Açık borç: {sayi} üyelikte {tutar.ToString("N0", turkce)} ₺";
    }

    /// <summary>
    /// Listenin üstündeki dönem seçicisini, dönem özetini, açık borç yazısını ve ödeme al düğmesini yerleştirir.
    /// </summary>
    private void UstSeridiKur()
    {
        ustSerit.Dock = DockStyle.Top;
        ustSerit.Height = 60;
        ustSerit.BorderStyle = BorderStyles.NoBorder;

        donemSecici.Location = new Point(16, 18);
        donemSecici.Width = 140;
        donemSecici.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        donemSecici.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Combo));
        donemSecici.Properties.Items.AddRange(
            new object[]
            {
                new Secenek<int?>(7, "Son 7 gün"),
                new Secenek<int?>(30, "Son 30 gün"),
                new Secenek<int?>(365, "Son 1 yıl"),
                new Secenek<int?>(null, "Tümü"),
            }
        );
        donemSecici.SelectedIndex = 1;
        donemSecici.SelectedIndexChanged += (s, e) => Yenile();

        ozet.Location = new Point(172, 22);
        ozet.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;

        borc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        borc.AutoSizeMode = LabelAutoSizeMode.None;
        borc.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        borc.Appearance.ForeColor = Color.FromArgb(224, 49, 49);
        borc.Size = new Size(300, 20);
        borc.Location = new Point(ustSerit.Width - 452, 22);

        odemeAlDugmesi.Text = "+  Ödeme al";
        odemeAlDugmesi.Size = new Size(120, 32);
        odemeAlDugmesi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        odemeAlDugmesi.Location = new Point(ustSerit.Width - 136, 14);
        odemeAlDugmesi.Appearance.BackColor = Color.FromArgb(46, 91, 255);
        odemeAlDugmesi.Appearance.ForeColor = Color.White;
        odemeAlDugmesi.Appearance.Options.UseBackColor = true;
        odemeAlDugmesi.Appearance.Options.UseForeColor = true;
        odemeAlDugmesi.Click += (s, e) => OdemeFormunuAc();

        ustSerit.Controls.Add(odemeAlDugmesi);
        ustSerit.Controls.Add(donemSecici);
        ustSerit.Controls.Add(ozet);
        ustSerit.Controls.Add(borc);
    }

    /// <summary>
    /// Ödeme penceresini açar; ödeme alınırsa liste, özet ve açık borç yeniden okunur ve makbuz sorulur.
    /// </summary>
    /// <remarks>
    /// Yeni ödeme listenin en üstüne girer ve açık borç değişir; tek satır yenilemek yetmediği için liste baştan bağlanır.
    /// </remarks>
    private void OdemeFormunuAc()
    {
        using OdemeFormu form = new OdemeFormu();
        if (form.ShowDialog(FindForm()) != DialogResult.OK)
            return;
        Yenile();
        DialogResult cevap = XtraMessageBox.Show(
            FindForm(),
            $"Ödeme kaydedildi ({OdemeServisi.MakbuzNo(form.OdemeId)}). Makbuz oluşturulsun mu?",
            "Makbuz",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );
        if (cevap == DialogResult.Yes)
            MakbuzAc(form.OdemeId);
    }

    /// <summary>
    /// Karttaki Makbuz düğmesine tıklanınca o ödemenin makbuzunu oluşturup açar.
    /// </summary>
    private void Liste_ElementMouseClick(object? sender, ItemsViewHtmlElementMouseEventArgs e)
    {
        if (e.ElementId == "makbuz" && liste.GetRow(e.RowHandle) is OdemeKarti kart)
            MakbuzAc(kart.Id);
    }

    /// <summary>
    /// Makbuzu PDF olarak Belgelerim\SporSalonu\Makbuzlar klasörüne kaydeder ve açar.
    /// </summary>
    /// <remarks>
    /// Dosya yazılamazsa (klasör izni, aynı PDF başka programda açık) ya da bilgisayarda PDF görüntüleyici yoksa
    /// program çökmez, hata kullanıcıya gösterilir.
    /// </remarks>
    private void MakbuzAc(int odemeId)
    {
        MakbuzBilgisi? makbuz = servis.MakbuzBilgisiGetir(odemeId);
        if (makbuz == null)
            return;
        try
        {
            Cursor = Cursors.WaitCursor;
            MakbuzOlusturucu.OlusturVeAc(makbuz);
        }
        catch (Exception ex)
            when (ex
                    is IOException
                        or UnauthorizedAccessException
                        or System.ComponentModel.Win32Exception
            )
        {
            XtraMessageBox.Show(
                FindForm(),
                "Makbuz oluşturulamadı: " + ex.Message,
                "Makbuz",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// Her kart çizilirken simgenin, tutarın ve rozetin rengini ödeme ya da iadeye göre ayarlar.
    /// </summary>
    /// <remarks>
    /// Sınıf öğenin kendisine verilir; üst öğenin sınıfını değiştirmek iç öğeleri yenilemiyor (VM'de görüldü).
    /// </remarks>
    private void Liste_CustomizeItem(object? sender, CustomizeItemArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not OdemeKarti kart)
            return;
        var simge = e.Element.FindElementById("simge");
        if (simge != null)
            simge.ClassName = kart.Iade ? "simge-yazisi iade-simge" : "simge-yazisi odeme-simge";
        var tutar = e.Element.FindElementById("tutar");
        if (tutar != null)
            tutar.ClassName = kart.Iade ? "tutar-iade" : "tutar";
        var rozet = e.Element.FindElementById("rozet");
        if (rozet != null)
            rozet.ClassName = kart.Iade ? "rozet-kirmizi" : "rozet-yesil";
    }
}
