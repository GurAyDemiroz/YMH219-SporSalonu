using System.Globalization;
using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Yeni vücut ölçümü penceresi: tarih, kilo ve boy zorunlu; yağ, kas ve çevre ölçüleri isteğe bağlı.
/// </summary>
/// <remarks>
/// Boy son ölçümden doldurulur, öbür kutularda son ölçümün değeri soluk ipucu olarak görünür.
/// Kilo ve boy yazıldıkça BMI ve önceki ölçüme göre değişim alttaki özette hesaplanır.
/// Aralık kuralları OlcumDogrulayici'da; form yalnız "sayı mı" diye bakar.
/// </remarks>
public partial class OlcumFormu : XtraForm
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");
    private readonly OlcumServisi servis = new OlcumServisi();
    private readonly int uyeId;
    private readonly VucutOlcumu? son;

    /// <summary>
    /// Servisin alan adı → hatanın gösterileceği kutu.
    /// </summary>
    private readonly Dictionary<string, BaseEdit> alanDenetimleri;

    /// <param name="uyeId">Ölçülen üye.</param>
    /// <param name="uyeMetni">Pencerenin üstünde görünecek ad ve numara.</param>
    public OlcumFormu(int uyeId, string uyeMetni)
    {
        InitializeComponent();
        Pencere.Hazirla(this);
        uyeEtiketi.Appearance.Font = YaziBoyutu.Olcekle(uyeEtiketi.Appearance.Font);
        Tema.IkincilYaziyaBoya(sonEtiketi);
        Tema.IkincilYaziyaBoya(ozetEtiketi);
        this.uyeId = uyeId;

        alanDenetimleri = new Dictionary<string, BaseEdit>
        {
            [nameof(VucutOlcumu.Tarih)] = tarihKutusu,
            [nameof(VucutOlcumu.KiloKg)] = kiloKutusu,
            [nameof(VucutOlcumu.BoyCm)] = boyKutusu,
            [nameof(VucutOlcumu.YagOrani)] = yagKutusu,
            [nameof(VucutOlcumu.KasKutlesiKg)] = kasKutusu,
            [nameof(VucutOlcumu.BelCm)] = belKutusu,
            [nameof(VucutOlcumu.KalcaCm)] = kalcaKutusu,
            [nameof(VucutOlcumu.GogusCm)] = gogusKutusu,
            [nameof(VucutOlcumu.KolCm)] = kolKutusu,
            [nameof(VucutOlcumu.Not)] = notKutusu,
        };

        DateTime bugun = DateTime.Today;
        tarihKutusu.Properties.MinValue = bugun.AddDays(-OlcumDogrulayici.EnFazlaGeriGun);
        tarihKutusu.Properties.MaxValue = bugun;
        tarihKutusu.DateTime = bugun;

        uyeEtiketi.Text = uyeMetni;
        son = servis.SonOlcum(uyeId);
        if (son == null)
            sonEtiketi.Text = "İlk ölçüm. Kilo ve boy zorunlu, öbür değerler isteğe bağlı.";
        else
        {
            sonEtiketi.Text =
                $"Son ölçüm {son.Tarih.ToString("dd.MM.yyyy", turkce)}: {Sayi(son.KiloKg)} kg, boy {Sayi(son.BoyCm)} cm. "
                + "Soluk yazılar son değerlerdir.";
            boyKutusu.Text = Sayi(son.BoyCm);
            Ipucu(kiloKutusu, son.KiloKg);
            Ipucu(yagKutusu, son.YagOrani);
            Ipucu(kasKutusu, son.KasKutlesiKg);
            Ipucu(belKutusu, son.BelCm);
            Ipucu(kalcaKutusu, son.KalcaCm);
            Ipucu(gogusKutusu, son.GogusCm);
            Ipucu(kolKutusu, son.KolCm);
        }
        OzetiGuncelle();
    }

    /// <summary>
    /// Boş kutuda son ölçümün değerini soluk ipucu olarak gösterir.
    /// </summary>
    private static void Ipucu(TextEdit kutu, double? deger)
    {
        if (deger != null)
            kutu.Properties.NullValuePrompt = Sayi(deger.Value);
    }

    /// <summary>
    /// Kutudaki yazıyı sayıya çevirir; virgül de nokta da kabul edilir.
    /// </summary>
    /// <returns>Kutu boşsa <c>(true, null)</c>; sayı değilse <c>(false, null)</c>.</returns>
    private static (bool Gecerli, double? Deger) Oku(TextEdit kutu)
    {
        string metin = kutu.Text.Trim().Replace('.', ',');
        if (metin.Length == 0)
            return (true, null);
        if (double.TryParse(metin, NumberStyles.Float, turkce, out double deger))
            return (true, Math.Round(deger, 1));
        return (false, null);
    }

    /// <summary>
    /// Kilo ve boy geçerliyse BMI'yi ve önceki ölçüme göre kilo değişimini özette gösterir.
    /// </summary>
    private void OzetiGuncelle()
    {
        (bool _, double? kilo) = Oku(kiloKutusu);
        (bool _, double? boy) = Oku(boyKutusu);
        if (kilo is not double k || boy is not double b || k <= 0 || b <= 0)
        {
            ozetEtiketi.Text = "Kilo ve boy yazılınca BMI burada hesaplanır.";
            return;
        }
        VucutOlcumu deneme = new VucutOlcumu { KiloKg = k, BoyCm = b };
        string degisim = "";
        if (son != null)
        {
            double fark = Math.Round(k - son.KiloKg, 1);
            degisim =
                fark == 0
                    ? " · kilo değişmedi"
                    : $" · önceki ölçüme göre {(fark > 0 ? "+" : "−")}{Sayi(Math.Abs(fark))} kg";
        }
        ozetEtiketi.Text = $"BMI {Sayi(deneme.Bmi)}{degisim}";
    }

    private void Deger_Degisti(object? sender, EventArgs e)
    {
        // Kullanıcı hatalı kutuyu düzeltmeye başlayınca o kutunun işareti kalkar; öbürleri Kaydet'e kadar kalır.
        if (sender is Control kutu)
            hataGosterici.SetError(kutu, "");
        OzetiGuncelle();
    }

    private void KaydetDugmesi_Click(object? sender, EventArgs e)
    {
        hataGosterici.ClearErrors();
        Dictionary<string, string> hatalar = new Dictionary<string, string>();
        double? Al(string alan, TextEdit kutu)
        {
            (bool gecerli, double? deger) = Oku(kutu);
            if (!gecerli)
                hatalar[alan] = "Sayı yazın, örneğin 78,5.";
            return deger;
        }

        VucutOlcumu olcum = new VucutOlcumu
        {
            UyeId = uyeId,
            Tarih = tarihKutusu.DateTime.Date,
            KiloKg = Al(nameof(VucutOlcumu.KiloKg), kiloKutusu) ?? 0,
            BoyCm = Al(nameof(VucutOlcumu.BoyCm), boyKutusu) ?? 0,
            YagOrani = Al(nameof(VucutOlcumu.YagOrani), yagKutusu),
            KasKutlesiKg = Al(nameof(VucutOlcumu.KasKutlesiKg), kasKutusu),
            BelCm = Al(nameof(VucutOlcumu.BelCm), belKutusu),
            KalcaCm = Al(nameof(VucutOlcumu.KalcaCm), kalcaKutusu),
            GogusCm = Al(nameof(VucutOlcumu.GogusCm), gogusKutusu),
            KolCm = Al(nameof(VucutOlcumu.KolCm), kolKutusu),
            Not = notKutusu.Text,
        };
        if (kiloKutusu.Text.Trim().Length == 0)
            hatalar[nameof(VucutOlcumu.KiloKg)] = "Kilo zorunlu.";
        if (boyKutusu.Text.Trim().Length == 0)
            hatalar[nameof(VucutOlcumu.BoyCm)] = "Boy zorunlu.";

        // Yazım hatası varsa kayda gidilmez; yine de öbür kutuların aralık hataları aynı anda gösterilir
        // (yazım hatası olan kutunun mesajı öne geçer). Hepsi sayıysa kuralları servis yeniden denetler.
        if (hatalar.Count > 0)
            foreach ((string alan, string mesaj) in OlcumDogrulayici.Dogrula(olcum, DateTime.Today))
                hatalar.TryAdd(alan, mesaj);
        else
            hatalar = servis.Ekle(olcum);
        if (hatalar.Count == 0)
        {
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        BaseEdit? ilkHatali = null;
        foreach (KeyValuePair<string, string> hata in hatalar)
        {
            if (!alanDenetimleri.TryGetValue(hata.Key, out BaseEdit? kutu))
                continue;
            hataGosterici.SetError(kutu, hata.Value);
            ilkHatali ??= kutu;
        }
        ilkHatali?.Focus();
    }

    private static string Sayi(double deger)
    {
        return deger.ToString("0.#", turkce);
    }
}
