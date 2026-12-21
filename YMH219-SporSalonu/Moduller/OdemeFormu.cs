using System.Globalization;
using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Ödeme alma penceresi: borcu olan üyelik seçilir, tutar (varsayılan kalan borcun tamamı), yöntem ve açıklama girilir.
/// </summary>
/// <remarks>
/// Kaydet'e basılınca OdemeServisi.OdemeAl çağrılır. Hata dönerse pencere kapanmaz,
/// hatalı alanların yanında kırmızı simge ve açıklama görünür.
/// </remarks>
public partial class OdemeFormu : XtraForm
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");
    private readonly OdemeServisi servis = new OdemeServisi();

    /// <summary>
    /// Doğrulayıcının alan adı → hatanın gösterileceği denetim.
    /// </summary>
    private readonly Dictionary<string, Control> alanDenetimleri;

    public OdemeFormu()
    {
        InitializeComponent();
        Pencere.Hazirla(this);
        Tema.IkincilYaziyaBoya(kalanEtiketi);

        alanDenetimleri = new Dictionary<string, Control>
        {
            [nameof(Odeme.UyelikId)] = uyelikSecici,
            [nameof(Odeme.Tutar)] = tutarSecici,
            [nameof(Odeme.Aciklama)] = aciklamaKutusu,
        };

        SecenekleriDoldur();
        KalaniGuncelle();
    }

    /// <summary>
    /// Kaydedilen ödemenin Id'si; pencere OK ile kapandıktan sonra makbuz için.
    /// </summary>
    public int OdemeId { get; private set; }

    /// <summary>
    /// Borçlu üyelikleri ve ödeme yöntemlerini açılır listelere doldurur.
    /// </summary>
    private void SecenekleriDoldur()
    {
        foreach (BorcluUyelik uyelik in servis.BorcluUyelikler())
            uyelikSecici.Properties.Items.Add(uyelik);

        yontemSecici.Properties.Items.AddRange(
            new object[]
            {
                new Secenek<OdemeYontemi>(OdemeYontemi.Kart, "Kart"),
                new Secenek<OdemeYontemi>(OdemeYontemi.Nakit, "Nakit"),
                new Secenek<OdemeYontemi>(OdemeYontemi.Havale, "Havale"),
            }
        );
        yontemSecici.SelectedIndex = 0;
    }

    /// <summary>
    /// Üyelik seçilince tutarı kalan borca getirir.
    /// </summary>
    private void UyelikSecici_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (uyelikSecici.SelectedItem is BorcluUyelik secili)
        {
            tutarSecici.Properties.MaxValue = secili.Kalan;
            tutarSecici.Value = secili.Kalan;
        }
        KalaniGuncelle();
    }

    private void TutarSecici_EditValueChanged(object? sender, EventArgs e)
    {
        KalaniGuncelle();
    }

    /// <summary>
    /// Alttaki yazıda kalan borcu ve bu ödemeden sonra kalacak tutarı gösterir.
    /// </summary>
    private void KalaniGuncelle()
    {
        if (uyelikSecici.SelectedItem is not BorcluUyelik secili)
        {
            kalanEtiketi.Text = "Üyelik seçilince kalan borç burada görünür.";
            return;
        }
        decimal sonra = Math.Max(0, secili.Kalan - tutarSecici.Value);
        kalanEtiketi.Text =
            $"Kalan borç: {secili.Kalan.ToString("N0", turkce)} ₺ · "
            + $"bu ödemeden sonra: {sonra.ToString("N0", turkce)} ₺";
    }

    private void KaydetDugmesi_Click(object? sender, EventArgs e)
    {
        hataGosterici.ClearErrors();
        Odeme odeme = new Odeme
        {
            UyelikId = (uyelikSecici.SelectedItem as BorcluUyelik)?.UyelikId ?? 0,
            Tutar = tutarSecici.Value,
            Yontem = (yontemSecici.SelectedItem as Secenek<OdemeYontemi>)?.Deger
                ?? OdemeYontemi.Kart,
            Aciklama = aciklamaKutusu.Text,
        };

        Dictionary<string, string> hatalar = servis.OdemeAl(odeme);
        if (hatalar.Count == 0)
        {
            OdemeId = odeme.Id;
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
