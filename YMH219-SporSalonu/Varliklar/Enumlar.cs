namespace YMH219_SporSalonu.Varliklar;

public enum Cinsiyet
{
    Kadin,
    Erkek,
    Belirtilmedi,
}

public enum UyeHedefi
{
    KiloVerme,
    KasKazanma,
    Kondisyon,
    Saglik,
}

public enum UyelikDurumu
{
    Bekliyor,
    Aktif,
    Donduruldu,
    Bitti,
    IptalEdildi,
}

public enum OdemeYontemi
{
    Nakit,
    Kart,
    Havale,
}

public enum OdemeTuru
{
    Odeme,
    Iade,
}

public enum GirisSonucu
{
    Kabul,
    Red,
}

public enum GirisYontemi
{
    Elle,
    QR,
}

public enum DondurmaNedeni
{
    Hastalik,
    Sakatlik,
    Seyahat,
    Diger,
}

public enum RiskSinifi
{
    Dusuk,
    Orta,
    Yuksek,
}

public enum KullaniciRolu
{
    Yonetici,
    Resepsiyon,
    Antrenor,
}
