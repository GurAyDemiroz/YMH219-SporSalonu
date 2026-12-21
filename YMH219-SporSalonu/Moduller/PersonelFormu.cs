using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Yeni personel ekleme ve var olanı düzenleme penceresi (yalnız Yönetici).
/// </summary>
/// <remarks>
/// Antrenöre özgü alanlar (telefon, uzmanlık, saat ücreti) ve "Giriş hesabı" kutusu yalnız rol Antrenör
/// seçiliyken açıktır; yönetici ve resepsiyonun her zaman giriş hesabı vardır. Kaydet'e basılınca
/// PersonelServisi.Kaydet çağrılır; hata dönerse pencere kapanmaz, hatalı alanın yanında açıklama görünür.
/// </remarks>
public partial class PersonelFormu : XtraForm
{
    private readonly PersonelServisi servis = new PersonelServisi();
    private readonly PersonelBilgisi bilgi;

    /// <summary>
    /// Doğrulayıcının alan adı → hatanın gösterileceği denetim.
    /// </summary>
    private readonly Dictionary<string, Control> alanDenetimleri;

    /// <param name="duzenlenecek">Formda gösterilecek bilgi; yeni personel için boş bir <see cref="PersonelBilgisi"/>.</param>
    public PersonelFormu(PersonelBilgisi duzenlenecek)
    {
        InitializeComponent();
        Pencere.Hazirla(this);
        Tema.IkincilYaziyaBoya(pinBilgisi);
        bilgi = duzenlenecek;
        bool yeni = bilgi.KullaniciId == null && bilgi.AntrenorId == null;
        Text = yeni ? "Yeni personel" : "Personeli düzenle · " + bilgi.AdSoyad;
        // Rol listesinin sırası KullaniciRolu enum'uyla aynıdır: Yonetici, Resepsiyon, Antrenor.
        rolSecici.Properties.Items.AddRange(new[] { "Yönetici", "Resepsiyon", "Antrenör" });
        alanDenetimleri = new Dictionary<string, Control>
        {
            [nameof(PersonelBilgisi.Ad)] = adKutusu,
            [nameof(PersonelBilgisi.Soyad)] = soyadKutusu,
            [nameof(PersonelBilgisi.Rol)] = rolSecici,
            [nameof(PersonelBilgisi.Telefon)] = telefonKutusu,
            [nameof(PersonelBilgisi.SaatUcreti)] = ucretSecici,
            [nameof(PersonelBilgisi.GirisHesabi)] = hesapKutusu,
            [nameof(PersonelBilgisi.YeniPin)] = pinKutusu,
        };
        AlanlariDoldur();
    }

    /// <summary>
    /// Bilgileri kutulara yazar.
    /// </summary>
    private void AlanlariDoldur()
    {
        adKutusu.Text = bilgi.Ad;
        soyadKutusu.Text = bilgi.Soyad;
        rolSecici.SelectedIndex = (int)bilgi.Rol;
        aktifKutusu.Checked = bilgi.Aktif;
        telefonKutusu.Text = bilgi.Telefon;
        uzmanlikKutusu.Text = bilgi.Uzmanlik ?? "";
        ucretSecici.Value = bilgi.SaatUcreti;
        hesapKutusu.Checked = bilgi.GirisHesabi;
        pinBilgisi.Text =
            bilgi.KullaniciId == null ? ""
            : bilgi.PinVar ? "PIN belirlendi. Yeni PIN yazarsanız değişir."
            : "PIN henüz belirlenmedi.";
        AlanlariAcKapat();
    }

    /// <summary>
    /// Role ve giriş hesabı kutusuna göre alanları açar ya da kapatır.
    /// </summary>
    private void AlanlariAcKapat()
    {
        bool antrenor = rolSecici.SelectedIndex == (int)KullaniciRolu.Antrenor;
        telefonKutusu.Enabled = antrenor;
        uzmanlikKutusu.Enabled = antrenor;
        ucretSecici.Enabled = antrenor;
        hesapKutusu.Enabled = antrenor;
        if (!antrenor)
            hesapKutusu.Checked = true;
        pinKutusu.Enabled = hesapKutusu.Checked;
    }

    private void RolSecici_SelectedIndexChanged(object? sender, EventArgs e)
    {
        AlanlariAcKapat();
    }

    private void HesapKutusu_CheckedChanged(object? sender, EventArgs e)
    {
        AlanlariAcKapat();
    }

    /// <summary>
    /// Kutulardaki değerleri bilgiye aktarır.
    /// </summary>
    private void FormdanAl()
    {
        bilgi.Ad = adKutusu.Text;
        bilgi.Soyad = soyadKutusu.Text;
        bilgi.Rol = (KullaniciRolu)rolSecici.SelectedIndex;
        bilgi.Aktif = aktifKutusu.Checked;
        bilgi.Telefon = telefonKutusu.Text;
        bilgi.Uzmanlik = uzmanlikKutusu.Text;
        bilgi.SaatUcreti = ucretSecici.Value;
        bilgi.GirisHesabi = hesapKutusu.Checked;
        bilgi.YeniPin = pinKutusu.Enabled ? pinKutusu.Text : null;
    }

    private void KaydetDugmesi_Click(object? sender, EventArgs e)
    {
        FormdanAl();
        hataGosterici.ClearErrors();
        Dictionary<string, string> hatalar = servis.Kaydet(bilgi);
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
