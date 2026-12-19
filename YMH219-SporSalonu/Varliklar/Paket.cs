using Microsoft.EntityFrameworkCore;

namespace YMH219_SporSalonu.Varliklar;

[Comment("Satılan üyelik paketleri")]
public class Paket
{
    [Comment("Kayıt numarası")]
    public int Id { get; set; }

    [Comment("Paket adı")]
    public string Ad { get; set; } = "";

    [Comment("Paketin süresi (gün)")]
    public int SureGun { get; set; }

    [Comment("Güncel satış fiyatı (TL)")]
    public decimal Fiyat { get; set; }

    [Comment("Toplam giriş hakkı; NULL ise sınırsız")]
    public int? GirisHakki { get; set; }

    [Comment("Pakete dahil özel ders (PT) seansı sayısı")]
    public int PtSeansSayisi { get; set; }

    [Comment("Üyeliğin en çok kaç gün dondurulabileceği")]
    public int DondurmaHakkiGun { get; set; }

    [Comment("Satışta mı; satıştan kalkan paket eski üyeliklerde görünmeye devam eder")]
    public bool Aktif { get; set; } = true;

    public List<Uyelik> Uyelikler { get; set; } = new List<Uyelik>();

    public override string ToString()
    {
        return Ad;
    }
}
