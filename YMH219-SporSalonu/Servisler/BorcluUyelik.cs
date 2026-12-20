namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Ödeme formundaki açılır listede borcu olan bir üyelik.
/// </summary>
/// <param name="UyelikId">Üyeliğin kayıt numarası.</param>
/// <param name="Metin">Listede görünen yazı, örneğin "Ayşe Yılmaz · SS-0042 · 3 Aylık · kalan 1.200 ₺".</param>
/// <param name="Kalan">Kalan borç (TL).</param>
public record BorcluUyelik(int UyelikId, string Metin, decimal Kalan)
{
    public override string ToString()
    {
        return Metin;
    }
}
