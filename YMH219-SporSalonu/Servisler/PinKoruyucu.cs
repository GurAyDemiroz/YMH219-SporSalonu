using System.Security.Cryptography;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// PIN'i tuzlayıp PBKDF2 ile özetler ve doğrular; düz PIN hiçbir yere yazılmaz.
/// </summary>
public static class PinKoruyucu
{
    public const int HANE = 6;
    private const int TUZ_BAYT = 16;
    private const int OZET_BAYT = 32;
    private const int TEKRAR = 100_000;

    public static bool BicimiDogru(string pin)
    {
        return pin.Length == HANE && pin.All(char.IsAsciiDigit);
    }

    /// <summary>Yeni bir tuz üretir ve PIN'in özetini döndürür (ikisi de Base64).</summary>
    public static (string Ozet, string Tuz) Ozetle(string pin)
    {
        byte[] tuz = RandomNumberGenerator.GetBytes(TUZ_BAYT);
        byte[] ozet = OzetHesapla(pin, tuz);
        return (Convert.ToBase64String(ozet), Convert.ToBase64String(tuz));
    }

    public static bool Dogrula(string pin, string ozet, string tuz)
    {
        byte[] beklenen = Convert.FromBase64String(ozet);
        byte[] hesaplanan = OzetHesapla(pin, Convert.FromBase64String(tuz));
        // Sabit süreli karşılaştırma: kaçıncı baytta ayrıldığı süreden anlaşılmasın.
        return CryptographicOperations.FixedTimeEquals(beklenen, hesaplanan);
    }

    private static byte[] OzetHesapla(string pin, byte[] tuz)
    {
        return Rfc2898DeriveBytes.Pbkdf2(pin, tuz, TEKRAR, HashAlgorithmName.SHA256, OZET_BAYT);
    }
}
