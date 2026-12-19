using Microsoft.EntityFrameworkCore;

namespace YMH219_SporSalonu.Varliklar;

[Comment("Üyelerin vücut ölçümleri")]
public class VucutOlcumu
{
    [Comment("Kayıt numarası")]
    public int Id { get; set; }

    [Comment("Ölçülen üye")]
    public int UyeId { get; set; }
    public Uye Uye { get; set; } = null!;

    [Comment("Ölçümü yapan antrenör")]
    public int? OlcenAntrenorId { get; set; }
    public Antrenor? OlcenAntrenor { get; set; }

    [Comment("Ölçüm tarihi")]
    public DateTime Tarih { get; set; } = DateTime.Today;

    [Comment("Kilo (kg)")]
    public double KiloKg { get; set; }

    [Comment("Boy (cm)")]
    public double BoyCm { get; set; }

    [Comment("Vücut yağ oranı (%)")]
    public double? YagOrani { get; set; }

    [Comment("Kas kütlesi (kg)")]
    public double? KasKutlesiKg { get; set; }

    [Comment("Bel çevresi (cm)")]
    public double? BelCm { get; set; }

    [Comment("Kalça çevresi (cm)")]
    public double? KalcaCm { get; set; }

    [Comment("Göğüs çevresi (cm)")]
    public double? GogusCm { get; set; }

    [Comment("Kol çevresi (cm)")]
    public double? KolCm { get; set; }

    [Comment("Antrenörün notu")]
    public string? Not { get; set; }

    public double Bmi
    {
        get
        {
            if (BoyCm <= 0)
                return 0;
            double boyM = BoyCm / 100;
            return Math.Round(KiloKg / (boyM * boyM), 1);
        }
    }
}
