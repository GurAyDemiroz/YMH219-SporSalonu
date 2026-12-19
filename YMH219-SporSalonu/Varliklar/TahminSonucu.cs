using Microsoft.EntityFrameworkCore;

namespace YMH219_SporSalonu.Varliklar;

/// <summary>
/// ML.NET modelinin bir üyelik için verdiği "yenilenmeyecek" tahmini.
/// </summary>
[Comment("ML.NET modelinin yenilememe tahminleri")]
public class TahminSonucu
{
    [Comment("Kayıt numarası")]
    public int Id { get; set; }

    [Comment("Tahminin yapıldığı üye")]
    public int UyeId { get; set; }
    public Uye Uye { get; set; } = null!;

    [Comment("Tahminin yapıldığı üyelik")]
    public int UyelikId { get; set; }
    public Uyelik Uyelik { get; set; } = null!;

    [Comment("Tahmin anı")]
    public DateTime Tarih { get; set; } = DateTime.Now;

    [Comment("Üyeliğin yenilenmeme olasılığı (0–1)")]
    public float Olasilik { get; set; }

    [Comment("Dusuk, Orta ya da Yuksek")]
    public RiskSinifi RiskSinifi { get; set; }

    [Comment("Tahmini yapan modelin sürümü")]
    public string ModelSurumu { get; set; } = "";
}
