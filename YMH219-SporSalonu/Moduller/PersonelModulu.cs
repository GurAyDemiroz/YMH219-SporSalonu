using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Items;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Personel listesi (yalnız Yönetici): giriş hesapları ve antrenörler; ekle, düzenle, PIN sıfırla, pasife al.
/// </summary>
/// <remarks>
/// Personel sayısı az olduğu için liste her değişiklikten sonra baştan okunur (paket listesindeki gibi).
/// Bir antrenöre hesap açılınca kartın anahtarı değiştiği için tek satır yenilemek burada işe yaramaz.
/// </remarks>
public class PersonelModulu : ModulTemeli
{
    private readonly PersonelServisi servis = new PersonelServisi();
    private readonly GridControl grid = new GridControl();
    private readonly ItemsView liste = new ItemsView();
    private readonly PanelControl ustSerit = new PanelControl();
    private readonly CheckEdit pasifKutusu = new CheckEdit();
    private readonly LabelControl sayac = new LabelControl();
    private readonly SimpleButton yeniDugmesi = new SimpleButton();

    /// <summary>
    /// Veritabanından okunan bütün kartlar.
    /// </summary>
    private List<PersonelKarti> kartlar = new List<PersonelKarti>();

    public PersonelModulu()
    {
        UstSeridiKur();

        grid.Dock = DockStyle.Fill;
        grid.MainView = liste;
        liste.GridControl = grid;
        Sablon.Yukle(liste.HtmlTemplate, "PersonelListesi");
        liste.CustomizeItem += Liste_CustomizeItem;
        liste.ElementMouseClick += Liste_ElementMouseClick;
        liste.DoubleClick += Liste_DoubleClick;

        Controls.Add(grid);
        Controls.Add(ustSerit);
    }

    public override string Baslik => "Personel";

    public override string Aciklama => "Programı kullananlar, rolleri ve antrenörler";

    /// <summary>
    /// Kartları veritabanından yeniden okur.
    /// </summary>
    public override void Yenile()
    {
        kartlar = servis.KartlariGetir();
        Suz();
    }

    /// <summary>
    /// Listenin üstündeki "pasifleri de göster" kutusunu, sayacı ve yeni personel düğmesini yerleştirir.
    /// </summary>
    private void UstSeridiKur()
    {
        ustSerit.Dock = DockStyle.Top;
        ustSerit.Height = 60;
        ustSerit.BorderStyle = BorderStyles.NoBorder;

        pasifKutusu.Location = new Point(16, 20);
        pasifKutusu.Width = 220;
        pasifKutusu.Text = "Pasif personeli de göster";
        pasifKutusu.CheckedChanged += (s, e) => Suz();

        sayac.Location = new Point(252, 22);
        sayac.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;

        yeniDugmesi.Text = "+  Yeni personel";
        yeniDugmesi.Size = new Size(136, 32);
        yeniDugmesi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        yeniDugmesi.Location = new Point(ustSerit.Width - 152, 14);
        Vurgu.DugmeyiBoya(yeniDugmesi);
        yeniDugmesi.Click += (s, e) => FormuAc(null);

        ustSerit.Controls.Add(yeniDugmesi);
        ustSerit.Controls.Add(pasifKutusu);
        ustSerit.Controls.Add(sayac);
    }

    /// <summary>
    /// Pasif personeli kutuya göre gizler ya da gösterir, sayacı yazar.
    /// </summary>
    private void Suz()
    {
        grid.DataSource = kartlar.Where(k => k.Aktif || pasifKutusu.Checked).ToList();
        int aktif = kartlar.Count(k => k.Aktif);
        int hesapli = kartlar.Count(k => k.Aktif && k.KullaniciId != null);
        sayac.Text =
            $"{aktif} aktif personel · {hesapli} giriş hesabı · {kartlar.Count - aktif} pasif";
    }

    /// <summary>
    /// Karttaki düğmelere tıklanınca ilgili işlemi yapar.
    /// </summary>
    private void Liste_ElementMouseClick(object? sender, ItemsViewHtmlElementMouseEventArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not PersonelKarti kart)
            return;
        if (e.ElementId == "duzenle")
            FormuAc(kart);
        else if (e.ElementId == "pin" && kart.PinVar)
            PinSifirla(kart);
        else if (e.ElementId == "aktiflik")
            AktifligiDegistir(kart);
    }

    /// <summary>
    /// Karta çift tıklanınca düzenleme penceresini açar.
    /// </summary>
    private void Liste_DoubleClick(object? sender, EventArgs e)
    {
        if (liste.GetFocusedRow() is PersonelKarti kart)
            FormuAc(kart);
    }

    /// <summary>
    /// Personel formunu açar; kaydedilirse listeyi yeniden okur.
    /// </summary>
    /// <param name="kart">Düzenlenecek kişi; yeni personel için <see langword="null"/>.</param>
    private void FormuAc(PersonelKarti? kart)
    {
        PersonelBilgisi? bilgi =
            kart == null ? new PersonelBilgisi() : servis.Getir(kart.KullaniciId, kart.AntrenorId);
        if (bilgi == null)
            return;
        using PersonelFormu form = new PersonelFormu(bilgi);
        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            Yenile();
    }

    /// <summary>
    /// Onay alıp PIN'i siler; kişi bir sonraki girişte yeni PIN'ini kendisi belirler.
    /// </summary>
    private void PinSifirla(PersonelKarti kart)
    {
        DialogResult cevap = XtraMessageBox.Show(
            FindForm(),
            $"{kart.AdSoyad} kişisinin PIN'i sıfırlansın mı?\n\nBir sonraki girişte yeni PIN'ini iki kez yazarak kendisi belirler.",
            "PIN sıfırla",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );
        if (cevap != DialogResult.Yes || kart.KullaniciId == null)
            return;
        servis.PinSifirla(kart.KullaniciId.Value);
        Yenile();
    }

    /// <summary>
    /// Onay alıp personeli pasife alır ya da yeniden aktif yapar; kural engellerse nedenini gösterir.
    /// </summary>
    private void AktifligiDegistir(PersonelKarti kart)
    {
        string soru = kart.Aktif
            ? $"{kart.AdSoyad} pasife alınsın mı?\n\nKayıt silinmez; giriş ekranında görünmez"
                + (kart.RolAdi == "Antrenör" ? ", üyelere antrenör olarak seçilemez." : ".")
            : $"{kart.AdSoyad} yeniden aktif yapılsın mı?";
        DialogResult cevap = XtraMessageBox.Show(
            FindForm(),
            soru,
            kart.AktiflikIslemi,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );
        if (cevap != DialogResult.Yes)
            return;

        string? engel = servis.AktifligiDegistir(kart);
        if (engel != null)
        {
            XtraMessageBox.Show(
                FindForm(),
                engel,
                kart.AktiflikIslemi,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return;
        }
        Yenile();
    }

    /// <summary>
    /// Her kart çizilirken avatarın, adın, durum noktasının ve PIN düğmesinin sınıfını ayarlar.
    /// </summary>
    /// <remarks>
    /// Sınıf öğenin kendisine verilir; üst öğenin sınıfını değiştirmek iç öğeleri yenilemiyor (VM'de görüldü).
    /// </remarks>
    private void Liste_CustomizeItem(object? sender, CustomizeItemArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not PersonelKarti kart)
            return;
        var avatar = e.Element.FindElementById("avatar");
        if (avatar != null)
            avatar.ClassName =
                kart.Ben ? "avatar-ben"
                : kart.Aktif ? "avatar"
                : "avatar-pasif";
        var ad = e.Element.FindElementById("ad");
        if (ad != null)
            ad.ClassName = kart.Aktif ? "ad" : "ad-pasif";
        var nokta = e.Element.FindElementById("nokta");
        if (nokta != null)
            nokta.ClassName = kart.NoktaSinifi;
        var pin = e.Element.FindElementById("pin");
        if (pin != null)
            pin.ClassName = kart.PinVar ? "kart-dugme" : "kart-dugme-gizli";
    }
}
