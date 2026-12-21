using System.Globalization;
using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Üyelik dondurma penceresi: ilk gün, gün sayısı, neden ve belge seçilir; yeni bitiş canlı gösterilir.
/// </summary>
/// <remarks>
/// Kurallar formda değil <see cref="DondurmaServisi.Denetle"/> içinde; form yalnız aynı kuralları önizleme
/// için çağırır ve Dondur'a basılınca <see cref="DondurmaServisi.Dondur"/> sonucunu gösterir.
/// </remarks>
public partial class DondurmaFormu : XtraForm
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");
    private readonly DondurmaServisi servis = new DondurmaServisi();
    private readonly DondurmaHakki hak;

    /// <summary>
    /// Servisin alan adı → hatanın gösterileceği denetim. Boş anahtarlı (üyeliğin geneline ait) hata özete yazılır.
    /// </summary>
    private readonly Dictionary<string, Control> alanDenetimleri;

    /// <param name="hak">Dondurulacak üyeliğin hak durumu (<see cref="DondurmaServisi.HakkiGetir"/>).</param>
    public DondurmaFormu(DondurmaHakki hak)
    {
        InitializeComponent();
        Pencere.Hazirla(this);
        uyeEtiketi.Appearance.Font = YaziBoyutu.Olcekle(uyeEtiketi.Appearance.Font);
        Tema.IkincilYaziyaBoya(hakEtiketi);
        this.hak = hak;

        alanDenetimleri = new Dictionary<string, Control>
        {
            [nameof(Dondurma.Baslangic)] = baslangicSecici,
            [nameof(Dondurma.GunSayisi)] = gunSecici,
        };

        nedenSecici.Properties.Items.AddRange(
            new[]
            {
                new Secenek<DondurmaNedeni>(DondurmaNedeni.Hastalik, "Hastalık"),
                new Secenek<DondurmaNedeni>(DondurmaNedeni.Sakatlik, "Sakatlık"),
                new Secenek<DondurmaNedeni>(DondurmaNedeni.Seyahat, "Seyahat"),
                new Secenek<DondurmaNedeni>(DondurmaNedeni.Diger, "Diğer"),
            }
        );
        nedenSecici.SelectedIndex = 0;

        DateTime bugun = DateTime.Today;
        baslangicSecici.Properties.MinValue = bugun;
        baslangicSecici.Properties.MaxValue = bugun.AddDays(DondurmaServisi.EnFazlaIleriGun);
        baslangicSecici.DateTime = bugun;
        if (hak.KalanGun > 0)
        {
            gunSecici.Properties.MaxValue = hak.KalanGun;
            gunSecici.Value = Math.Min(7, hak.KalanGun);
        }

        uyeEtiketi.Text = hak.UyeMetni;
        hakEtiketi.Text =
            $"{hak.PaketAdi} · bitiş {Tarih(hak.Bitis)}\n"
            + $"Dondurma hakkı {hak.ToplamGun} gün · kullanılan {hak.KullanilanGun} · kalan {hak.KalanGun}";
        OzetiGuncelle();
    }

    /// <summary>
    /// İlk gün ya da gün sayısı değişince yeni bitişi ya da kuralın verdiği hatayı alttaki özette gösterir.
    /// </summary>
    private void OzetiGuncelle()
    {
        DateTime bugun = DateTime.Today;
        DateTime baslangic = baslangicSecici.DateTime.Date;
        int gun = (int)gunSecici.Value;
        Dictionary<string, string> hatalar = DondurmaServisi.Denetle(hak, baslangic, gun, bugun);

        if (hatalar.TryGetValue("", out string? genel))
        {
            // Üyelik bütünüyle dondurulamıyorsa alanların bir anlamı yok.
            OzetiYaz(genel, hata: true);
            kaydetDugmesi.Enabled = false;
            return;
        }
        if (hatalar.Count > 0)
        {
            OzetiYaz(hatalar.Values.First(), hata: true);
            return;
        }

        DateTime sonGun = baslangic.AddDays(gun - 1);
        string durum =
            baslangic == bugun ? "üyelik hemen dondurulur" : "üyelik ilk gün açılışta dondurulur";
        OzetiYaz(
            $"Dondurma {Tarih(baslangic)} – {Tarih(sonGun)} · {durum}\n"
                + $"Yeni bitiş: {Tarih(hak.Bitis.AddDays(gun))} ({gun} gün uzar) · kalan hak {hak.KalanGun - gun} gün",
            hata: false
        );
    }

    /// <summary>
    /// Özet etiketine yazar; hata ise kırmızı, değilse ikincil yazı renginde.
    /// </summary>
    private void OzetiYaz(string metin, bool hata)
    {
        ozetEtiketi.Text = metin;
        ozetEtiketi.Appearance.ForeColor = hata
            ? DevExpress.LookAndFeel.DXSkinColors.ForeColors.Critical
            : Tema.IkincilYaziRengi;
    }

    private void Secim_Degisti(object? sender, EventArgs e)
    {
        hataGosterici.ClearErrors();
        OzetiGuncelle();
    }

    private void KaydetDugmesi_Click(object? sender, EventArgs e)
    {
        hataGosterici.ClearErrors();
        DondurmaNedeni neden = (nedenSecici.SelectedItem as Secenek<DondurmaNedeni>)?.Deger
            ?? DondurmaNedeni.Diger;

        Dictionary<string, string> hatalar = servis.Dondur(
            hak.UyelikId,
            baslangicSecici.DateTime.Date,
            (int)gunSecici.Value,
            neden,
            belgeKutusu.Checked,
            aciklamaKutusu.Text
        );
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
            {
                OzetiYaz(hata.Value, hata: true);
                continue;
            }
            hataGosterici.SetError(denetim, hata.Value);
            ilkHatali ??= denetim;
        }
        ilkHatali?.Focus();
    }

    private static string Tarih(DateTime tarih)
    {
        return tarih.ToString("dd.MM.yyyy", turkce);
    }
}
