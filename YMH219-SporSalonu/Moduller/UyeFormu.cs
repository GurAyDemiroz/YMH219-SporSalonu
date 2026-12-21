using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Yeni üye ekleme ve var olan üyeyi düzenleme penceresi.
/// </summary>
/// <remarks>
/// Kaydet'e basılınca alanlar üyeye aktarılır ve UyeServisi.Kaydet çağrılır. Hata dönerse pencere kapanmaz,
/// hatalı alanların yanında kırmızı simge ve açıklama görünür.
/// </remarks>
public partial class UyeFormu : XtraForm
{
    private readonly UyeServisi servis = new UyeServisi();
    private readonly Uye uye;

    /// <summary>
    /// Doğrulayıcının alan adı → hatanın gösterileceği denetim.
    /// </summary>
    private readonly Dictionary<string, Control> alanDenetimleri;

    /// <param name="duzenlenecek">Düzenlenecek üye; yeni üye için <see langword="null"/>.</param>
    public UyeFormu(Uye? duzenlenecek)
    {
        InitializeComponent();
        Pencere.Hazirla(this);
        uye = duzenlenecek
            ?? new Uye
            {
                DogumTarihi = DateTime.Today.AddYears(-25),
                Cinsiyet = Cinsiyet.Belirtilmedi,
                Hedef = UyeHedefi.Kondisyon,
            };
        Text = uye.Id == 0 ? "Yeni üye" : "Üyeyi düzenle · " + uye.UyeNo;

        alanDenetimleri = new Dictionary<string, Control>
        {
            [nameof(Uye.Ad)] = adKutusu,
            [nameof(Uye.Soyad)] = soyadKutusu,
            [nameof(Uye.Telefon)] = telefonKutusu,
            [nameof(Uye.Eposta)] = epostaKutusu,
            [nameof(Uye.DogumTarihi)] = dogumTarihiSecici,
            [nameof(Uye.AcilKisi)] = acilKisiKutusu,
            [nameof(Uye.AcilTelefon)] = acilTelefonKutusu,
        };

        SecenekleriDoldur();
        AlanlariDoldur();
    }

    /// <summary>
    /// Kaydedilen üyenin Id'si; pencere OK ile kapandıktan sonra listeyi güncellemek için.
    /// </summary>
    public int UyeId => uye.Id;

    /// <summary>
    /// Açılır listelere Türkçe adlı seçenekleri koyar.
    /// </summary>
    private void SecenekleriDoldur()
    {
        cinsiyetSecici.Properties.Items.AddRange(
            new[]
            {
                new Secenek<Cinsiyet>(Cinsiyet.Kadin, "Kadın"),
                new Secenek<Cinsiyet>(Cinsiyet.Erkek, "Erkek"),
                new Secenek<Cinsiyet>(Cinsiyet.Belirtilmedi, "Belirtilmedi"),
            }
        );
        hedefSecici.Properties.Items.AddRange(
            new[]
            {
                new Secenek<UyeHedefi>(UyeHedefi.KiloVerme, "Kilo verme"),
                new Secenek<UyeHedefi>(UyeHedefi.KasKazanma, "Kas kazanma"),
                new Secenek<UyeHedefi>(UyeHedefi.Kondisyon, "Kondisyon"),
                new Secenek<UyeHedefi>(UyeHedefi.Saglik, "Sağlık"),
            }
        );
        antrenorSecici.Properties.Items.Add(new Secenek<int?>(null, "Atanmamış"));
        foreach (Antrenor a in servis.AntrenorleriGetir(uye.AntrenorId))
        {
            string ad = a.Aktif ? a.AdSoyad : a.AdSoyad + " (ayrıldı)";
            antrenorSecici.Properties.Items.Add(new Secenek<int?>(a.Id, ad));
        }

        dogumTarihiSecici.Properties.MinValue = DateTime.Today.AddYears(-100);
        dogumTarihiSecici.Properties.MaxValue = DateTime.Today;
    }

    /// <summary>
    /// Üyenin bilgilerini kutulara yazar.
    /// </summary>
    private void AlanlariDoldur()
    {
        uyeNoKutusu.Text = uye.Id == 0 ? "Kaydedince verilecek" : uye.UyeNo;
        adKutusu.Text = uye.Ad;
        soyadKutusu.Text = uye.Soyad;
        telefonKutusu.Text = uye.Telefon;
        epostaKutusu.Text = uye.Eposta;
        dogumTarihiSecici.DateTime = uye.DogumTarihi;
        cinsiyetSecici.SelectedItem = SecenekBul(cinsiyetSecici, uye.Cinsiyet);
        hedefSecici.SelectedItem = SecenekBul(hedefSecici, uye.Hedef);
        antrenorSecici.SelectedItem = SecenekBul(antrenorSecici, uye.AntrenorId);
        acilKisiKutusu.Text = uye.AcilKisi;
        acilTelefonKutusu.Text = uye.AcilTelefon;
        saglikNotuKutusu.Text = uye.SaglikNotu;
    }

    /// <summary>
    /// Açılır listede değeri verilen seçeneği bulur.
    /// </summary>
    private static Secenek<T>? SecenekBul<T>(ComboBoxEdit secici, T deger)
    {
        return secici
            .Properties.Items.OfType<Secenek<T>>()
            .FirstOrDefault(s => EqualityComparer<T>.Default.Equals(s.Deger, deger));
    }

    /// <summary>
    /// Kutulardaki değerleri üyeye aktarır.
    /// </summary>
    private void FormdanAl()
    {
        uye.Ad = adKutusu.Text;
        uye.Soyad = soyadKutusu.Text;
        uye.Telefon = telefonKutusu.Text;
        uye.Eposta = epostaKutusu.Text;
        uye.DogumTarihi = dogumTarihiSecici.DateTime.Date;
        if (cinsiyetSecici.SelectedItem is Secenek<Cinsiyet> cinsiyet)
            uye.Cinsiyet = cinsiyet.Deger;
        if (hedefSecici.SelectedItem is Secenek<UyeHedefi> hedef)
            uye.Hedef = hedef.Deger;
        uye.AntrenorId = (antrenorSecici.SelectedItem as Secenek<int?>)?.Deger;
        uye.AcilKisi = acilKisiKutusu.Text;
        uye.AcilTelefon = acilTelefonKutusu.Text;
        uye.SaglikNotu = saglikNotuKutusu.Text;
    }

    private void KaydetDugmesi_Click(object? sender, EventArgs e)
    {
        FormdanAl();
        hataGosterici.ClearErrors();

        Dictionary<string, string> hatalar = servis.Kaydet(uye);
        if (hatalar.Count == 0)
        {
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        // Düzenlenmiş telefon gibi servisin değiştirdiği değerler kutulara geri yazılır.
        telefonKutusu.Text = uye.Telefon;
        acilTelefonKutusu.Text = uye.AcilTelefon;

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
