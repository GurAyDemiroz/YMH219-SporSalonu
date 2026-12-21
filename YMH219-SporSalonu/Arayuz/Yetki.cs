using System.Text.RegularExpressions;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// Oturumdaki kullanıcının rolüne göre hangi ekranı açıp hangi işlemi yapabileceğini söyler.
/// </summary>
/// <remarks>
/// Yönetici her şeyi yapar. Resepsiyon üye, üyelik, ödeme ve turnike işlerini yapar, paketleri yalnız görür.
/// Antrenör yalnız kendine bağlı üyeleri görür. Ayarlar (renk, tema) herkese açıktır.
/// Denetim iki yerde yapılır: menüde yetkisiz satır hiç görünmez, servisler de kayıttan önce yetkiyi sorar;
/// böylece bir ekran yanlışlıkla açılsa bile veri değişmez.
/// </remarks>
public static class Yetki
{
    /// <summary>
    /// Rol → açabileceği modüllerin id'leri (AnaForm'daki menü anahtarları).
    /// </summary>
    private static readonly Dictionary<KullaniciRolu, string[]> moduller = new Dictionary<
        KullaniciRolu,
        string[]
    >
    {
        [KullaniciRolu.Yonetici] =
        [
            "pano",
            "uyeler",
            "paketler",
            "uyelikler",
            "odemeler",
            "turnike",
            "programlar",
            "olcumler",
            "personel",
            "ayarlar",
        ],
        [KullaniciRolu.Resepsiyon] =
        [
            "pano",
            "uyeler",
            "paketler",
            "uyelikler",
            "odemeler",
            "turnike",
            "ayarlar",
        ],
        [KullaniciRolu.Antrenor] = ["pano", "uyeler", "programlar", "olcumler", "ayarlar"],
    };

    /// <summary>
    /// Oturumdaki kullanıcının rolü; giriş yapılmadıysa <see langword="null"/> (hiçbir yetki yok).
    /// </summary>
    private static KullaniciRolu? Rol => Oturum.Kullanici?.Rol;

    /// <summary>
    /// Paket ekleme, düzenleme, satıştan kaldırma (fiyat değiştirme): yalnız Yönetici.
    /// </summary>
    public static bool PaketDuzenleyebilir => Rol == KullaniciRolu.Yonetici;

    /// <summary>
    /// Üye kaydı, üyelik satışı, ödeme ve turnike: Yönetici ve Resepsiyon.
    /// </summary>
    public static bool UyeIsleri => Rol is KullaniciRolu.Yonetici or KullaniciRolu.Resepsiyon;

    /// <summary>
    /// Panodaki aylık gelir grafiği: yalnız Yönetici. Resepsiyon tahsilat yaptığı için açık borcu görür,
    /// salonun toplam gelirini görmez.
    /// </summary>
    public static bool GelirGorebilir => Rol == KullaniciRolu.Yonetici;

    /// <summary>
    /// Antrenman programı hazırlama ve onaylama: Yönetici ve Antrenör (antrenör yalnız kendi üyelerine).
    /// </summary>
    public static bool ProgramIsleri => Rol is KullaniciRolu.Yonetici or KullaniciRolu.Antrenor;

    /// <summary>
    /// Vücut ölçümü görme ve ekleme: Yönetici ve Antrenör (antrenör yalnız kendi üyelerine). Ölçümü antrenör yapar;
    /// resepsiyon görmez.
    /// </summary>
    public static bool OlcumIsleri => Rol is KullaniciRolu.Yonetici or KullaniciRolu.Antrenor;

    /// <summary>
    /// Personel ekranı (kullanıcı ekleme, rol ve PIN verme): yalnız Yönetici.
    /// </summary>
    public static bool PersonelYonetebilir => Rol == KullaniciRolu.Yonetici;

    /// <summary>
    /// Üye listesinin süzgeci: antrenör yalnız kendine bağlı üyeleri görür.
    /// </summary>
    /// <returns>
    /// Antrenörse bağlı olduğu Antrenor kaydının id'si (bağlı kayıt yoksa 0: hiçbir üye görünmez);
    /// öbür rollerde <see langword="null"/> (süzgeç yok).
    /// </returns>
    public static int? AntrenorSuzgeci =>
        Rol == KullaniciRolu.Antrenor ? Oturum.Kullanici!.AntrenorId ?? 0 : null;

    /// <summary>
    /// Oturumdaki kullanıcı bu modülü açabilir mi?
    /// </summary>
    /// <param name="modulId">Menü öğesinin id'si, örneğin paketler.</param>
    public static bool ModulAcabilir(string modulId)
    {
        return Rol is KullaniciRolu rol && moduller[rol].Contains(modulId);
    }

    /// <summary>
    /// İzin yoksa işlemi durdurur. Servislerde veri değiştiren metotların başında çağrılır.
    /// </summary>
    /// <param name="izin">Yetki özelliklerinden biri, örneğin <see cref="PaketDuzenleyebilir"/>.</param>
    /// <param name="islem">Hata mesajında görünecek işlem adı.</param>
    /// <exception cref="UnauthorizedAccessException">Kullanıcının bu işleme yetkisi yoksa.</exception>
    public static void Denetle(bool izin, string islem)
    {
        if (!izin)
            throw new UnauthorizedAccessException($"{islem} için yetkiniz yok.");
    }

    /// <summary>
    /// Menü şablonundan kullanıcının açamayacağı modüllerin satırlarını çıkarır.
    /// </summary>
    /// <param name="html">AnaMenu.html'in metni.</param>
    /// <returns>Yalnız yetkili satırları kalan şablon.</returns>
    public static string MenuyuSuz(string html)
    {
        foreach (string id in moduller[KullaniciRolu.Yonetici].Where(id => !ModulAcabilir(id)))
            html = OgeyiCikar(html, $"<div id=\"{id}\" class=\"oge\">");
        return html;
    }

    /// <summary>
    /// Şablondan, açılış etiketi verilen öğeyi içindekilerle birlikte siler.
    /// </summary>
    /// <remarks>
    /// Satır gizlemek yerine şablondan çıkarılır: gizli öğe yine de yer kaplayabilir ve stil yenilenince
    /// koddan verilen özellikler sıfırlanıyor. Yalnız içi düz alt öğelerden oluşan öğelerde çalışır
    /// (menü satırı, kart düğmeleri kutusu).
    /// </remarks>
    /// <param name="html">Şablon metni.</param>
    /// <param name="acilisEtiketi">Silinecek öğenin açılış etiketi, şablondaki yazımıyla aynı.</param>
    public static string OgeyiCikar(string html, string acilisEtiketi)
    {
        string kalip = Regex.Escape(acilisEtiketi) + @"(\s*<div[^>]*>[^<]*</div>)*\s*</div>";
        return Regex.Replace(html, kalip, "");
    }
}
