namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// Açılır listede gösterilen bir seçenek: arkadaki değer ve ekranda görünen Türkçe ad.
/// </summary>
/// <typeparam name="T">Değerin türü, örneğin Cinsiyet ya da antrenör Id'si için int?.</typeparam>
/// <param name="Deger">Kaydedilecek değer.</param>
/// <param name="Ad">Listede görünen yazı.</param>
public record Secenek<T>(T Deger, string Ad)
{
    public override string ToString()
    {
        return Ad;
    }
}
