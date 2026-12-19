using Microsoft.EntityFrameworkCore;

namespace YMH219_SporSalonu.Varliklar;

/// <summary>
/// Ollama ile üretilen antrenman programı. İstem ve cevap değiştirilmeden saklanır.
/// </summary>
[Comment("Ollama ile üretilen antrenman programları")]
public class AntrenmanProgrami
{
    [Comment("Kayıt numarası")]
    public int Id { get; set; }

    [Comment("Programın hazırlandığı üye")]
    public int UyeId { get; set; }
    public Uye Uye { get; set; } = null!;

    [Comment("Programın üretildiği an")]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Comment("Program hedefi: KiloVerme, KasKazanma, Kondisyon ya da Saglik")]
    public UyeHedefi Hedef { get; set; }

    [Comment("Üyenin antrenman seviyesi")]
    public string Seviye { get; set; } = "";

    [Comment("Haftada kaç gün antrenman yapılacağı")]
    public int HaftalikGun { get; set; }

    [Comment("Programı üreten Ollama modeli")]
    public string Model { get; set; } = "";

    [Comment("Modele gönderilen istem, değiştirilmeden")]
    public string Istem { get; set; } = "";

    [Comment("Modelin cevabı, değiştirilmeden")]
    public string Cevap { get; set; } = "";

    [Comment("Antrenör programı onayladı mı")]
    public bool Onaylandi { get; set; }

    public List<ProgramSatiri> Satirlar { get; set; } = new List<ProgramSatiri>();
}
