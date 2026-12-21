using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Antrenman programlarını yapay zekâyla üretir, kaydeder ve listeler.
/// </summary>
/// <remarks>
/// Model yalnız <see cref="IMetinUretici"/> arayüzüyle tanınır; varsayılan uygulama yerel Ollama'dır.
/// İstem üyenin yaşından, cinsiyetinden, hedefinden ve son vücut ölçümünden kurulur; sağlık notu yalnız
/// model yerelse (<see cref="IMetinUretici.Yerel"/>) eklenir, internetteki API'ye gönderilmez.
/// Cevap şemaya uyarsa egzersizler <see cref="ProgramSatiri"/> olarak ayrıca saklanır; uymazsa program
/// düz metin olarak kalır. Antrenör yalnız kendine bağlı üyelerin programlarını görür ve üretir.
/// </remarks>
public class ProgramServisi
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    /// <summary>
    /// Formdaki seviye seçenekleri; istemde de aynen kullanılır.
    /// </summary>
    public static readonly string[] Seviyeler = ["Başlangıç", "Orta", "İleri"];

    private readonly IMetinUretici uretici;

    public ProgramServisi()
        : this(MetinUreticiSecici.Olustur()) { }

    /// <param name="uretici">Programı yazacak model; denemede sahte bir uygulama verilebilir.</param>
    public ProgramServisi(IMetinUretici uretici)
    {
        this.uretici = uretici;
    }

    /// <summary>
    /// Programı üretecek modelin adı (formda gösterilir).
    /// </summary>
    public string ModelAdi => uretici.ModelAdi;

    /// <summary>
    /// Model bu bilgisayarda mı; formdaki gizlilik cümlesi buna göre seçilir.
    /// </summary>
    public bool Yerel => uretici.Yerel;

    /// <summary>
    /// Hedefin ekranda ve istemde kullanılan Türkçe adı.
    /// </summary>
    public static string HedefAdi(UyeHedefi hedef)
    {
        return hedef switch
        {
            UyeHedefi.KiloVerme => "Kilo verme",
            UyeHedefi.KasKazanma => "Kas kazanma",
            UyeHedefi.Kondisyon => "Kondisyon",
            _ => "Sağlıklı yaşam",
        };
    }

    /// <summary>
    /// Program hazırlanabilecek aktif üyeler (antrenör için yalnız kendi üyeleri), ada göre.
    /// </summary>
    public List<Uye> UygunUyeler()
    {
        using SporSalonuContext db = new SporSalonuContext();
        IQueryable<Uye> sorgu = db.Uyeler.AsNoTracking().Where(u => u.Aktif);
        int? antrenorId = Yetki.AntrenorSuzgeci;
        if (antrenorId != null)
            sorgu = sorgu.Where(u => u.AntrenorId == antrenorId);
        return sorgu
            .ToList()
            .OrderBy(u => u.AdSoyad, StringComparer.Create(turkce, ignoreCase: true))
            .ToList();
    }

    /// <summary>
    /// Programların kartlarını yeniden eskiye döndürür (antrenör için yalnız kendi üyelerininkiler).
    /// </summary>
    public List<ProgramKarti> KartlariGetir()
    {
        using SporSalonuContext db = new SporSalonuContext();
        IQueryable<AntrenmanProgrami> sorgu = db.AntrenmanProgramlari.AsNoTracking();
        int? antrenorId = Yetki.AntrenorSuzgeci;
        if (antrenorId != null)
            sorgu = sorgu.Where(p => p.Uye.AntrenorId == antrenorId);

        return sorgu
            .OrderByDescending(p => p.OlusturmaTarihi)
            .Select(p => new
            {
                p.Id,
                p.Uye.Ad,
                p.Uye.Soyad,
                p.Uye.UyeNo,
                p.Hedef,
                p.Seviye,
                p.HaftalikGun,
                p.Model,
                p.OlusturmaTarihi,
                p.Onaylandi,
                SatirSayisi = p.Satirlar.Count,
            })
            .ToList()
            .Select(p => new ProgramKarti
            {
                Id = p.Id,
                BasHarfler = UyeServisi.BasHarfler(p.Ad, p.Soyad),
                UyeMetni = $"{p.Ad} {p.Soyad} · {p.UyeNo}",
                AyrintiMetni =
                    $"{HedefAdi(p.Hedef)} · {p.Seviye} · haftada {p.HaftalikGun} gün"
                    + (p.SatirSayisi > 0 ? $" · {p.SatirSayisi} egzersiz" : " · düz metin"),
                TarihMetni =
                    $"{p.OlusturmaTarihi.ToString("d MMMM yyyy HH:mm", turkce)} · {p.Model}",
                Onaylandi = p.Onaylandi,
                DurumMetni = p.Onaylandi ? "Onaylı" : "Taslak",
            })
            .ToList();
    }

    /// <summary>
    /// Programı satırlarıyla ve üyesiyle birlikte okur.
    /// </summary>
    public AntrenmanProgrami? Getir(int programId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        AntrenmanProgrami? program = db
            .AntrenmanProgramlari.AsNoTracking()
            .Include(p => p.Uye)
            .Include(p => p.Satirlar)
            .FirstOrDefault(p => p.Id == programId);
        if (
            program != null
            && Yetki.AntrenorSuzgeci is int antrenorId
            && program.Uye.AntrenorId != antrenorId
        )
            return null;
        return program;
    }

    /// <summary>
    /// Üyenin bilgilerinden istemi kurar, modele gönderir, cevabı ve ayrıştırılan satırları kaydeder.
    /// </summary>
    /// <param name="uyeId">Program hazırlanacak üye.</param>
    /// <param name="seviye">Başlangıç, Orta ya da İleri.</param>
    /// <param name="haftalikGun">Haftada kaç gün çalışılacağı (2–6).</param>
    /// <param name="ekNot">Antrenörün modele ek isteği (ör. "dizinde sakatlık var"); boş olabilir.</param>
    /// <param name="iptal">Pencere kapanınca isteği kesmek için.</param>
    /// <returns>Kaydedilen programın Id'si.</returns>
    /// <exception cref="MetinUretilemediException">Model cevap veremediyse; hiçbir şey kaydedilmez.</exception>
    public async Task<int> UretAsync(
        int uyeId,
        string seviye,
        int haftalikGun,
        string? ekNot,
        CancellationToken iptal
    )
    {
        Yetki.Denetle(Yetki.ProgramIsleri, "Antrenman programı hazırlamak");
        if (!Seviyeler.Contains(seviye))
            throw new ArgumentException(
                "Seviye Başlangıç, Orta ya da İleri olmalı.",
                nameof(seviye)
            );
        haftalikGun = Math.Clamp(haftalikGun, 2, 6);

        Uye uye;
        VucutOlcumu? olcum;
        using (SporSalonuContext db = new SporSalonuContext())
        {
            uye = db.Uyeler.AsNoTracking().FirstOrDefault(u => u.Id == uyeId)
                ?? throw new ArgumentException("Üye bulunamadı.", nameof(uyeId));
            if (Yetki.AntrenorSuzgeci is int antrenorId && uye.AntrenorId != antrenorId)
                throw new UnauthorizedAccessException(
                    "Yalnız size bağlı üyelere program hazırlayabilirsiniz."
                );
            olcum = db
                .VucutOlcumleri.AsNoTracking()
                .Where(o => o.UyeId == uyeId)
                .OrderByDescending(o => o.Tarih)
                .FirstOrDefault();
        }

        string istem = IstemKur(uye, olcum, seviye, haftalikGun, ekNot, uretici.Yerel);
        string cevap = await uretici.UretAsync(istem, ProgramAyristirici.Sema, iptal);
        if (string.IsNullOrWhiteSpace(cevap))
            throw new MetinUretilemediException("Model boş cevap verdi. Bir kez daha deneyin.");

        AntrenmanProgrami program = new AntrenmanProgrami
        {
            UyeId = uye.Id,
            Hedef = uye.Hedef,
            Seviye = seviye,
            HaftalikGun = haftalikGun,
            Model = uretici.ModelAdi,
            Istem = istem,
            Cevap = cevap,
            Satirlar = ProgramAyristirici.Satirlar(cevap),
        };
        using (SporSalonuContext db = new SporSalonuContext())
        {
            db.AntrenmanProgramlari.Add(program);
            await db.SaveChangesAsync(CancellationToken.None);
        }
        return program.Id;
    }

    /// <summary>
    /// Antrenör programı gözden geçirip onaylar ya da onayı geri alır.
    /// </summary>
    public void OnayDegistir(int programId, bool onay)
    {
        Yetki.Denetle(Yetki.ProgramIsleri, "Programı onaylamak");
        using SporSalonuContext db = new SporSalonuContext();
        AntrenmanProgrami? program = db
            .AntrenmanProgramlari.Include(p => p.Uye)
            .FirstOrDefault(p => p.Id == programId);
        if (program == null)
            return;
        if (Yetki.AntrenorSuzgeci is int antrenorId && program.Uye.AntrenorId != antrenorId)
            throw new UnauthorizedAccessException("Bu üye size bağlı değil.");
        program.Onaylandi = onay;
        db.SaveChanges();
    }

    /// <summary>
    /// Modele gönderilen Türkçe istem. Kişisel bilgilerden yalnız yaş, cinsiyet ve ölçüler gider; ad, telefon
    /// ve e-posta hiç gönderilmez, sağlık notu yalnız yerel modele gider.
    /// </summary>
    /// <param name="saglikNotuEkle">Model yerelse <see langword="true"/>; API'de sağlık notu isteme konmaz.</param>
    public static string IstemKur(
        Uye uye,
        VucutOlcumu? olcum,
        string seviye,
        int haftalikGun,
        string? ekNot,
        bool saglikNotuEkle
    )
    {
        StringBuilder s = new StringBuilder();
        s.AppendLine("Bir spor salonunda deneyimli bir antrenörsün. Aşağıdaki üye için haftalık");
        s.AppendLine("bir ağırlık ve kondisyon programı hazırla. Cevabın tamamı Türkçe olsun.");
        s.AppendLine();
        s.AppendLine("Üye:");
        s.AppendLine($"- Yaş: {uye.Yas}");
        if (uye.Cinsiyet != Cinsiyet.Belirtilmedi)
            s.AppendLine($"- Cinsiyet: {(uye.Cinsiyet == Cinsiyet.Kadin ? "Kadın" : "Erkek")}");
        s.AppendLine($"- Hedef: {HedefAdi(uye.Hedef)}");
        s.AppendLine($"- Seviye: {seviye}");
        if (olcum != null)
        {
            s.Append(
                FormattableString.Invariant(
                    $"- Son ölçüm ({olcum.Tarih:dd.MM.yyyy}): boy {olcum.BoyCm:0} cm, kilo {olcum.KiloKg:0.#} kg, BMI {olcum.Bmi:0.#}"
                )
            );
            if (olcum.YagOrani is double yag)
                s.Append(FormattableString.Invariant($", yağ oranı %{yag:0.#}"));
            if (olcum.BelCm is double bel)
                s.Append(FormattableString.Invariant($", bel {bel:0} cm"));
            s.AppendLine();
        }
        else
            s.AppendLine("- Vücut ölçümü yok.");
        if (saglikNotuEkle && !string.IsNullOrWhiteSpace(uye.SaglikNotu))
            s.AppendLine($"- Sağlık notu: {uye.SaglikNotu.Trim()}");
        if (!string.IsNullOrWhiteSpace(ekNot))
            s.AppendLine($"- Antrenörün isteği: {ekNot.Trim()}");
        s.AppendLine();
        s.AppendLine("Kurallar:");
        s.AppendLine($"- Tam {haftalikGun} antrenman günü yaz; her günün bir odağı olsun.");
        s.AppendLine(
            "- Her günde 4–7 egzersiz; egzersiz adları salonda bilinen Türkçe adlar olsun."
        );
        s.AppendLine("- tekrar alanı \"8-12\" ya da \"30 sn\" gibi kısa yazılsın.");
        s.AppendLine("- Vücut ağırlığıyla ya da makinede yapılan egzersizde agirlikKg null olsun;");
        s.AppendLine("  serbest ağırlıkta seviyeye ve kiloya uygun başlangıç ağırlığı ver.");
        s.AppendLine(
            "- Sağlık notu varsa egzersizleri seçerken dikkate al, ona zarar verecek egzersizi koyma."
        );
        s.AppendLine(
            "- Program kâğıda basılıp üyeye verilir: not alanında, gün odağında ve egzersiz"
        );
        s.AppendLine(
            "  adında hiçbir hastalık, ilaç ya da sakatlık adı geçmesin. Gerekirse yalnız"
        );
        s.AppendLine("  \"sağlık durumunuza uygun\" gibi genel söyle.");
        s.AppendLine("- not alanında 2–3 cümlelik ısınma, beslenme ve ilerleme önerisi yaz.");
        return s.ToString();
    }

    /// <summary>
    /// Programı ekranda gösterilecek düz metne çevirir: satırlar varsa gün gün tablo, yoksa modelin cevabı.
    /// </summary>
    public static string Metin(AntrenmanProgrami program)
    {
        if (program.Satirlar.Count == 0)
            return ProgramAyristirici.Aciklama(program.Cevap);

        string[] odaklar = ProgramAyristirici
            .Aciklama(program.Cevap)
            .Split(Environment.NewLine)
            .ToArray();
        StringBuilder s = new StringBuilder();
        foreach (
            IGrouping<int, ProgramSatiri> gun in program
                .Satirlar.GroupBy(r => r.Gun)
                .OrderBy(g => g.Key)
        )
        {
            string baslik = odaklar.FirstOrDefault(o => o.StartsWith($"{gun.Key}. gün:"))
                ?? $"{gun.Key}. gün";
            s.AppendLine(baslik.ToUpper(turkce));
            foreach (ProgramSatiri r in gun.OrderBy(r => r.Sira))
            {
                string agirlik = r.AgirlikKg is double kg
                    ? " · " + kg.ToString("0.#", turkce) + " kg"
                    : "";
                s.AppendLine(
                    $"  {r.Sira}. {r.Egzersiz} — {r.Set} × {r.Tekrar}{agirlik} · {r.DinlenmeSn} sn dinlenme"
                );
            }
            s.AppendLine();
        }
        string? not = odaklar.LastOrDefault(o =>
            !System.Text.RegularExpressions.Regex.IsMatch(o, @"^\d+\. gün:")
        );
        if (!string.IsNullOrWhiteSpace(not))
            s.AppendLine("Not: " + not);
        return s.ToString().TrimEnd();
    }
}
