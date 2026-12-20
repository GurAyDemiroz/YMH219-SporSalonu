namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Turnike ekranındaki "bugünkü girişler" listesinde tek satırın verisi; HTML şablonundaki ${...} alanları buradan dolar.
/// </summary>
public class GirisKarti
{
    /// <summary>
    /// Giriş kaydının numarası.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Giriş saati, örneğin "18:42".
    /// </summary>
    public string SaatMetni { get; set; } = "";

    /// <summary>
    /// Üyenin adı ve numarası, örneğin "Ayşe Yılmaz · SS-0042".
    /// </summary>
    public string UyeMetni { get; set; } = "";

    /// <summary>
    /// Kabulde paket adı, retde ret nedeni.
    /// </summary>
    public string AyrintiMetni { get; set; } = "";

    /// <summary>
    /// Rozetteki yazı: "Kabul" ya da "Ret".
    /// </summary>
    public string SonucMetni { get; set; } = "";

    /// <summary>
    /// Giriş kabul edildi mi? Rozetin rengini belirler.
    /// </summary>
    public bool Kabul { get; set; }
}
