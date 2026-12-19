using Microsoft.EntityFrameworkCore;

namespace YMH219_SporSalonu.Varliklar;

[Comment("Üyelere satılan paketler")]
public class Uyelik
{
    [Comment("Kayıt numarası")]
    public int Id { get; set; }

    [Comment("Üyeliğin sahibi")]
    public int UyeId { get; set; }
    public Uye Uye { get; set; } = null!;

    [Comment("Satılan paket")]
    public int PaketId { get; set; }
    public Paket Paket { get; set; } = null!;

    [Comment(
        "Bu üyelik bir yenilemeyse yenilenen üyelik; ilk üyelikte NULL. Tahmin modelinin etiketi bu zincirden çıkarılır"
    )]
    public int? OncekiUyelikId { get; set; }
    public Uyelik? OncekiUyelik { get; set; }

    [Comment("Başlangıç tarihi")]
    public DateTime Baslangic { get; set; }

    [Comment("Bitiş tarihi; dondurulan gün kadar uzar")]
    public DateTime Bitis { get; set; }

    [Comment("Kalan giriş hakkı; NULL ise sınırsız")]
    public int? KalanGiris { get; set; }

    [Comment("Kalan özel ders seansı")]
    public int KalanPtSeans { get; set; }

    [Comment("Bekliyor, Aktif, Donduruldu, Bitti ya da IptalEdildi")]
    public UyelikDurumu Durum { get; set; } = UyelikDurumu.Bekliyor;

    [Comment("İptal edildiyse nedeni")]
    public string? IptalNedeni { get; set; }

    [Comment("Satış anı")]
    public DateTime SatisTarihi { get; set; } = DateTime.Now;

    [Comment("Satış anındaki fiyat (TL); paketin fiyatı sonradan değişebilir")]
    public decimal Fiyat { get; set; }

    public List<Odeme> Odemeler { get; set; } = new List<Odeme>();
    public List<Dondurma> Dondurmalar { get; set; } = new List<Dondurma>();
}
