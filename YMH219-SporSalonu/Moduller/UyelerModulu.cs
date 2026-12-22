using System.Globalization;
using DevExpress.Utils;
using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Items;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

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
    private readonly SimpleButton yeniUyeDugmesi = new SimpleButton();
    private readonly DropDownButton disaAktarDugmesi = new DropDownButton();
    private readonly DXPopupMenu disaAktarMenusu = new DXPopupMenu();
    private readonly System.Windows.Forms.Timer aramaZamanlayicisi =
        new System.Windows.Forms.Timer();

    /// <summary>
    /// Veritabanından okunan bütün kartlar; arama ve süzgeç bu listeden süzer.
    /// </summary>
    private List<UyeKarti> kartlar = new List<UyeKarti>();

    /// <summary>
    /// Süzgeçten geçip listede görünen kartlar (grid'in veri kaynağı).
    /// </summary>
    private List<UyeKarti> gorunen = new List<UyeKarti>();

    public UyelerModulu()
    {
        UstSeridiKur();

        grid.Dock = DockStyle.Fill;
        grid.MainView = liste;
        liste.GridControl = grid;
        Sablon.Yukle(liste.HtmlTemplate, "UyeListesi");
        if (!Yetki.UyeIsleri)
        {
            // Antrenör kendi üyelerini yalnız görür: yeni kayıt düğmesi ve karttaki düğmeler çıkar, çift tık bir şey açmaz.
            liste.HtmlTemplate.Template = Yetki.OgeyiCikar(
                liste.HtmlTemplate.Template,
                "<div class=\"islemler\">"
            );
            yeniUyeDugmesi.Visible = false;
        }
        liste.CustomizeItem += Liste_CustomizeItem;
        liste.ElementMouseClick += Liste_ElementMouseClick;
        liste.DoubleClick += Liste_DoubleClick;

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

    public override string Aciklama =>
        Yetki.UyeIsleri ? "Üyeleri ara, ekle, düzenle ya da pasife al" : "Size bağlı üyeler";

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
        ustSerit.Height = DenetimOlcekli(60);
        ustSerit.BorderStyle = BorderStyles.NoBorder;

        aramaKutusu.Location = Konum(16, 16);
        aramaKutusu.Width = YatayOlcekli(210);
        aramaKutusu.Properties.NullValuePrompt = "Ad, soyad, üye no ya da telefon ara";
        aramaKutusu.EditValueChanged += (s, e) =>
        {
            // Her tuşta zamanlayıcı baştan başlar; 300 ms yazılmazsa süzülür.
            aramaZamanlayicisi.Stop();
            aramaZamanlayicisi.Start();
        };

        durumSuzgeci.Location = Konum(236, 16);
        durumSuzgeci.Width = YatayOlcekli(130);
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

        sayac.Location = Konum(378, 20);
        SayacBicimle(sayac);

        yeniUyeDugmesi.Text = "+  Yeni üye";
        yeniUyeDugmesi.Size = Boyut(120, 32);
        yeniUyeDugmesi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        yeniUyeDugmesi.Location = SagKonum(ustSerit, 136, 14);
        Vurgu.DugmeyiBoya(yeniUyeDugmesi);
        yeniUyeDugmesi.Click += (s, e) => UyeFormunuAc(null);

        // "Dışa aktar" düğmesi "Yeni üye"nin soluna; Antrenör'de o düğme gizli olduğu için onun yerine geçer.
        // Tıklanınca biçim menüsü açılır (PDF / Excel / CSV); üçü de listede görünen üyeleri yazar.
        disaAktarDugmesi.Text = "Dışa aktar";
        disaAktarDugmesi.ToolTip = "Listede görünen üyeleri dışa aktar";
        disaAktarDugmesi.Size = Boyut(116, 32);
        disaAktarDugmesi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        disaAktarDugmesi.Location = SagKonum(ustSerit, Yetki.UyeIsleri ? 136 + 126 : 132, 14);
        // ActAsDropDown DXPopupMenu'yle gövdeye tıkta menüyü açmadı (VM, 21.12: yalnız ok açıyordu); gövde
        // tıkı menüyü kendisi açar, ok kısmı zaten açıyor.
        disaAktarDugmesi.DropDownControl = disaAktarMenusu;
        disaAktarDugmesi.Click += (s, e) => disaAktarDugmesi.ShowDropDown();
        disaAktarMenusu.Items.Add(MenuOgesi("PDF", DisaAktarmaBicimi.Pdf));
        disaAktarMenusu.Items.Add(MenuOgesi("Excel (.xlsx)", DisaAktarmaBicimi.Excel));
        disaAktarMenusu.Items.Add(MenuOgesi("CSV (.csv)", DisaAktarmaBicimi.Csv));
        SayaciSigdir(sayac, disaAktarDugmesi);

        ustSerit.Controls.Add(disaAktarDugmesi);
        ustSerit.Controls.Add(yeniUyeDugmesi);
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

        gorunen = kartlar
            .Where(k => aranan == "" || k.AramaMetni.Replace(" ", "").Contains(aranan))
            .Where(k => durum == "" || k.Durum == durum)
            .ToList();

        grid.DataSource = gorunen;
        int aktifSayisi = kartlar.Count(k => k.Durum == "Aktif");
        sayac.Text = $"{gorunen.Count} / {kartlar.Count} üye · {aktifSayisi} aktif";
    }

    /// <summary>
    /// Dışa aktarma menüsünün bir satırı: tıklanınca listeyi o biçimde kaydeder.
    /// </summary>
    /// <remarks>
    /// Menü, düğmeler gibi temanın yazısını alıyor, yazı boyutu ayarını izlemiyordu (VM'de %120'de menü düğmeden
    /// küçük kaldı); varsayılan yazı açıkça verilir.
    /// </remarks>
    private DXMenuItem MenuOgesi(string metin, DisaAktarmaBicimi bicim)
    {
        DXMenuItem oge = new DXMenuItem(metin, (s, e) => DisaAktar(bicim));
        foreach (AppearanceObject gorunum in new[] { oge.Appearance, oge.AppearanceHovered })
        {
            gorunum.Font = AppearanceObject.DefaultFont;
            gorunum.Options.UseFont = true;
        }
        return oge;
    }

    /// <summary>
    /// Listede o an görünen üyeleri (arama ve durum süzgeci uygulanmış) istenen biçimde kaydeder ve açar.
    /// </summary>
    /// <remarks>
    /// Makbuzdaki gibi: dosya yazılamazsa (aynı adlı dosya açık, klasör izni), PDF yazıcısı ya da dosyayı açacak
    /// program yoksa (ör. Excel kurulu değil) program çökmez, ileti gösterilir; açılamayan dosyanın yeri söylenir.
    /// </remarks>
    private void DisaAktar(DisaAktarmaBicimi bicim)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            UyeListesiDisaAktarim.KaydetVeAc(bicim, gorunen, SuzgecAciklamasi());
        }
        catch (DosyaAcilamadiException ex)
        {
            XtraMessageBox.Show(
                FindForm(),
                $"Üye listesi kaydedildi ama bu bilgisayarda .{UyeListesiDisaAktarim.Uzanti(bicim)} "
                    + $"dosyasını açacak program yok.\n\n{ex.Yol}",
                "Üye listesi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            XtraMessageBox.Show(
                FindForm(),
                "Üye listesi kaydedilemedi: " + ex.Message,
                "Üye listesi",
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
    /// PDF başlığının altına yazılan açıklama, örneğin "Durum: Aktif · Arama: ali".
    /// </summary>
    private string SuzgecAciklamasi()
    {
        List<string> parcalar = new List<string>();
        if (!Yetki.UyeIsleri)
            parcalar.Add($"Antrenör: {Oturum.Kullanici?.AdSoyad}");
        parcalar.Add("Durum: " + durumSuzgeci.Text);
        string aranan = (aramaKutusu.Text ?? "").Trim();
        if (aranan != "")
            parcalar.Add("Arama: " + aranan);
        return string.Join(" · ", parcalar);
    }

    /// <summary>
    /// Karttaki düğmelere tıklanınca ilgili işlemi yapar.
    /// </summary>
    private void Liste_ElementMouseClick(object? sender, ItemsViewHtmlElementMouseEventArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not UyeKarti kart)
            return;
        if (e.ElementId == "duzenle")
            UyeFormunuAc(kart.Id);
        else if (e.ElementId == "aktiflik")
            AktifligiDegistir(kart);
    }

    /// <summary>
    /// Onay alıp üyeyi pasife alır ya da geri alır, yalnız o kartı yeniler.
    /// </summary>
    private void AktifligiDegistir(UyeKarti kart)
    {
        string soru = kart.Aktif
            ? $"{kart.AdSoyad} pasife alınsın mı?\n\nÜye silinmez; geçmişi saklanır ama turnikeden geçemez."
            : $"{kart.AdSoyad} yeniden aktif yapılsın mı?";
        if (kart.Aktif && kart.Durum is "Aktif" or "Donduruldu" or "Bekliyor")
            soru += $"\n\nDikkat: üyenin süren bir üyeliği var ({kart.PaketAdi}).";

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
        KartiYenile(kart.Id);
    }

    /// <summary>
    /// Karta çift tıklanınca üyeyi düzenleme penceresini açar.
    /// </summary>
    private void Liste_DoubleClick(object? sender, EventArgs e)
    {
        if (!Yetki.UyeIsleri)
            return;
        if (liste.GetFocusedRow() is UyeKarti kart)
            UyeFormunuAc(kart.Id);
    }

    /// <summary>
    /// Üye formunu açar; kaydedilirse listeyi günceller.
    /// </summary>
    /// <param name="uyeId">Düzenlenecek üye; yeni üye için <see langword="null"/>.</param>
    private void UyeFormunuAc(int? uyeId)
    {
        Uye? uye = uyeId == null ? null : servis.Getir(uyeId.Value);
        using UyeFormu form = new UyeFormu(uye);
        if (form.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        if (uyeId == null)
        {
            // Yeni üye: liste sırası değiştiği için baştan okunur, arama yeni üyeyi gösterecek biçimde ayarlanır.
            Yenile();
            aramaKutusu.Text = servis.Getir(form.UyeId)?.UyeNo ?? "";
        }
        else
        {
            KartiYenile(form.UyeId);
        }
    }

    /// <summary>
    /// Tek bir kartı veritabanından yeniden hesaplar ve yalnız o satırı yeniden çizer.
    /// </summary>
    /// <remarks>
    /// K4 ölçümü: bütün listeyi yeniden bağlamak ~0,5 sn, tek satırı yenilemek (RefreshRow) ~4 ms.
    /// </remarks>
    private void KartiYenile(int uyeId)
    {
        UyeKarti? yeni = servis.KartGetir(uyeId);
        if (yeni == null)
            return;
        int tumIndeks = kartlar.FindIndex(k => k.Id == uyeId);
        if (tumIndeks >= 0)
            kartlar[tumIndeks] = yeni;
        int gorunenIndeks = gorunen.FindIndex(k => k.Id == uyeId);
        if (gorunenIndeks >= 0)
        {
            gorunen[gorunenIndeks] = yeni;
            liste.RefreshRow(liste.GetRowHandle(gorunenIndeks));
        }
    }

    /// <summary>
    /// Her kart çizilirken rozetin rengini üyenin durumuna göre ayarlar.
    /// </summary>
    private void Liste_CustomizeItem(object? sender, CustomizeItemArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not UyeKarti kart)
            return;
        var nokta = e.Element.FindElementById("nokta");
        if (nokta != null)
            nokta.ClassName = kart.DurumSinifi.Replace("rozet-", "nokta-");
        var dolgu = e.Element.FindElementById("dolgu");
        if (dolgu != null)
            dolgu.ClassName = kart.CubukSinifi;
        var avatar = e.Element.FindElementById("avatar");
        if (avatar != null)
            avatar.ClassName = kart.Aktif ? "avatar" : "avatar-pasif";
        var ad = e.Element.FindElementById("ad");
        if (ad != null)
            ad.ClassName = kart.Aktif ? "ad" : "ad-pasif";
    }
}
