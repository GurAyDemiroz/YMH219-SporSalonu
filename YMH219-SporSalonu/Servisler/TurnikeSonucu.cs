namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Turnikede okutulan üyenin sonucu; ekrandaki büyük yeşil (giriş), mavi (çıkış) ya da kırmızı (ret) kart bundan çizilir.
/// </summary>
/// <param name="Kabul">Üye içeri girebilir mi?</param>
/// <param name="Baslik">Üyenin adı ve numarası, örneğin "Ayşe Yılmaz · SS-0042"; üye bulunamadıysa okutulan metin.</param>
/// <param name="Mesaj">Kısa sonuç, örneğin "Giriş kabul edildi" ya da "Üyeliğin süresi dolmuş".</param>
/// <param name="Ayrinti">Paket, kalan gün ve kalan giriş ya da reddin ayrıntısı.</param>
/// <param name="Cikis">İçerideki üye yeniden okutuldu ve çıkışı yazıldı mı? Kart mavi çizilir.</param>
public record TurnikeSonucu(
    bool Kabul,
    string Baslik,
    string Mesaj,
    string Ayrinti,
    bool Cikis = false
);
