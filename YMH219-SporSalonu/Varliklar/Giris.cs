using Microsoft.EntityFrameworkCore;

namespace YMH219_SporSalonu.Varliklar;

[Comment("Salon giriş kayıtları")]
public class Giris
{
    [Comment("Kayıt numarası")]
    public int Id { get; set; }

    [Comment("Giriş yapan üye")]
    public int UyeId { get; set; }
    public Uye Uye { get; set; } = null!;

    [Comment("Girişin sayıldığı üyelik; geçerli üyeliği olmadığı için reddedilen girişte NULL")]
    public int? UyelikId { get; set; }
    public Uyelik? Uyelik { get; set; }

    [Comment("Giriş anı")]
    public DateTime GirisZamani { get; set; } = DateTime.Now;

    [Comment("Çıkış anı; çıkış yapılmadıysa NULL")]
    public DateTime? CikisZamani { get; set; }

    [Comment("Kabul ya da Red")]
    public GirisSonucu Sonuc { get; set; }

    [Comment("Reddedildiyse nedeni")]
    public string? RedNedeni { get; set; }

    [Comment("Elle ya da QR")]
    public GirisYontemi Yontem { get; set; } = GirisYontemi.Elle;
}
