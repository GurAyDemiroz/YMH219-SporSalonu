using System.Text;
using DevExpress.Utils.Html;
using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Ayarlar ekranı: dokuz vurgu rengi ve açık/koyu tema. Seçim hemen uygulanır ve kalıcı saklanır.
/// </summary>
/// <remarks>
/// Herkes açabilir (rol kısıtı yok). Karolar <see cref="Vurgu.Renkler"/> listesinden üretilip şablondaki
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

    public override string Aciklama => "Vurgu rengi ve tema";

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
            .Replace("TEMA_KOYU", Tema.Koyu ? "tema-karti-secili" : "tema-karti");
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
        else
            return;

        Tercihler.Kaydet();
        Ciz();
    }
}
