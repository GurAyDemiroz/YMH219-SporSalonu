using System.Globalization;
using System.Net;
using System.Text;
using DevExpress.Utils.Html;
using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Program açılırken gelen giriş ekranı: kişi kartını seç, 6 haneli PIN'i gir.
/// </summary>
/// <remarks>
/// PIN'i boş kullanıcı (ilk giriş) PIN'ini iki kez girerek belirler. PIN tuş takımına tıklanarak ya da
/// klavyeden (rakamlar, Backspace, Enter; oklar kart değiştirir, Esc kapatır) girilir. Başarılı girişte
/// kullanıcı <see cref="Oturum.Kullanici"/>'ya yazılır ve pencere DialogResult.OK ile kapanır.
/// </remarks>
public class GirisFormu : XtraForm
{
    /// <summary>PIN panelinin hangi işi yaptığı.</summary>
    private enum Asama
    {
        Giris,
        Belirle,
        Tekrar,
    }

    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    private readonly HtmlContentControl icerik = new HtmlContentControl();
    private readonly System.Windows.Forms.Timer beklemeSayaci = new System.Windows.Forms.Timer();

    private List<Kullanici> kullanicilar = new List<Kullanici>();
    private Kullanici? secili;
    private Asama asama;
    private string girilen = "";
    private string ilkPin = "";
    private string mesaj = "";
    private bool mesajHata;

    public GirisFormu()
    {
        Text = "Spor Salonu Yönetim Sistemi";
        // Form AutoScale kullanmıyor; HTML içerik DPI ile büyüdüğü için pencere de aynı oranda büyür (%125'te kartlar kesiliyordu).
        // Şablonun px'leri otomatik yazı boyutuyla büyüdüğü için (büyük ekranda) pencere de o oranla büyür.
        ClientSize = new Size(
            LogicalToDeviceUnits(YaziBoyutu.Olcekle(980)),
            LogicalToDeviceUnits(YaziBoyutu.Olcekle(620))
        );
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        KeyPreview = true;
        Logo.SimgeyiKoy(this);

        icerik.Dock = DockStyle.Fill;
        icerik.HtmlImages = Logo.Resimler;
        icerik.ElementMouseClick += Icerik_ElementMouseClick;
        Controls.Add(icerik);

        beklemeSayaci.Interval = 1000;
        beklemeSayaci.Tick += (s, e) => BeklemeyiGoster();
        KeyDown += GirisFormu_KeyDown;

        kullanicilar = KullaniciServisi.Aktifler();
        KisiSec(kullanicilar.FirstOrDefault());
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            beklemeSayaci.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>
    /// Kartı seçer, girilen PIN'i temizler ve panelin aşamasını kullanıcının PIN'i olup olmamasına göre kurar.
    /// </summary>
    private void KisiSec(Kullanici? kullanici)
    {
        secili = kullanici;
        girilen = "";
        ilkPin = "";
        mesaj = "";
        mesajHata = false;
        asama = secili != null && !secili.PinVar ? Asama.Belirle : Asama.Giris;
        BeklemeyiGoster();
    }

    /// <summary>
    /// Seçili kullanıcı bekletiliyorsa kalan süreyi her saniye yazar; süre bitince mesajı siler.
    /// </summary>
    private void BeklemeyiGoster()
    {
        int kalan = secili == null ? 0 : KullaniciServisi.KalanBekleme(secili);
        if (kalan > 0)
        {
            mesaj = $"Çok fazla yanlış deneme. {kalan} sn bekleyin.";
            mesajHata = true;
            beklemeSayaci.Start();
        }
        else if (beklemeSayaci.Enabled)
        {
            beklemeSayaci.Stop();
            mesaj = "";
            mesajHata = false;
        }
        Ciz();
    }

    private void RakamEkle(char rakam)
    {
        if (secili == null || girilen.Length >= PinKoruyucu.HANE)
            return;
        if (KullaniciServisi.KalanBekleme(secili) > 0)
            return;
        // Yeni PIN'e başlanınca önceki uyarı silinir.
        if (girilen.Length == 0)
        {
            mesaj = "";
            mesajHata = false;
        }
        girilen += rakam;
        Ciz();
    }

    private void Sil()
    {
        if (girilen.Length == 0)
            return;
        girilen = girilen.Substring(0, girilen.Length - 1);
        Ciz();
    }

    /// <summary>
    /// Gir tuşu: aşamaya göre PIN'i dener, ilk PIN'i alır ya da iki PIN'i karşılaştırıp kaydeder.
    /// </summary>
    private void Gir()
    {
        if (secili == null || KullaniciServisi.KalanBekleme(secili) > 0)
            return;
        if (girilen.Length < PinKoruyucu.HANE)
        {
            Goster($"PIN {PinKoruyucu.HANE} haneli olmalı.", true);
            return;
        }

        string pin = girilen;
        girilen = "";
        switch (asama)
        {
            case Asama.Giris:
                PinSonucu sonuc = KullaniciServisi.PinDene(secili.Id, pin);
                if (sonuc.Basarili)
                {
                    Tamamla();
                    return;
                }
                YenidenOku();
                mesaj = sonuc.Mesaj;
                mesajHata = true;
                BeklemeyiGoster();
                break;

            case Asama.Belirle:
                ilkPin = pin;
                asama = Asama.Tekrar;
                Goster("", false);
                break;

            case Asama.Tekrar:
                if (pin != ilkPin)
                {
                    ilkPin = "";
                    asama = Asama.Belirle;
                    Goster("İki PIN aynı değil, baştan girin.", true);
                    return;
                }
                PinSonucu kayit = KullaniciServisi.PinBelirle(secili.Id, pin);
                if (kayit.Basarili)
                    Tamamla();
                else
                    Goster(kayit.Mesaj, true);
                break;
        }
    }

    /// <summary>Yanlış sayacı ve bekletme veritabanında değiştiği için seçili kullanıcıyı yeniden okur.</summary>
    private void YenidenOku()
    {
        int id = secili!.Id;
        kullanicilar = KullaniciServisi.Aktifler();
        secili = kullanicilar.FirstOrDefault(k => k.Id == id);
    }

    private void Tamamla()
    {
        beklemeSayaci.Stop();
        Oturum.Kullanici = KullaniciServisi.Aktifler().First(k => k.Id == secili!.Id);
        DialogResult = DialogResult.OK;
        Close();
    }

    private void Goster(string yazi, bool hata)
    {
        mesaj = yazi;
        mesajHata = hata;
        Ciz();
    }

    /// <summary>
    /// Sol ve sağ ok tuşlarıyla kart değiştirir.
    /// </summary>
    /// <remarks>
    /// Ok tuşları WinForms'ta odak gezinmesine gider ve KeyPreview açık olsa da KeyDown'a hiç ulaşmaz
    /// (VM'de görüldü); bu yüzden tuş işlenmeden önce burada yakalanır.
    /// </remarks>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Left || keyData == Keys.Right)
        {
            KartKaydir(keyData == Keys.Right ? 1 : -1);
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    /// <summary>
    /// Şablonu o anki kartlar, noktalar ve yazılarla yeniden kurar.
    /// </summary>
    private void Ciz()
    {
        (string baslik, string yazi) = asama switch
        {
            Asama.Belirle => (
                "PIN belirleyin",
                $"İlk giriş: {PinKoruyucu.HANE} haneli bir PIN seçin"
            ),
            Asama.Tekrar => ("Tekrar girin", "Aynı PIN'i bir kez daha girin"),
            _ => (
                "PIN",
                secili == null ? "Kullanıcı yok" : Ilk(secili.AdSoyad) + ", PIN'inizi girin"
            ),
        };
        icerik.HtmlTemplate.Template = Sablon
            .Oku("Giris.html")
            .Replace("KARTLAR", Kartlar())
            .Replace("NOKTALAR", Noktalar())
            .Replace("PIN_BASLIK", baslik)
            .Replace("PIN_YAZI", Html(yazi))
            .Replace("MESAJ_SINIFI", mesajHata ? "mesaj-hata" : "mesaj")
            .Replace("MESAJ", Html(mesaj))
            .Replace("TARIH", DateTime.Today.ToString("d MMMM yyyy, dddd", turkce));
        Sablon.StilYukle(icerik.HtmlTemplate, "Giris");
    }

    private string Kartlar()
    {
        StringBuilder html = new StringBuilder();
        foreach (Kullanici k in kullanicilar)
        {
            bool s = k.Id == secili?.Id;
            html.Append($"<div id=\"kisi-{k.Id}\" class=\"{(s ? "kart-secili" : "kart")}\">")
                .Append(
                    $"<div class=\"{(s ? "av-secili" : "av")}\">{Html(BasHarfler(k.AdSoyad))}</div>"
                )
                .Append("<div>")
                .Append($"<div class=\"kart-ad\">{Html(k.AdSoyad)}</div>")
                .Append($"<div class=\"{(s ? "kart-rol-secili" : "kart-rol")}\">{k.RolAdi}</div>")
                .Append("</div></div>");
        }
        return html.ToString();
    }

    private string Noktalar()
    {
        StringBuilder html = new StringBuilder();
        for (int i = 0; i < PinKoruyucu.HANE; i++)
            html.Append(
                $"<div class=\"{(i < girilen.Length ? "nokta-dolu" : "nokta-bos")}\"></div>"
            );
        return html.ToString();
    }

    private static string BasHarfler(string adSoyad)
    {
        string[] parcalar = adSoyad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parcalar.Length == 0)
            return "?";
        string harfler = parcalar[0].Substring(0, 1);
        if (parcalar.Length > 1)
            harfler += parcalar[^1].Substring(0, 1);
        return harfler.ToUpper(turkce);
    }

    private static string Ilk(string adSoyad)
    {
        return adSoyad.Split(' ')[0];
    }

    private static string Html(string yazi)
    {
        return WebUtility.HtmlEncode(yazi);
    }

    private void Icerik_ElementMouseClick(object? sender, DxHtmlElementMouseEventArgs e)
    {
        // Tıklama kartın içindeki yazıya gelebilir; id'si olan ilk üst öğe aranır.
        DxHtmlElement? oge = e.Element;
        while (oge != null && string.IsNullOrEmpty(oge.Id))
            oge = oge.ParentElement;
        string id = oge?.Id ?? "";

        if (id.StartsWith("kisi-") && int.TryParse(id.Substring("kisi-".Length), out int kisiId))
            KisiSec(kullanicilar.FirstOrDefault(k => k.Id == kisiId));
        else if (id == "tus-sil")
            Sil();
        else if (id == "tus-gir")
            Gir();
        else if (id.StartsWith("tus-") && id.Length == 5)
            RakamEkle(id[4]);
    }

    private void GirisFormu_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
            RakamEkle((char)('0' + (e.KeyCode - Keys.D0)));
        else if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
            RakamEkle((char)('0' + (e.KeyCode - Keys.NumPad0)));
        else if (e.KeyCode == Keys.Back)
            Sil();
        else if (e.KeyCode == Keys.Enter)
            Gir();
        else if (e.KeyCode == Keys.Escape)
            Close();
        else
            return;
        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    private void KartKaydir(int yon)
    {
        if (kullanicilar.Count == 0)
            return;
        int sira = secili == null ? 0 : kullanicilar.FindIndex(k => k.Id == secili.Id);
        sira = (sira + yon + kullanicilar.Count) % kullanicilar.Count;
        KisiSec(kullanicilar[sira]);
    }
}
