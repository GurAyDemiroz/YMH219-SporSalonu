using Microsoft.EntityFrameworkCore;

namespace YMH219_SporSalonu.Varliklar;

[Comment("Salonun üyeleri")]
public class Uye : Kisi
{
    [Comment("Üye numarası, benzersiz")]
    public string UyeNo { get; set; } = "";

    [Comment("E-posta adresi")]
    public string? Eposta { get; set; }

    [Comment("Doğum tarihi")]
    public DateTime DogumTarihi { get; set; }

    [Comment("Kadin, Erkek ya da Belirtilmedi")]
    public Cinsiyet Cinsiyet { get; set; }

    [Comment("Acil durumda aranacak kişi")]
    public string? AcilKisi { get; set; }

    [Comment("Acil durumda aranacak kişinin telefonu")]
    public string? AcilTelefon { get; set; }

    [Comment("Antrenörün bilmesi gereken sağlık durumu")]
    public string? SaglikNotu { get; set; }

    [Comment("Üyenin hedefi: KiloVerme, KasKazanma, Kondisyon ya da Saglik")]
    public UyeHedefi Hedef { get; set; }

    [Comment("Salona ilk kayıt tarihi")]
    public DateTime KayitTarihi { get; set; } = DateTime.Today;

    [Comment("Sorumlu antrenör; atanmamışsa NULL")]
    public int? AntrenorId { get; set; }
    public Antrenor? Antrenor { get; set; }

    public List<Uyelik> Uyelikler { get; set; } = new List<Uyelik>();
    public List<Giris> Girisler { get; set; } = new List<Giris>();
    public List<VucutOlcumu> Olcumler { get; set; } = new List<VucutOlcumu>();
    public List<AntrenmanProgrami> Programlar { get; set; } = new List<AntrenmanProgrami>();

    public override string Rol => "Üye";

    public int Yas
    {
        get
        {
            int yas = DateTime.Today.Year - DogumTarihi.Year;
            if (DogumTarihi.Date > DateTime.Today.AddYears(-yas))
                yas--;
            return yas;
        }
    }
}
