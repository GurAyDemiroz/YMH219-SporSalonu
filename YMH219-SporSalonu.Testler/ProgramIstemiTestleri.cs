using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Testler;

/// <summary>
/// Modele giden program istemi. Model çağrılmaz; yalnız istem metnine bakılır.
/// </summary>
public class ProgramIstemiTestleri
{
    private static Uye SaglikNotluUye()
    {
        Uye uye = Ornek.Uye();
        uye.DogumTarihi = new DateTime(1990, 5, 1);
        uye.SaglikNotu = "Tip 2 diyabet";
        return uye;
    }

    [Fact]
    public void YerelModeleSaglikNotuVeBasilacakAlanlarKuraliGider()
    {
        string istem = ProgramServisi.IstemKur(SaglikNotluUye(), null, "Başlangıç", 3, null, true);

        Assert.Contains("- Sağlık notu: Tip 2 diyabet", istem);
        Assert.Contains("seçerken dikkate al", istem);
        Assert.Contains("hiçbir hastalık, ilaç ya da sakatlık adı geçmesin", istem);
        Assert.Contains("sağlık durumunuza uygun", istem);
    }

    [Fact]
    public void ApiModelineSaglikNotuGitmezKuralYineDeVardir()
    {
        string istem = ProgramServisi.IstemKur(SaglikNotluUye(), null, "Başlangıç", 3, null, false);

        Assert.DoesNotContain("diyabet", istem);
        Assert.Contains("hiçbir hastalık, ilaç ya da sakatlık adı geçmesin", istem);
    }
}
