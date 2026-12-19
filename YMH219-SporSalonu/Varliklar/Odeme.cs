using Microsoft.EntityFrameworkCore;

namespace YMH219_SporSalonu.Varliklar;

[Comment("Üyelik ödemeleri ve iadeler")]
public class Odeme
{
    [Comment("Kayıt numarası")]
    public int Id { get; set; }

    [Comment("Ödemenin yapıldığı üyelik")]
    public int UyelikId { get; set; }
    public Uyelik Uyelik { get; set; } = null!;

    [Comment("Tutar (TL)")]
    public decimal Tutar { get; set; }

    [Comment("Ödeme tarihi")]
    public DateTime Tarih { get; set; } = DateTime.Now;

    [Comment("Nakit, Kart ya da Havale")]
    public OdemeYontemi Yontem { get; set; }

    [Comment("Odeme ya da Iade")]
    public OdemeTuru Tur { get; set; } = OdemeTuru.Odeme;

    [Comment("Açıklama (ör. 2. taksit)")]
    public string? Aciklama { get; set; }
}
