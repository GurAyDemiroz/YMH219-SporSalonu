using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Microsoft.ML.Data;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// ML.NET ile "üyeliğini yenilemeyecek üye" tahmini: eğitim, sınama ölçütleri, risk hesabı ve kaydı.
/// </summary>
/// <remarks>
/// Etiket yenileme zincirinden gelir: bir üyeliğin ardından OncekiUyelikId'si ona bakan yeni üyelik
/// açılmadıysa o üyelik "yenilenmedi" sayılır. Yalnız 14 günden önce bitmiş üyelikler öğrenilir
/// (daha yenilerde üyenin yenilemeye hâlâ vakti var, etiket belli değil).
/// Öznitelikler yalnız o üyeliğin bitiş gününe kadar bilinenlerden hesaplanır; sonraki girişler,
/// ödemeler ya da yeni üyelik kullanılmaz (geleceği sızdırmamak için).
/// Veri SENTETİKTİR (Veri/OrnekVeri.cs); ölçütler gerçek bir salonun başarısını göstermez.
/// </remarks>
public class TahminServisi
{
    /// <summary>
    /// Etiketin kesinleşmesi için bitişten sonra beklenen gün.
    /// </summary>
    public const int EtiketBekleme = 14;

    /// <summary>
    /// Bu olasılıktan yüksekse risk yüksek, <see cref="OrtaEsik"/>'ten yüksekse orta.
    /// </summary>
    public const float YuksekEsik = 0.6f;

    public const float OrtaEsik = 0.35f;

    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");
    private static readonly object kilit = new object();
    private static ITransformer? model;
    private static MLContext? ml;

    /// <summary>
    /// Son eğitimin sınama ölçütleri; henüz eğitilmediyse <see langword="null"/>.
    /// </summary>
    public static TahminOlcutleri? SonOlcutler { get; private set; }

    /// <summary>
    /// Modeli veritabanındaki bitmiş üyeliklerle eğitir, %20'lik sınama kümesinde ölçer.
    /// </summary>
    public TahminOlcutleri Egit()
    {
        lock (kilit)
        {
            DateTime bugun = DateTime.Today;
            UyelikVerisi veri = UyelikVerisi.Oku();
            List<UyelikOznitelikleri> satirlar = veri
                .Uyelikler.Where(u =>
                    u.Durum == UyelikDurumu.Bitti && u.Bitis <= bugun.AddDays(-EtiketBekleme)
                )
                .Select(u =>
                {
                    UyelikOznitelikleri o = veri.Oznitelikler(u, u.Bitis);
                    o.Yenilemedi = !veri.Yenilenenler.Contains(u.Id);
                    return o;
                })
                .ToList();

            ml = new MLContext(seed: 42);
            IDataView tum = ml.Data.LoadFromEnumerable(satirlar);
            DataOperationsCatalog.TrainTestData bolum = ml.Data.TrainTestSplit(
                tum,
                testFraction: 0.2,
                seed: 42
            );

            IEstimator<ITransformer> akis = ml
                .Transforms.Concatenate("Features", UyelikOznitelikleri.Sutunlar)
                .Append(ml.Transforms.NormalizeMinMax("Features"))
                .Append(
                    ml.BinaryClassification.Trainers.LbfgsLogisticRegression(
                        labelColumnName: nameof(UyelikOznitelikleri.Yenilemedi)
                    )
                );

            ITransformer sinamaModeli = akis.Fit(bolum.TrainSet);
            CalibratedBinaryClassificationMetrics olcut = ml.BinaryClassification.Evaluate(
                sinamaModeli.Transform(bolum.TestSet),
                labelColumnName: nameof(UyelikOznitelikleri.Yenilemedi)
            );

            int egitimSayisi = (int)(bolum.TrainSet.GetRowCount() ?? CountRows(bolum.TrainSet));
            int sinamaSayisi = (int)(bolum.TestSet.GetRowCount() ?? CountRows(bolum.TestSet));

            // Sınama kümesi küçük (yüz kadar üyelik); 5 katlı çapraz doğrulama AUC'nin ne kadar oynadığını gösterir.
            double[] katAuc = ml
                .BinaryClassification.CrossValidate(
                    tum,
                    akis,
                    numberOfFolds: 5,
                    labelColumnName: nameof(UyelikOznitelikleri.Yenilemedi),
                    seed: 42
                )
                .Select(k => k.Metrics.AreaUnderRocCurve)
                .ToArray();

            // Ölçüldükten sonra son model bütün veriyle yeniden eğitilir; ölçütler sınama kümesinden kalır.
            model = akis.Fit(tum);
            SonOlcutler = new TahminOlcutleri
            {
                Tarih = DateTime.Now,
                OrnekSayisi = satirlar.Count,
                EgitimSayisi = egitimSayisi,
                SinamaSayisi = sinamaSayisi,
                YenilemeyenOrani =
                    satirlar.Count == 0
                        ? 0
                        : satirlar.Count(s => s.Yenilemedi) / (double)satirlar.Count,
                Dogruluk = olcut.Accuracy,
                Auc = olcut.AreaUnderRocCurve,
                F1 = olcut.F1Score,
                Kesinlik = olcut.PositivePrecision,
                Duyarlilik = olcut.PositiveRecall,
                CaprazAuc = katAuc.Average(),
                CaprazAucSapma = Math.Sqrt(katAuc.Average(a => Math.Pow(a - katAuc.Average(), 2))),
            };
            return SonOlcutler;
        }
    }

    private static long CountRows(IDataView veri)
    {
        long n = 0;
        using DataViewRowCursor imlec = veri.GetRowCursor(Array.Empty<DataViewSchema.Column>());
        while (imlec.MoveNext())
            n++;
        return n;
    }

    /// <summary>
    /// Süren (aktif ya da dondurulmuş) ve henüz yenilenmemiş üyeliklerin riskini hesaplar ve kaydeder.
    /// </summary>
    /// <remarks>
    /// Model bu oturumda eğitilmediyse önce eğitilir. Bugün yapılmış eski tahminler silinip yenileri yazılır;
    /// önceki günlerin tahminleri geçmiş olarak kalır.
    /// </remarks>
    /// <returns>Kaydedilen tahmin sayısı.</returns>
    public int RiskleriHesapla()
    {
        if (model == null || ml == null)
            Egit();

        lock (kilit)
        {
            DateTime bugun = DateTime.Today;
            UyelikVerisi veri = UyelikVerisi.Oku();
            List<UyelikSatiri> surenler = veri
                .Uyelikler.Where(u =>
                    (u.Durum == UyelikDurumu.Aktif || u.Durum == UyelikDurumu.Donduruldu)
                    && !veri.Yenilenenler.Contains(u.Id)
                )
                .ToList();

            PredictionEngine<UyelikOznitelikleri, YenilemeTahmini> motor =
                ml!.Model.CreatePredictionEngine<UyelikOznitelikleri, YenilemeTahmini>(model!);
            string surum = $"LR-{SonOlcutler!.Tarih:yyyyMMdd-HHmm}";

            using SporSalonuContext db = new SporSalonuContext();
            db.TahminSonuclari.RemoveRange(
                db.TahminSonuclari.Where(t => t.Tarih >= bugun && t.Tarih < bugun.AddDays(1))
            );
            foreach (UyelikSatiri u in surenler)
            {
                DateTime an = u.Bitis < bugun ? u.Bitis : bugun;
                float olasilik = motor.Predict(veri.Oznitelikler(u, an)).Probability;
                db.TahminSonuclari.Add(
                    new TahminSonucu
                    {
                        UyeId = u.UyeId,
                        UyelikId = u.Id,
                        Olasilik = olasilik,
                        RiskSinifi = Sinif(olasilik),
                        ModelSurumu = surum,
                    }
                );
            }
            db.SaveChanges();
            return surenler.Count;
        }
    }

    /// <summary>
    /// Olasılığı risk sınıfına çevirir.
    /// </summary>
    public static RiskSinifi Sinif(float olasilik)
    {
        return olasilik >= YuksekEsik ? RiskSinifi.Yuksek
            : olasilik >= OrtaEsik ? RiskSinifi.Orta
            : RiskSinifi.Dusuk;
    }

    /// <summary>
    /// Bugün tahmin yapılmış mı; yapılmadıysa pano açılınca hesaplanır.
    /// </summary>
    public bool BugunHesaplandi()
    {
        DateTime bugun = DateTime.Today;
        using SporSalonuContext db = new SporSalonuContext();
        return db.TahminSonuclari.Any(t => t.Tarih >= bugun);
    }

    /// <summary>
    /// En son tahmine göre riski en yüksek üyeler (antrenör yalnız kendi üyelerini görür).
    /// </summary>
    public List<RiskKarti> RiskliUyeler(int adet)
    {
        using SporSalonuContext db = new SporSalonuContext();
        DateTime? son = db.TahminSonuclari.Max(t => (DateTime?)t.Tarih);
        if (son == null)
            return new List<RiskKarti>();
        DateTime gun = son.Value.Date;
        IQueryable<TahminSonucu> sorgu = db
            .TahminSonuclari.AsNoTracking()
            .Where(t => t.Tarih >= gun && t.RiskSinifi != RiskSinifi.Dusuk);
        if (Yetki.AntrenorSuzgeci is int antrenorId)
            sorgu = sorgu.Where(t => t.Uye.AntrenorId == antrenorId);

        return sorgu
            .OrderByDescending(t => t.Olasilik)
            .Take(adet)
            .Select(t => new
            {
                t.UyeId,
                t.Uye.Ad,
                t.Uye.Soyad,
                t.Uye.UyeNo,
                t.Olasilik,
                t.RiskSinifi,
                PaketAd = t.Uyelik.Paket.Ad,
                t.Uyelik.Bitis,
            })
            .ToList()
            .Select(t => new RiskKarti
            {
                UyeId = t.UyeId,
                BasHarfler = UyeServisi.BasHarfler(t.Ad, t.Soyad),
                UyeMetni = $"{t.Ad} {t.Soyad} · {t.UyeNo}",
                AyrintiMetni = $"{t.PaketAd} · bitiş {t.Bitis.ToString("d MMMM", turkce)}",
                OlasilikMetni = "%" + Math.Round(t.Olasilik * 100).ToString(turkce),
                Yuksek = t.RiskSinifi == RiskSinifi.Yuksek,
            })
            .ToList();
    }

    /// <summary>
    /// Risk sınıflarına göre üye sayısı (son tahmin günü).
    /// </summary>
    public Dictionary<RiskSinifi, int> SinifSayilari()
    {
        using SporSalonuContext db = new SporSalonuContext();
        DateTime? son = db.TahminSonuclari.Max(t => (DateTime?)t.Tarih);
        if (son == null)
            return new Dictionary<RiskSinifi, int>();
        DateTime gun = son.Value.Date;
        IQueryable<TahminSonucu> sorgu = db.TahminSonuclari.Where(t => t.Tarih >= gun);
        if (Yetki.AntrenorSuzgeci is int antrenorId)
            sorgu = sorgu.Where(t => t.Uye.AntrenorId == antrenorId);
        return sorgu
            .GroupBy(t => t.RiskSinifi)
            .Select(g => new { g.Key, Sayi = g.Count() })
            .ToDictionary(g => g.Key, g => g.Sayi);
    }
}

/// <summary>
/// Modelin girdisi: bir üyeliğin belli bir güne kadar bilinen özellikleri ve (eğitimde) etiketi.
/// </summary>
public class UyelikOznitelikleri
{
    /// <summary>
    /// Modelin kullandığı sütunlar; etiket bunların içinde değildir.
    /// </summary>
    public static readonly string[] Sutunlar =
    [
        nameof(PaketSureGun),
        nameof(SinirliGiris),
        nameof(Antrenorlu),
        nameof(Yas),
        nameof(Son30GunGiris),
        nameof(HaftalikGiris),
        nameof(OdenmeOrani),
        nameof(Dondurdu),
        nameof(OncekiUyelikSayisi),
    ];

    public float PaketSureGun { get; set; }

    /// <summary>
    /// Paketin giriş hakkı sınırlıysa 1.
    /// </summary>
    public float SinirliGiris { get; set; }

    public float Antrenorlu { get; set; }

    public float Yas { get; set; }

    /// <summary>
    /// Referans gününden önceki 30 gündeki kabul edilen giriş sayısı.
    /// </summary>
    public float Son30GunGiris { get; set; }

    /// <summary>
    /// Üyelik başından referans gününe kadar haftalık ortalama giriş.
    /// </summary>
    public float HaftalikGiris { get; set; }

    /// <summary>
    /// Referans gününe kadar ödenen tutarın üyelik fiyatına oranı (0–1).
    /// </summary>
    public float OdenmeOrani { get; set; }

    public float Dondurdu { get; set; }

    /// <summary>
    /// Bu üyelikten önce zincirde kaç üyelik var (sadakat).
    /// </summary>
    public float OncekiUyelikSayisi { get; set; }

    /// <summary>
    /// Etiket: üyelik bittikten sonra yenilenmedi mi.
    /// </summary>
    public bool Yenilemedi { get; set; }
}

/// <summary>
/// Modelin çıktısı.
/// </summary>
public class YenilemeTahmini
{
    [ColumnName("PredictedLabel")]
    public bool Yenilemeyecek { get; set; }

    /// <summary>
    /// Yenilememe olasılığı (0–1, kalibre edilmiş).
    /// </summary>
    public float Probability { get; set; }

    public float Score { get; set; }
}

/// <summary>
/// Son eğitimin sınama kümesindeki ölçütleri (pano ve rapor için).
/// </summary>
public class TahminOlcutleri
{
    public DateTime Tarih { get; set; }
    public int OrnekSayisi { get; set; }
    public int EgitimSayisi { get; set; }
    public int SinamaSayisi { get; set; }
    public double YenilemeyenOrani { get; set; }
    public double Dogruluk { get; set; }
    public double Auc { get; set; }
    public double F1 { get; set; }
    public double Kesinlik { get; set; }
    public double Duyarlilik { get; set; }

    /// <summary>
    /// 5 katlı çapraz doğrulamada AUC ortalaması ve standart sapması.
    /// </summary>
    public double CaprazAuc { get; set; }

    public double CaprazAucSapma { get; set; }

    public override string ToString()
    {
        return FormattableString.Invariant(
            $"{OrnekSayisi} üyelik (eğitim {EgitimSayisi}, sınama {SinamaSayisi}; yenilemeyen %{YenilemeyenOrani * 100:0.0}) · doğruluk {Dogruluk:0.000} · AUC {Auc:0.000} · F1 {F1:0.000} (kesinlik {Kesinlik:0.000}, duyarlılık {Duyarlilik:0.000}) · 5 katlı AUC {CaprazAuc:0.000} ± {CaprazAucSapma:0.000}"
        );
    }
}

/// <summary>
/// Panodaki riskli üye satırı.
/// </summary>
public class RiskKarti
{
    public int UyeId { get; set; }
    public string BasHarfler { get; set; } = "";
    public string UyeMetni { get; set; } = "";
    public string AyrintiMetni { get; set; } = "";
    public string OlasilikMetni { get; set; } = "";
    public bool Yuksek { get; set; }
}

/// <summary>
/// Öznitelik hesabı için bir üyeliğin gereken alanları.
/// </summary>
public record UyelikSatiri(
    int Id,
    int UyeId,
    int? OncekiUyelikId,
    DateTime Baslangic,
    DateTime Bitis,
    UyelikDurumu Durum,
    decimal Fiyat,
    int PaketSureGun,
    bool SinirliGiris,
    DateTime DogumTarihi,
    bool Antrenorlu
);

/// <summary>
/// Bütün üyelikler, girişler, ödemeler ve dondurmalar; öznitelikler bellekte hesaplanır (tek seferde birkaç sorgu).
/// </summary>
internal class UyelikVerisi
{
    public List<UyelikSatiri> Uyelikler { get; private init; } = new List<UyelikSatiri>();
    public HashSet<int> Yenilenenler { get; private init; } = new HashSet<int>();
    private Dictionary<int, UyelikSatiri> idIle = new Dictionary<int, UyelikSatiri>();
    private ILookup<int, DateTime> girisler = Enumerable
        .Empty<int>()
        .ToLookup(i => i, i => DateTime.MinValue);
    private ILookup<int, (DateTime Tarih, decimal Tutar)> odemeler = Enumerable
        .Empty<int>()
        .ToLookup(i => i, i => (DateTime.MinValue, 0m));
    private ILookup<int, DateTime> dondurmalar = Enumerable
        .Empty<int>()
        .ToLookup(i => i, i => DateTime.MinValue);

    public static UyelikVerisi Oku()
    {
        using SporSalonuContext db = new SporSalonuContext();
        List<UyelikSatiri> uyelikler = db
            .Uyelikler.AsNoTracking()
            .Where(u => u.Durum != UyelikDurumu.IptalEdildi)
            .Select(u => new UyelikSatiri(
                u.Id,
                u.UyeId,
                u.OncekiUyelikId,
                u.Baslangic,
                u.Bitis,
                u.Durum,
                u.Fiyat,
                u.Paket.SureGun,
                u.Paket.GirisHakki != null,
                u.Uye.DogumTarihi,
                u.Uye.AntrenorId != null
            ))
            .ToList();
        // Yenilenen: ardından OncekiUyelikId'si ona bakan, iptal edilmemiş bir üyelik var.
        HashSet<int> yenilenenler = db
            .Uyelikler.Where(u => u.OncekiUyelikId != null && u.Durum != UyelikDurumu.IptalEdildi)
            .Select(u => u.OncekiUyelikId!.Value)
            .ToHashSet();

        return new UyelikVerisi
        {
            Uyelikler = uyelikler,
            Yenilenenler = yenilenenler,
            idIle = uyelikler.ToDictionary(u => u.Id),
            girisler = db
                .Girisler.AsNoTracking()
                .Where(g => g.UyelikId != null && g.Sonuc == GirisSonucu.Kabul)
                .Select(g => new { UyelikId = g.UyelikId!.Value, g.GirisZamani })
                .ToList()
                .ToLookup(g => g.UyelikId, g => g.GirisZamani),
            odemeler = db
                .Odemeler.AsNoTracking()
                .Select(o => new
                {
                    o.UyelikId,
                    o.Tarih,
                    o.Tutar,
                    o.Tur,
                })
                .ToList()
                .ToLookup(
                    o => o.UyelikId,
                    o => (o.Tarih, o.Tur == OdemeTuru.Iade ? -o.Tutar : o.Tutar)
                ),
            dondurmalar = db
                .Dondurmalar.AsNoTracking()
                .Select(d => new { d.UyelikId, d.Baslangic })
                .ToList()
                .ToLookup(d => d.UyelikId, d => d.Baslangic),
        };
    }

    /// <summary>
    /// Üyeliğin <paramref name="an"/> gününe (dahil) kadar bilinen öznitelikleri.
    /// </summary>
    public UyelikOznitelikleri Oznitelikler(UyelikSatiri u, DateTime an)
    {
        DateTime sinir = an.Date.AddDays(1);
        List<DateTime> giris = girisler[u.Id].Where(g => g < sinir).ToList();
        double hafta = Math.Max(1, (an.Date - u.Baslangic.Date).Days + 1) / 7.0;
        decimal odenen = odemeler[u.Id].Where(o => o.Tarih < sinir).Sum(o => o.Tutar);

        int onceki = 0;
        int? id = u.OncekiUyelikId;
        while (id is int i && idIle.TryGetValue(i, out UyelikSatiri? o) && onceki < 100)
        {
            onceki++;
            id = o.OncekiUyelikId;
        }

        int yas = an.Year - u.DogumTarihi.Year;
        if (u.DogumTarihi.Date > an.AddYears(-yas))
            yas--;

        return new UyelikOznitelikleri
        {
            PaketSureGun = u.PaketSureGun,
            SinirliGiris = u.SinirliGiris ? 1 : 0,
            Antrenorlu = u.Antrenorlu ? 1 : 0,
            Yas = yas,
            Son30GunGiris = giris.Count(g => g >= sinir.AddDays(-30)),
            HaftalikGiris = (float)(giris.Count / hafta),
            OdenmeOrani = u.Fiyat <= 0 ? 1 : (float)Math.Clamp(odenen / u.Fiyat, 0, 1),
            Dondurdu = dondurmalar[u.Id].Any(d => d < sinir) ? 1 : 0,
            OncekiUyelikSayisi = onceki,
        };
    }
}
