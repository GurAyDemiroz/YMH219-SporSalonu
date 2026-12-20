using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Henüz yazılmamış ekranların yerinde duran geçici modül.
/// </summary>
public class HazirlaniyorModulu : ModulTemeli
{
    private readonly string baslik;

    /// <param name="baslik">Hazırlanan ekranın adı.</param>
    public HazirlaniyorModulu(string baslik)
    {
        this.baslik = baslik;
        HtmlContentControl icerik = new HtmlContentControl();
        icerik.Dock = DockStyle.Fill;
        Sablon.Yukle(icerik.HtmlTemplate, "Hazirlaniyor");
        icerik.DataContext = this;
        Controls.Add(icerik);
    }

    public override string Baslik => baslik;

    public override string Aciklama => "Bu ekran hazırlanıyor";
}
