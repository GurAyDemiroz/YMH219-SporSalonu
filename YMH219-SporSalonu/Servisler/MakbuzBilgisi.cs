namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Makbuz PDF'ine yazılan bilgiler; veritabanından bir kez okunur, oluşturucu yalnız bunu görür.
/// </summary>
/// <param name="MakbuzNo">Örneğin "M-000736".</param>
/// <param name="Tarih">Ödemenin alındığı an.</param>
/// <param name="UyeAdi">Üyenin adı soyadı.</param>
/// <param name="UyeNo">Örneğin "SS-0042".</param>
/// <param name="PaketAdi">Üyeliğin paketi.</param>
/// <param name="Donem">Üyeliğin başlangıç–bitiş tarihleri, örneğin "01.12.2026 – 28.02.2027".</param>
/// <param name="PaketFiyati">Üyeliğin satış fiyatı (TL).</param>
/// <param name="Tutar">Bu makbuzdaki tutar (TL).</param>
/// <param name="Iade">Makbuz bir iadeye mi ait?</param>
/// <param name="Yontem">Ödeme yönteminin adı (Nakit, Kart, Havale).</param>
/// <param name="Aciklama">Ödemeye yazılan not; yoksa <see langword="null"/>.</param>
/// <param name="KalanBorc">Bu ödemeden sonra üyelikte kalan borç (TL).</param>
public record MakbuzBilgisi(
    string MakbuzNo,
    DateTime Tarih,
    string UyeAdi,
    string UyeNo,
    string PaketAdi,
    string Donem,
    decimal PaketFiyati,
    decimal Tutar,
    bool Iade,
    string Yontem,
    string? Aciklama,
    decimal KalanBorc
);
