using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Yeni paket ekleme ve var olan paketi düzenleme penceresi.
/// </summary>
/// <remarks>
/// Kaydet'e basılınca alanlar pakete aktarılır ve PaketServisi.Kaydet çağrılır. Hata dönerse pencere kapanmaz,
/// hatalı alanların yanında kırmızı simge ve açıklama görünür.
/// </remarks>
public partial class PaketFormu : XtraForm
{
    private readonly PaketServisi servis = new PaketServisi();
    private readonly Paket paket;

    /// <summary>
    /// Doğrulayıcının alan adı → hatanın gösterileceği denetim.
    /// </summary>
    private readonly Dictionary<string, Control> alanDenetimleri;

    /// <param name="duzenlenecek">Düzenlenecek paket; yeni paket için <see langword="null"/>.</param>
    public PaketFormu(Paket? duzenlenecek)
    {
        InitializeComponent();
        Pencere.Hazirla(this);
        Tema.IkincilYaziyaBoya(bilgiEtiketi);
        paket = duzenlenecek ?? new Paket { SureGun = 30 };
        Text = paket.Id == 0 ? "Yeni paket" : "Paketi düzenle · " + paket.Ad;

        alanDenetimleri = new Dictionary<string, Control>
        {
            [nameof(Paket.Ad)] = adKutusu,
            [nameof(Paket.SureGun)] = sureSecici,
            [nameof(Paket.Fiyat)] = fiyatSecici,
            [nameof(Paket.GirisHakki)] = girisHakkiSecici,
            [nameof(Paket.PtSeansSayisi)] = ptSeansSecici,
            [nameof(Paket.DondurmaHakkiGun)] = dondurmaSecici,
        };

        AlanlariDoldur();
    }

    /// <summary>
    /// Kaydedilen paketin Id'si; pencere OK ile kapandıktan sonra listeyi güncellemek için.
    /// </summary>
    public int PaketId => paket.Id;

    /// <summary>
    /// Paketin bilgilerini kutulara yazar.
    /// </summary>
    private void AlanlariDoldur()
    {
        adKutusu.Text = paket.Ad;
        sureSecici.Value = paket.SureGun;
        fiyatSecici.Value = paket.Fiyat;
        sinirsizKutusu.Checked = paket.GirisHakki == null;
        girisHakkiSecici.Value = paket.GirisHakki ?? 10;
        girisHakkiSecici.Enabled = paket.GirisHakki != null;
        ptSeansSecici.Value = paket.PtSeansSayisi;
        dondurmaSecici.Value = paket.DondurmaHakkiGun;
    }

    /// <summary>
    /// Sınırsız seçilince giriş hakkı kutusu kapanır.
    /// </summary>
    private void SinirsizKutusu_CheckedChanged(object? sender, EventArgs e)
    {
        girisHakkiSecici.Enabled = !sinirsizKutusu.Checked;
    }

    /// <summary>
    /// Kutulardaki değerleri pakete aktarır.
    /// </summary>
    private void FormdanAl()
    {
        paket.Ad = adKutusu.Text;
        paket.SureGun = (int)sureSecici.Value;
        paket.Fiyat = fiyatSecici.Value;
        paket.GirisHakki = sinirsizKutusu.Checked ? null : (int)girisHakkiSecici.Value;
        paket.PtSeansSayisi = (int)ptSeansSecici.Value;
        paket.DondurmaHakkiGun = (int)dondurmaSecici.Value;
    }

    private void KaydetDugmesi_Click(object? sender, EventArgs e)
    {
        FormdanAl();
        hataGosterici.ClearErrors();

        Dictionary<string, string> hatalar = servis.Kaydet(paket);
        if (hatalar.Count == 0)
        {
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        Control? ilkHatali = null;
        foreach (KeyValuePair<string, string> hata in hatalar)
        {
            if (!alanDenetimleri.TryGetValue(hata.Key, out Control? denetim))
                continue;
            hataGosterici.SetError(denetim, hata.Value);
            ilkHatali ??= denetim;
        }
        ilkHatali?.Focus();
    }
}
