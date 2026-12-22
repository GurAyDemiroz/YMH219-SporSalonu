using System.Globalization;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Ölçümler ekranının üstündeki özet: seçili üyenin son değerleri ve ilk ölçüme göre değişimi, anlamıyla birlikte.
/// </summary>
/// <remarks>
/// Kutu başına üç bilgi: değer (son ölçüm), değişim (ilk ölçüme göre) ve değişimin iyi mi kötü mü olduğu.
/// İyi/kötü yalnız yönü tartışmasız ölçülerde verilir: yağ oranı ve bel çevresi düşerse, kas kütlesi artarsa iyi.
/// Kilonun iyi ya da kötü oluşu kişiye bağlı; BMI aralığına göre karar verilir (normalin üstündeyse kilo vermek,
/// altındaysa almak iyi; normal aralıkta değişim nötr). BMI aralıkları Dünya Sağlık Örgütü'nün yetişkin sınıfları.
/// Şablonda renk sınıfı koddan verilmez: her kutunun değişim satırında dört yer var (iyi, dikkat, kötü, nötr),
/// yalnız biri doludur; boş olanlar çizilmez.
/// </remarks>
public class OlcumOzeti
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    /// <summary>
    /// Değişimin anlamı; özet kutusundaki değişim satırının rengi.
    /// </summary>
    public enum Anlam
    {
        Notr,
        Iyi,
        Dikkat,
        Kotu,
    }

    /// <summary>
    /// Tek bir özet kutusu: değer, alt satır ve alt satırın anlamı.
    /// </summary>
    public record Kutu(string Deger, string Alt, Anlam Anlam);

    /// <summary>
    /// Üyenin hiç ölçümü yoksa true; ekranda kutular yerine başlık satırı görünür.
    /// </summary>
    public bool Bos { get; private init; }

    /// <summary>
    /// Bölüm başlığı, örneğin "Özet · son ölçüm 20.12.2026 (Deniz Acar) · değişimler ilk ölçüme (01.08.2025) göre,
    /// 6 ölçüm". "İlk ölçüme göre" kutularda tekrar edilmez (%140 yazıda kutuya sığmıyordu, VM 21.12).
    /// </summary>
    public string Baslik { get; private init; } = "Özet";

    public Kutu Kilo { get; private init; } = BosKutu;
    public Kutu Bmi { get; private init; } = BosKutu;
    public Kutu Yag { get; private init; } = BosKutu;
    public Kutu Kas { get; private init; } = BosKutu;
    public Kutu Bel { get; private init; } = BosKutu;

    private static readonly Kutu BosKutu = new Kutu(OlcumKarti.OlcumYok, "ölçülmedi", Anlam.Notr);

    // Şablon (OlcumOzeti.html) düz alan adlarıyla bağlanır: ${KiloDeger}, ${KiloIyi} …
    public string KiloDeger => Kilo.Deger;
    public string KiloIyi => Yaz(Kilo, Anlam.Iyi);
    public string KiloDikkat => Yaz(Kilo, Anlam.Dikkat);
    public string KiloKotu => Yaz(Kilo, Anlam.Kotu);
    public string KiloNotr => Yaz(Kilo, Anlam.Notr);
    public string BmiDeger => Bmi.Deger;
    public string BmiIyi => Yaz(Bmi, Anlam.Iyi);
    public string BmiDikkat => Yaz(Bmi, Anlam.Dikkat);
    public string BmiKotu => Yaz(Bmi, Anlam.Kotu);
    public string BmiNotr => Yaz(Bmi, Anlam.Notr);
    public string YagDeger => Yag.Deger;
    public string YagIyi => Yaz(Yag, Anlam.Iyi);
    public string YagDikkat => Yaz(Yag, Anlam.Dikkat);
    public string YagKotu => Yaz(Yag, Anlam.Kotu);
    public string YagNotr => Yaz(Yag, Anlam.Notr);
    public string KasDeger => Kas.Deger;
    public string KasIyi => Yaz(Kas, Anlam.Iyi);
    public string KasDikkat => Yaz(Kas, Anlam.Dikkat);
    public string KasKotu => Yaz(Kas, Anlam.Kotu);
    public string KasNotr => Yaz(Kas, Anlam.Notr);
    public string BelDeger => Bel.Deger;
    public string BelIyi => Yaz(Bel, Anlam.Iyi);
    public string BelDikkat => Yaz(Bel, Anlam.Dikkat);
    public string BelKotu => Yaz(Bel, Anlam.Kotu);
    public string BelNotr => Yaz(Bel, Anlam.Notr);

    private static string Yaz(Kutu kutu, Anlam anlam) => kutu.Anlam == anlam ? kutu.Alt : "";

    /// <summary>
    /// Üyenin ölçümlerinden özeti çıkarır.
    /// </summary>
    /// <param name="eskidenYeniye">Üyenin ölçümleri, tarihe göre eskiden yeniye.</param>
    /// <returns>Ölçüm yoksa <see cref="Bos"/> olan özet.</returns>
    public static OlcumOzeti Olustur(IReadOnlyList<VucutOlcumu> eskidenYeniye)
    {
        if (eskidenYeniye.Count == 0)
            return new OlcumOzeti { Bos = true, Baslik = "Özet · bu üyenin henüz ölçümü yok" };

        VucutOlcumu ilk = eskidenYeniye[0];
        VucutOlcumu son = eskidenYeniye[^1];
        string olcen = son.OlcenAntrenor == null ? "" : $" ({son.OlcenAntrenor.AdSoyad})";
        string baslik =
            eskidenYeniye.Count == 1
                ? $"Özet · tek ölçüm, {Tarih(son.Tarih)}{olcen}"
                : $"Özet · son ölçüm {Tarih(son.Tarih)}{olcen} · değişimler ilk ölçüme ({Tarih(ilk.Tarih)}) göre, {eskidenYeniye.Count} ölçüm";

        return new OlcumOzeti
        {
            Baslik = baslik,
            Bmi = BmiKutusu(son.Bmi),
            Kilo = KiloKutusu(eskidenYeniye, son.Bmi),
            Yag = DegisimKutusu(
                eskidenYeniye,
                o => o.YagOrani,
                "%",
                "",
                " puan",
                azalmasiIyi: true
            ),
            Kas = DegisimKutusu(
                eskidenYeniye,
                o => o.KasKutlesiKg,
                "",
                " kg",
                " kg",
                azalmasiIyi: false
            ),
            Bel = DegisimKutusu(eskidenYeniye, o => o.BelCm, "", " cm", " cm", azalmasiIyi: true),
        };
    }

    /// <summary>
    /// BMI kutusu: değer ve Dünya Sağlık Örgütü sınıfı (zayıf &lt; 18,5 ≤ normal &lt; 25 ≤ fazla kilolu &lt; 30 ≤ obez);
    /// normal aralık (18,5–24,9) kutunun başlığında yazar.
    /// </summary>
    public static Kutu BmiKutusu(double bmi)
    {
        if (bmi <= 0)
            return BosKutu;
        (string sinif, Anlam anlam) =
            bmi < 18.5 ? ("Zayıf", Anlam.Dikkat)
            : bmi < 25 ? ("Normal aralıkta", Anlam.Iyi)
            : bmi < 30 ? ("Fazla kilolu", Anlam.Dikkat)
            : ("Obez", Anlam.Kotu);
        return new Kutu(Sayi(bmi), sinif, anlam);
    }

    /// <summary>
    /// Kilo kutusu: son kilo ve ilk ölçüme göre değişim. Değişimin anlamı son BMI'ya göre: normalin üstünde
    /// kilo vermek, altında kilo almak iyi, ters yön kötü; normal aralıkta nötr.
    /// </summary>
    private static Kutu KiloKutusu(IReadOnlyList<VucutOlcumu> olcumler, double sonBmi)
    {
        double ilk = olcumler[0].KiloKg;
        double son = olcumler[^1].KiloKg;
        string deger = Sayi(son) + " kg";
        if (olcumler.Count == 1)
            return new Kutu(deger, "tek ölçüm", Anlam.Notr);
        double fark = Math.Round(son - ilk, 1);
        if (fark == 0)
            return new Kutu(deger, "değişmedi", Anlam.Notr);
        Anlam anlam =
            sonBmi >= 25 ? (fark < 0 ? Anlam.Iyi : Anlam.Kotu)
            : sonBmi > 0 && sonBmi < 18.5 ? (fark > 0 ? Anlam.Iyi : Anlam.Kotu)
            : Anlam.Notr;
        return new Kutu(deger, Isaretli(fark) + " kg", anlam);
    }

    /// <summary>
    /// Ölçülmesi isteğe bağlı bir değerin kutusu: ölçüldüğü son ölçümdeki değer ve ölçüldüğü ilk ölçüme göre değişim.
    /// </summary>
    /// <param name="olcumler">Eskiden yeniye ölçümler.</param>
    /// <param name="sec">Değeri seçer; ölçülmediyse null.</param>
    /// <param name="onEk">Değerin önüne (yağ için "%").</param>
    /// <param name="sonEk">Değerin arkasına (" kg", " cm").</param>
    /// <param name="farkBirimi">Değişimin birimi (yağ için " puan").</param>
    /// <param name="azalmasiIyi">Yağ ve bel için true, kas için false.</param>
    public static Kutu DegisimKutusu(
        IReadOnlyList<VucutOlcumu> olcumler,
        Func<VucutOlcumu, double?> sec,
        string onEk,
        string sonEk,
        string farkBirimi,
        bool azalmasiIyi
    )
    {
        List<double> degerler = olcumler.Select(sec).OfType<double>().ToList();
        if (degerler.Count == 0)
            return BosKutu;
        string deger = onEk + Sayi(degerler[^1]) + sonEk;
        if (degerler.Count == 1)
            return new Kutu(deger, "bir kez ölçüldü", Anlam.Notr);
        double fark = Math.Round(degerler[^1] - degerler[0], 1);
        if (fark == 0)
            return new Kutu(deger, "değişmedi", Anlam.Notr);
        Anlam anlam = (fark < 0) == azalmasiIyi ? Anlam.Iyi : Anlam.Kotu;
        return new Kutu(deger, Isaretli(fark) + farkBirimi, anlam);
    }

    private static string Isaretli(double fark) => (fark > 0 ? "+" : "−") + Sayi(Math.Abs(fark));

    private static string Sayi(double deger) => deger.ToString("0.#", turkce);

    private static string Tarih(DateTime tarih) => tarih.ToString("dd.MM.yyyy", turkce);
}
