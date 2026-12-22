using System.Net;
using System.Text;
using DevExpress.Utils.Html;
using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Ayarlar ekranı: dokuz vurgu rengi, açık/koyu tema, yazı boyutu ve (program hazırlayabilen rollerde) yapay zekâ kaynağı.
/// Renk, tema ve yazı boyutu hemen uygulanır ve kalıcı saklanır.
/// </summary>
/// <remarks>
/// Herkes açabilir; yapay zekâ bölümü yalnız <see cref="Yetki.ProgramIsleri"/> olan rollerde görünür. Karolar <see cref="Vurgu.Renkler"/> listesinden üretilip şablondaki
/// KAROLAR yazısının yerine konur; seçim değişince şablon yeniden yüklenir (turnike sonuç kartındaki yol).
/// </remarks>
public class AyarlarModulu : ModulTemeli
{
    private readonly HtmlContentControl icerik = new HtmlContentControl();

    public AyarlarModulu()
    {
        icerik.Dock = DockStyle.Fill;
        icerik.ElementMouseClick += Icerik_ElementMouseClick;
        Controls.Add(icerik);
        Ciz();
    }

    public override string Baslik => "Ayarlar";

    public override string Aciklama =>
        Yetki.ProgramIsleri
            ? "Vurgu rengi, tema, yazı boyutu ve yapay zekâ"
            : "Vurgu rengi, tema ve yazı boyutu";

    public override void Yenile()
    {
        Ciz();
    }

    /// <summary>
    /// Şablonu seçili renk ve temayla yeniden kurar.
    /// </summary>
    private void Ciz()
    {
        icerik.HtmlTemplate.Template = Sablon
            .Oku("Ayarlar.html")
            .Replace("KAROLAR", Karolar())
            .Replace("TEMA_ACIK", Tema.Koyu ? "tema-karti" : "tema-karti-secili")
            .Replace("TEMA_KOYU", Tema.Koyu ? "tema-karti-secili" : "tema-karti")
            .Replace("BOYUTLAR", Boyutlar())
            .Replace("YAPAY_ZEKA", Yetki.ProgramIsleri ? YapayZekaBolumu() : "");
        Sablon.StilYukle(icerik.HtmlTemplate, "Ayarlar");
    }

    /// <summary>
    /// Dokuz renk karosunun HTML'ini üretir; seçili karonun içinde onay işareti (Segoe MDL2 E73E) olur.
    /// </summary>
    private static string Karolar()
    {
        StringBuilder html = new StringBuilder();
        foreach (VurguRengi renk in Vurgu.Renkler)
        {
            bool secili = renk.Kod == Vurgu.Secili.Kod;
            string sinif = (secili ? "karo-renk-secili" : "karo-renk") + " renk-" + renk.Kod;
            html.Append($"<div id=\"renk-{renk.Kod}\" class=\"karo\">")
                .Append($"<div class=\"{sinif}\">{(secili ? "\uE73E" : "")}</div>")
                .Append($"<div class=\"karo-ad\">{renk.Ad}</div>")
                .Append("</div>");
        }
        return html.ToString();
    }

    /// <summary>
    /// Yazı boyutu seçeneklerinin HTML'i: önce Otomatik (bu ekranda hangi yüzdeye denk geldiği yazılı), sonra
    /// her biri kendi boyutunda bir "Aa" ve yüzdesi; seçili olan çerçeveli.
    /// </summary>
    private static string Boyutlar()
    {
        StringBuilder html = new StringBuilder();
        html.Append(
                $"<div id=\"yazi-oto\" class=\"{(YaziBoyutu.OtomatikMi ? "boyut-secili" : "boyut")}\">"
            )
            .Append($"<div class=\"boyut-ornek ornek-oto\">%{YaziBoyutu.EkranYuzdesi}</div>")
            .Append("<div class=\"boyut-ad\">Otomatik</div>")
            .Append("</div>");
        foreach (int yuzde in YaziBoyutu.Secenekler())
        {
            string sinif =
                !YaziBoyutu.OtomatikMi && yuzde == YaziBoyutu.Yuzde ? "boyut-secili" : "boyut";
            html.Append($"<div id=\"yazi-{yuzde}\" class=\"{sinif}\">")
                .Append($"<div class=\"boyut-ornek ornek-{yuzde}\">Aa</div>")
                .Append($"<div class=\"boyut-ad\">%{yuzde}</div>")
                .Append("</div>");
        }
        return html.ToString();
    }

    /// <summary>
    /// Yapay zekâ bölümünün HTML'i: seçili kaynak, ne gönderildiği ve "Değiştir" düğmesi.
    /// </summary>
    private static string YapayZekaBolumu()
    {
        YapayZekaAyari ayar = YapayZekaAyari.Oku();
        string yazi =
            ayar.Kaynak == MetinKaynagi.Api
                ? "İstem internetteki sağlayıcıya gider; üyenin adı, telefonu ve sağlık notu gönderilmez. "
                    + (
                        AnahtarKasasi.VarMi
                            ? "Anahtar bu Windows kullanıcısına şifreli saklı."
                            : "Anahtar girilmemiş."
                    )
                : "Model bu bilgisayarda çalışır, internet gerekmez. İsterseniz kendi API anahtarınızla bulut modeline geçebilirsiniz.";
        return "<div class=\"bolum\">"
            + "<div class=\"bolum-baslik\">Yapay zekâ</div>"
            + "<div class=\"soluk bolum-yazi\">Antrenman programını hangi modelin yazacağı.</div>"
            + "<div class=\"yz-satir\"><div class=\"yz-bilgi\">"
            + $"<div class=\"yz-kaynak\">{WebUtility.HtmlEncode(MetinUreticiSecici.Tanim(ayar))}</div>"
            + $"<div class=\"soluk yz-yazi\">{WebUtility.HtmlEncode(yazi)}</div>"
            + "</div><div id=\"yz-degistir\" class=\"dugme\">Değiştir</div></div>"
            + "</div>";
    }

    private void Icerik_ElementMouseClick(object? sender, DxHtmlElementMouseEventArgs e)
    {
        // Tıklama karonun içindeki kareye ya da yazıya gelebilir; id'si olan ilk üst öğe aranır.
        DxHtmlElement? oge = e.Element;
        while (oge != null && string.IsNullOrEmpty(oge.Id))
            oge = oge.ParentElement;
        string id = oge?.Id ?? "";

        if (id.StartsWith("renk-"))
            Vurgu.Uygula(id.Substring("renk-".Length));
        else if (id == "tema-acik" || id == "tema-koyu")
            Tema.Uygula(id == "tema-koyu");
        else if (id == "yazi-oto")
        {
            // Seçerken ekran yeniden ölçülür: pencere ölçümden sonra başka ekrana geçmiş olabilir.
            YaziBoyutu.EkraniOlc(Ekran.MantiksalAlan(Screen.FromControl(this)));
            YaziBoyutu.OtomatikSec();
        }
        else if (id.StartsWith("yazi-") && int.TryParse(id.AsSpan("yazi-".Length), out int yuzde))
            YaziBoyutu.Uygula(yuzde);
        else if (id == "yz-degistir")
        {
            using YapayZekaFormu form = new YapayZekaFormu();
            form.ShowDialog(FindForm());
            // Vazgeç'le kapansa da anahtar silinmiş olabilir; bölüm her durumda yeniden çizilir.
            Ciz();
            return;
        }
        else
            return;

        Tercihler.Kaydet();
        Ciz();
    }
}
