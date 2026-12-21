namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// İstemi alıp yapay zekâ modelinden metin cevabı üreten sınıfların ortak sözleşmesi.
/// </summary>
/// <remarks>
/// Program servisi modeli yalnız bu arayüz üzerinden tanır. Bugün tek uygulaması
/// <see cref="OllamaIstemcisi"/>; başka bir model sağlayıcısı eklemek için yalnız bu arayüzü
/// uygulayan yeni bir sınıf yazmak yeter, servis değişmez.
/// </remarks>
public interface IMetinUretici
{
    /// <summary>
    /// Cevabı üreten modelin adı; programla birlikte veritabanına yazılır.
    /// </summary>
    string ModelAdi { get; }

    /// <summary>
    /// İstemi modele gönderir ve cevabı döndürür.
    /// </summary>
    /// <param name="istem">Modele gönderilecek metin.</param>
    /// <param name="jsonSemasi">Cevabın uyması istenen JSON şeması; serbest metin için <see langword="null"/>.</param>
    /// <param name="iptal">Pencere kapanınca isteği yarıda kesmek için.</param>
    /// <exception cref="MetinUretilemediException">Model cevap veremediyse; mesajı kullanıcıya gösterilebilir.</exception>
    Task<string> UretAsync(string istem, object? jsonSemasi, CancellationToken iptal);
}

/// <summary>
/// Modelden cevap alınamadığında atılır. Mesajı Türkçedir ve doğrudan kullanıcıya gösterilir.
/// </summary>
public class MetinUretilemediException : Exception
{
    public MetinUretilemediException(string mesaj, Exception? ic = null)
        : base(mesaj, ic) { }
}
