using System.Globalization;
using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Üyeye paket satma penceresi: üye, paket ve başlangıç seçilir; bitiş, fiyat ve haklar paketten hesaplanıp gösterilir.
/// </summary>
/// <remarks>
/// Kaydet'e basılınca UyelikServisi.Sat çağrılır. Hata dönerse pencere kapanmaz,
/// hatalı alanların yanında kırmızı simge ve açıklama görünür.
/// </remarks>
public partial class UyelikSatisFormu : XtraForm
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");
    private readonly UyelikServisi servis = new UyelikServisi();
    private readonly PaketServisi paketServisi = new PaketServisi();

    /// <summary>
    /// Doğrulayıcının alan adı → hatanın gösterileceği denetim.
    /// </summary>
    private readonly Dictionary<string, Control> alanDenetimleri;

    /// <summary>
    /// Açılır listedeki paketler; özet bunlardan hesaplanır.
    /// </summary>
    private List<Paket> paketler = new List<Paket>();

    /// <param name="yenilenecek">
    /// Yenilenecek üyelik: üye sabitlenir, aynı paket seçilir, başlangıç bitişinin ertesi günü olur.
    /// Yeni satış için <see langword="null"/>.
    /// </param>
    public UyelikSatisFormu(Uyelik? yenilenecek = null)
    {
        InitializeComponent();
        Pencere.Hazirla(this);
        Tema.IkincilYaziyaBoya(ozetEtiketi);

        alanDenetimleri = new Dictionary<string, Control>
        {
            [nameof(Uyelik.UyeId)] = uyeSecici,
            [nameof(Uyelik.PaketId)] = paketSecici,
            [nameof(Uyelik.Baslangic)] = baslangicSecici,
        };

        SecenekleriDoldur();
        baslangicSecici.DateTime = DateTime.Today;
        if (yenilenecek != null)
            YenilemeIcinDoldur(yenilenecek);
        OzetiGuncelle();
    }

    /// <summary>
    /// Yenilemede üyeyi sabitler, paketi önceki üyelikteki paketle aynı seçer (hâlâ satıştaysa)
    /// ve başlangıcı önceki bitişin ertesi gününe (geçmişte kaldıysa bugüne) getirir.
    /// </summary>
    private void YenilemeIcinDoldur(Uyelik onceki)
    {
        Text = "Üyeliği yenile · " + onceki.Uye.AdSoyad;
        uyeSecici.SelectedItem = uyeSecici
            .Properties.Items.OfType<Secenek<int>>()
            .FirstOrDefault(s => s.Deger == onceki.UyeId);
        uyeSecici.Enabled = false;
        paketSecici.SelectedItem = paketSecici
            .Properties.Items.OfType<Secenek<int>>()
            .FirstOrDefault(s => s.Deger == onceki.PaketId);

        DateTime ertesiGun = onceki.Bitis.Date.AddDays(1);
        baslangicSecici.DateTime = ertesiGun > DateTime.Today ? ertesiGun : DateTime.Today;
    }

    /// <summary>
    /// Kaydedilen üyeliğin Id'si; pencere OK ile kapandıktan sonra listeyi güncellemek için.
    /// </summary>
    public int UyelikId { get; private set; }

    /// <summary>
    /// Üye ve paket listelerini doldurur.
    /// </summary>
    private void SecenekleriDoldur()
    {
        foreach (Uye uye in servis.SatilabilirUyeler())
            uyeSecici.Properties.Items.Add(
                new Secenek<int>(uye.Id, $"{uye.AdSoyad} · {uye.UyeNo}")
            );

        paketler = paketServisi.SatistakiPaketler();
        foreach (Paket paket in paketler)
            paketSecici.Properties.Items.Add(
                new Secenek<int>(paket.Id, $"{paket.Ad} · {paket.Fiyat.ToString("N0", turkce)} ₺")
            );

        DateTime bugun = DateTime.Today;
        baslangicSecici.Properties.MinValue = bugun.AddDays(-UyelikDogrulayici.EnFazlaGeriGun);
        baslangicSecici.Properties.MaxValue = bugun.AddDays(UyelikDogrulayici.EnFazlaIleriGun);
    }

    /// <summary>
    /// Seçili paketi döndürür; seçim yoksa <see langword="null"/>.
    /// </summary>
    private Paket? SeciliPaket()
    {
        if (paketSecici.SelectedItem is not Secenek<int> secim)
            return null;
        return paketler.FirstOrDefault(p => p.Id == secim.Deger);
    }

    /// <summary>
    /// Paket ya da başlangıç değişince bitişi, fiyatı ve hakları alttaki özette gösterir.
    /// </summary>
    private void OzetiGuncelle()
    {
        Paket? paket = SeciliPaket();
        if (paket == null)
        {
            ozetEtiketi.Text = "Paket seçilince bitiş tarihi, fiyat ve haklar burada görünür.";
            return;
        }
        DateTime baslangic = baslangicSecici.DateTime.Date;
        DateTime bitis = baslangic.AddDays(paket.SureGun - 1);
        string durum = baslangic > DateTime.Today ? "Bekliyor (başlangıç gününde açılır)" : "Aktif";
        ozetEtiketi.Text =
            $"Bitiş: {bitis.ToString("dd.MM.yyyy", turkce)} · {PaketServisi.OzellikMetni(paket)}\n"
            + $"Tutar: {paket.Fiyat.ToString("N0", turkce)} ₺ · Durum: {durum}";
    }

    private void Secim_Degisti(object? sender, EventArgs e)
    {
        OzetiGuncelle();
    }

    private void KaydetDugmesi_Click(object? sender, EventArgs e)
    {
        hataGosterici.ClearErrors();
        Uyelik uyelik = new Uyelik
        {
            UyeId = (uyeSecici.SelectedItem as Secenek<int>)?.Deger ?? 0,
            PaketId = (paketSecici.SelectedItem as Secenek<int>)?.Deger ?? 0,
            Baslangic = baslangicSecici.DateTime.Date,
        };

        Dictionary<string, string> hatalar = servis.Sat(uyelik);
        if (hatalar.Count == 0)
        {
            UyelikId = uyelik.Id;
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
