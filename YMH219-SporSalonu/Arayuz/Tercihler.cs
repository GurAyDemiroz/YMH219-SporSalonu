using System.Text.Json;

namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// Kullanıcının görünüş tercihleri: vurgu rengi, açık/koyu tema ve yazı boyutu. Uygulama kapanıp açılınca korunur.
/// </summary>
/// <remarks>
/// Windows kullanıcısının yerel uygulama verisi klasöründe (%LOCALAPPDATA%\SporSalonu\tercihler.json)
/// saklanır: program klasörüne yazma izni olmayabilir, tercih de bilgisayarı kullanan kişiye aittir.
/// Dosya yoksa ya da bozuksa varsayılanlar (neon yeşil, açık tema, Otomatik yazı boyutu) kullanılır; yazı
/// boyutu alanı olmayan eski dosyada da yazı boyutu Otomatik sayılır. Kayıtlı yüzde (ör. 110) korunur.
/// </remarks>
public class Tercihler
{
    /// <summary>
    /// Vurgu renginin kodu, örneğin "yesil".
    /// </summary>
    public string Renk { get; set; } = Vurgu.VarsayilanKod;

    /// <summary>
    /// Koyu tema seçili mi.
    /// </summary>
    public bool Koyu { get; set; }

    /// <summary>
    /// <see cref="YaziBoyutu"/> alanında "Otomatik" (ekrana göre) anlamına gelen değer.
    /// </summary>
    public const int Otomatik = 0;

    /// <summary>
    /// Yazı boyutu, yüzde olarak (100 = bugünkü görünüm) ya da <see cref="Otomatik"/>. Elle değer uygulanırken
    /// <see cref="YaziBoyutu.Sinirla"/> ile sınırlanır.
    /// </summary>
    public int YaziBoyutu { get; set; } = Otomatik;

    private static readonly string dosyaYolu = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SporSalonu",
        "tercihler.json"
    );

    /// <summary>
    /// Kayıtlı tercihleri okur; okunamazsa varsayılanları döndürür.
    /// </summary>
    public static Tercihler Oku()
    {
        try
        {
            if (File.Exists(dosyaYolu))
                return Coz(File.ReadAllText(dosyaYolu));
        }
        catch (Exception ex)
            when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            // Bozuk ya da okunamayan dosya uygulamayı durdurmaz; varsayılanla açılır.
        }
        return new Tercihler();
    }

    /// <summary>
    /// Tercih dosyasının metnini çözer; boş ("null") metinde varsayılanları döndürür. Bozuk JSON'da
    /// <see cref="JsonException"/> fırlatır.
    /// </summary>
    public static Tercihler Coz(string json) =>
        JsonSerializer.Deserialize<Tercihler>(json) ?? new Tercihler();

    /// <summary>
    /// Şu anki vurgu rengini, temayı ve yazı boyutunu dosyaya yazar.
    /// </summary>
    public static void Kaydet()
    {
        Tercihler tercihler = new Tercihler
        {
            Renk = Vurgu.Secili.Kod,
            Koyu = Tema.Koyu,
            YaziBoyutu = Arayuz.YaziBoyutu.OtomatikMi ? Otomatik : Arayuz.YaziBoyutu.Yuzde,
        };
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dosyaYolu)!);
            File.WriteAllText(dosyaYolu, JsonSerializer.Serialize(tercihler));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Yazılamazsa seçim bu oturumda geçerli kalır, yalnız bir sonraki açılışa taşınmaz.
        }
    }
}
