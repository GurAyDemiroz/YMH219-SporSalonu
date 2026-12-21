namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Bir üyeliğin dondurma durumu: paketten gelen hak, kullanılan gün, açık dondurma ve sonraki üyelik.
/// </summary>
/// <remarks>
/// Dondurma penceresi bunu gösterir, <see cref="DondurmaServisi.Denetle"/> kuralları bunun üstünde çalışır.
/// </remarks>
public class DondurmaHakki
{
    public int UyelikId { get; set; }

    /// <summary>
    /// Üyenin adı ve numarası, örneğin "Ali Yıldırım · SS-0197".
    /// </summary>
    public string UyeMetni { get; set; } = "";

    public string PaketAdi { get; set; } = "";

    /// <summary>
    /// Üyelik bitmiş ya da iptal edilmişse <see langword="false"/>.
    /// </summary>
    public bool Suruyor { get; set; }

    public DateTime Baslangic { get; set; }

    /// <summary>
    /// Üyeliğin şimdiki bitişi (önceki dondurmalarla uzamış hâli).
    /// </summary>
    public DateTime Bitis { get; set; }

    /// <summary>
    /// Paketin verdiği toplam dondurma hakkı (gün).
    /// </summary>
    public int ToplamGun { get; set; }

    /// <summary>
    /// Bu üyelikte daha önce dondurulan günlerin toplamı (süren ve gelecekteki dondurma dahil).
    /// </summary>
    public int KullanilanGun { get; set; }

    public int KalanGun => Math.Max(0, ToplamGun - KullanilanGun);

    /// <summary>
    /// Henüz bitmemiş (süren ya da ileride başlayacak) dondurmanın kaydı; yoksa <see langword="null"/>.
    /// </summary>
    public int? AcikDondurmaId { get; set; }
    public DateTime? AcikBaslangic { get; set; }
    public DateTime? AcikBitis { get; set; }

    /// <summary>
    /// Aynı üyenin bu üyelikten sonra başlayan (iptal edilmemiş) üyeliğinin başlangıcı. Dondurma bitişi
    /// uzatırken bu tarihe taşamaz; yoksa <see langword="null"/>.
    /// </summary>
    public DateTime? SonrakiBaslangic { get; set; }
}
