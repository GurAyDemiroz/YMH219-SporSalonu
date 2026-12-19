using Microsoft.EntityFrameworkCore;

namespace YMH219_SporSalonu.Varliklar;

[Comment("Salonun antrenörleri")]
public class Antrenor : Kisi
{
    [Comment("Uzmanlık alanı (ör. fitness, pilates)")]
    public string? Uzmanlik { get; set; }

    [Comment("Özel ders saat ücreti (TL)")]
    public decimal SaatUcreti { get; set; }

    public List<Uye> Uyeler { get; set; } = new List<Uye>();

    public override string Rol => "Antrenör";
}
