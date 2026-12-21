using System.Security.Cryptography;
using System.Text;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// API anahtarını Windows'un veri koruma servisiyle (DPAPI) şifreleyip saklar.
/// </summary>
/// <remarks>
/// Anahtar %LOCALAPPDATA%\SporSalonu\api-anahtari.bin dosyasında şifreli durur. Şifre Windows kullanıcı
/// hesabına bağlıdır (<see cref="DataProtectionScope.CurrentUser"/>): dosya başka bir bilgisayara ya da
/// başka bir Windows kullanıcısına kopyalanırsa çözülemez. Anahtar appsettings.json'a, veritabanına,
/// günlüğe ve hata mesajlarına hiç yazılmaz.
/// </remarks>
public static class AnahtarKasasi
{
    /// <summary>
    /// Şifrelemeye katılan sabit ek; başka bir uygulamanın DPAPI verisiyle karışmasın diye.
    /// </summary>
    private static readonly byte[] ek = Encoding.UTF8.GetBytes("YMH219-SporSalonu/api-anahtari");

    private static readonly string dosyaYolu = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SporSalonu",
        "api-anahtari.bin"
    );

    /// <summary>
    /// Kayıtlı bir anahtar var mı.
    /// </summary>
    public static bool VarMi => File.Exists(dosyaYolu);

    /// <summary>
    /// Anahtarı çözüp döndürür; yoksa ya da çözülemiyorsa boş metin.
    /// </summary>
    public static string Oku()
    {
        try
        {
            if (!File.Exists(dosyaYolu))
                return "";
            byte[] sifreli = File.ReadAllBytes(dosyaYolu);
            return Encoding.UTF8.GetString(
                ProtectedData.Unprotect(sifreli, ek, DataProtectionScope.CurrentUser)
            );
        }
        catch (Exception ex)
            when (ex is CryptographicException or IOException or UnauthorizedAccessException)
        {
            // Başka bir kullanıcıdan kopyalanmış ya da bozuk dosya: anahtar yok sayılır, yeniden girilir.
            return "";
        }
    }

    /// <summary>
    /// Anahtarı şifreleyip yazar. Boş anahtar kayıtlı olanı siler.
    /// </summary>
    /// <exception cref="IOException">Dosya yazılamadıysa.</exception>
    public static void Kaydet(string anahtar)
    {
        anahtar = anahtar.Trim();
        if (anahtar.Length == 0)
        {
            Sil();
            return;
        }
        byte[] sifreli = ProtectedData.Protect(
            Encoding.UTF8.GetBytes(anahtar),
            ek,
            DataProtectionScope.CurrentUser
        );
        Directory.CreateDirectory(Path.GetDirectoryName(dosyaYolu)!);
        File.WriteAllBytes(dosyaYolu, sifreli);
    }

    /// <summary>
    /// Kayıtlı anahtarı siler.
    /// </summary>
    public static void Sil()
    {
        if (File.Exists(dosyaYolu))
            File.Delete(dosyaYolu);
    }
}
