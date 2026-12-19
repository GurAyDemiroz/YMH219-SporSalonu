using Microsoft.EntityFrameworkCore;

namespace YMH219_SporSalonu.Varliklar;

[Comment("Antrenman programlarının egzersiz satırları")]
public class ProgramSatiri
{
    [Comment("Kayıt numarası")]
    public int Id { get; set; }

    [Comment("Satırın ait olduğu program")]
    public int AntrenmanProgramiId { get; set; }
    public AntrenmanProgrami AntrenmanProgrami { get; set; } = null!;

    [Comment("Programın kaçıncı günü")]
    public int Gun { get; set; }

    [Comment("Gün içindeki sıra")]
    public int Sira { get; set; }

    [Comment("Egzersiz adı")]
    public string Egzersiz { get; set; } = "";

    [Comment("Set sayısı")]
    public int Set { get; set; }

    [Comment("Tekrar sayısı ya da aralığı (ör. 8-12)")]
    public string Tekrar { get; set; } = "";

    [Comment("Önerilen ağırlık (kg); vücut ağırlığıyla yapılıyorsa NULL")]
    public double? AgirlikKg { get; set; }

    [Comment("Setler arası dinlenme (sn)")]
    public int DinlenmeSn { get; set; }
}
