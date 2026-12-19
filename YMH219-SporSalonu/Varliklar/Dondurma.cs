using Microsoft.EntityFrameworkCore;

namespace YMH219_SporSalonu.Varliklar;

[Comment("Üyelik dondurmaları")]
public class Dondurma
{
    [Comment("Kayıt numarası")]
    public int Id { get; set; }

    [Comment("Dondurulan üyelik")]
    public int UyelikId { get; set; }
    public Uyelik Uyelik { get; set; } = null!;

    [Comment("Dondurmanın ilk günü")]
    public DateTime Baslangic { get; set; }

    [Comment("Dondurmanın son günü")]
    public DateTime Bitis { get; set; }

    [Comment("Hastalik, Sakatlik, Seyahat ya da Diger")]
    public DondurmaNedeni Neden { get; set; }

    [Comment("Rapor ya da belge getirildi mi")]
    public bool BelgeVar { get; set; }

    [Comment("Dondurma ücreti (TL); ücretsizse 0")]
    public decimal Ucret { get; set; }

    [Comment("Açıklama")]
    public string? Aciklama { get; set; }

    public int GunSayisi => (Bitis.Date - Baslangic.Date).Days + 1;
}
