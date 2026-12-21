using System.Globalization;
using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Varliklar;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// Üyelik dondurma: hak sayacı, kurallar, dondurma kaydı ve erken bitirme.
/// </summary>
/// <remarks>
/// Kurallar <see cref="Denetle"/> metodunda, veritabanından bağımsızdır (turnikedeki Degerlendir gibi).
/// Dondurulan gün sayısı kadar üyeliğin bitişi uzar; dondurma erken biterse kullanılmayan gün hem bitişten
/// düşer hem de hakka geri döner.
/// </remarks>
public class DondurmaServisi
{
    private static readonly CultureInfo turkce = new CultureInfo("tr-TR");

    /// <summary>
    /// Dondurma en çok bu kadar gün sonrasından başlatılabilir.
    /// </summary>
    public const int EnFazlaIleriGun = 30;

    /// <summary>
    /// Üyeliğin dondurma hakkını ve açık dondurmasını okur.
    /// </summary>
    /// <returns>Üyelik yoksa <see langword="null"/>.</returns>
    public DondurmaHakki? HakkiGetir(int uyelikId)
    {
        using SporSalonuContext db = new SporSalonuContext();
        return HakkiOku(db, uyelikId, DateTime.Today);
    }

    /// <summary>
    /// Üyeliği <paramref name="baslangic"/> gününden başlayarak <paramref name="gun"/> gün dondurur.
    /// </summary>
    /// <param name="uyelikId">Dondurulacak üyelik.</param>
    /// <param name="baslangic">Dondurmanın ilk günü.</param>
    /// <param name="gun">Kaç gün (ilk ve son gün dahil).</param>
    /// <param name="neden">Hastalık, sakatlık, seyahat ya da diğer.</param>
    /// <param name="belgeVar">Rapor ya da belge getirildi mi.</param>
    /// <param name="aciklama">İsteğe bağlı not.</param>
    /// <returns>Hatalı alanın adı → hata mesajı. Boşsa dondurma kaydedilmiş, bitiş uzamıştır.</returns>
    /// <remarks>
    /// Başlangıç bugünse üyelik hemen "Donduruldu" olur; ileri bir günse durum o gün açılışta değişir
    /// (<see cref="UyelikServisi.DurumlariEsitle"/>). Dondurma ücretsizdir (Ucret = 0).
    /// </remarks>
    public Dictionary<string, string> Dondur(
        int uyelikId,
        DateTime baslangic,
        int gun,
        DondurmaNedeni neden,
        bool belgeVar,
        string? aciklama
    )
    {
        Yetki.Denetle(Yetki.UyeIsleri, "Üyelik dondurmak");
        DateTime bugun = DateTime.Today;
        baslangic = baslangic.Date;

        using SporSalonuContext db = new SporSalonuContext();
        DondurmaHakki? hak = HakkiOku(db, uyelikId, bugun);
        if (hak == null)
            return new Dictionary<string, string> { [""] = "Üyelik bulunamadı." };
        Dictionary<string, string> hatalar = Denetle(hak, baslangic, gun, bugun);
        if (hatalar.Count > 0)
            return hatalar;

        Uyelik uyelik = db.Uyelikler.First(u => u.Id == uyelikId);
        db.Dondurmalar.Add(
            new Dondurma
            {
                UyelikId = uyelikId,
                Baslangic = baslangic,
                Bitis = baslangic.AddDays(gun - 1),
                Neden = neden,
                BelgeVar = belgeVar,
                Ucret = 0,
                Aciklama = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim(),
            }
        );
        uyelik.Bitis = uyelik.Bitis.AddDays(gun);
        if (baslangic == bugun)
            uyelik.Durum = UyelikDurumu.Donduruldu;
        db.SaveChanges();
        return hatalar;
    }

    /// <summary>
    /// Açık dondurmayı bugünden itibaren bitirir: üye erken döndüyse ya da ileri tarihli dondurmadan vazgeçildiyse.
    /// </summary>
    /// <returns>Hata mesajı; başarılıysa <see langword="null"/>.</returns>
    /// <remarks>
    /// Henüz başlamamış ya da bugün başlamış dondurma bütünüyle silinir. Süren dondurmanın son günü dün olur.
    /// İki durumda da kullanılmayan gün sayısı kadar üyeliğin bitişi geri çekilir ve hak geri döner
    /// (hak, kayıtlı dondurma günlerinden hesaplandığı için ayrıca bir sayaç tutulmaz).
    /// </remarks>
    public string? Bitir(int dondurmaId)
    {
        Yetki.Denetle(Yetki.UyeIsleri, "Dondurmayı bitirmek");
        DateTime bugun = DateTime.Today;

        using SporSalonuContext db = new SporSalonuContext();
        Dondurma? dondurma = db
            .Dondurmalar.Include(d => d.Uyelik)
            .FirstOrDefault(d => d.Id == dondurmaId);
        if (dondurma == null)
            return "Dondurma kaydı bulunamadı.";
        if (dondurma.Bitis.Date < bugun)
            return "Bu dondurma zaten bitmiş.";

        Uyelik uyelik = dondurma.Uyelik;
        int kullanilmayan;
        if (dondurma.Baslangic.Date >= bugun)
        {
            kullanilmayan = dondurma.GunSayisi;
            db.Dondurmalar.Remove(dondurma);
        }
        else
        {
            kullanilmayan = (dondurma.Bitis.Date - bugun).Days + 1;
            dondurma.Bitis = bugun.AddDays(-1);
        }

        uyelik.Bitis = uyelik.Bitis.AddDays(-kullanilmayan);
        if (uyelik.Durum == UyelikDurumu.Donduruldu)
            uyelik.Durum = UyelikDurumu.Aktif;
        db.SaveChanges();
        return null;
    }

    /// <summary>
    /// Dondurma kuralları, sırayla: üyelik sürüyor mu, pakette hak var mı, açık dondurma var mı, gün sayısı,
    /// başlangıç günü, sonraki üyeliğe taşma. Bütün hatalar birlikte döner.
    /// </summary>
    /// <param name="hak">Üyeliğin dondurma durumu.</param>
    /// <param name="baslangic">İstenen ilk gün.</param>
    /// <param name="gun">İstenen gün sayısı.</param>
    /// <param name="bugun">Bugünün tarihi (sınamada sabit verilebilsin diye parametre).</param>
    /// <returns>Alan adı → mesaj; boşsa dondurma yapılabilir. Üyeliğin geneline ait hata boş anahtarla döner.</returns>
    public static Dictionary<string, string> Denetle(
        DondurmaHakki hak,
        DateTime baslangic,
        int gun,
        DateTime bugun
    )
    {
        Dictionary<string, string> hatalar = new Dictionary<string, string>();
        if (!hak.Suruyor)
        {
            hatalar[""] = "Biten ya da iptal edilen üyelik dondurulamaz.";
            return hatalar;
        }
        if (hak.ToplamGun == 0)
        {
            hatalar[""] = $"{hak.PaketAdi} paketinde dondurma hakkı yok.";
            return hatalar;
        }
        if (hak.AcikBaslangic != null && hak.AcikBitis != null)
        {
            hatalar[""] =
                $"Üyelik {Tarih(hak.AcikBaslangic.Value)} – {Tarih(hak.AcikBitis.Value)} arasında zaten dondurulmuş; "
                + "yeni dondurma için önce onu bitirin.";
            return hatalar;
        }
        if (hak.KalanGun == 0)
        {
            hatalar[""] = $"Dondurma hakkının hepsi ({hak.ToplamGun} gün) kullanıldı.";
            return hatalar;
        }

        if (gun < 1)
            hatalar[nameof(Dondurma.GunSayisi)] = "En az 1 gün dondurulabilir.";
        else if (gun > hak.KalanGun)
            hatalar[nameof(Dondurma.GunSayisi)] =
                $"Kalan dondurma hakkı {hak.KalanGun} gün ({hak.ToplamGun} günün {hak.KullanilanGun} günü kullanıldı).";

        if (baslangic < bugun)
            hatalar[nameof(Dondurma.Baslangic)] =
                "Dondurma geçmişe yazılamaz; bugün ya da sonraki bir gün seçin.";
        else if (baslangic > bugun.AddDays(EnFazlaIleriGun))
            hatalar[nameof(Dondurma.Baslangic)] =
                $"Dondurma en çok {EnFazlaIleriGun} gün sonrasından başlatılabilir.";
        else if (baslangic < hak.Baslangic.Date)
            hatalar[nameof(Dondurma.Baslangic)] =
                $"Üyelik {Tarih(hak.Baslangic)} tarihinde başlıyor; dondurma ondan önce başlayamaz.";
        else if (baslangic > hak.Bitis.Date)
            hatalar[nameof(Dondurma.Baslangic)] =
                $"Üyelik {Tarih(hak.Bitis)} tarihinde bitiyor; dondurma bitişten önce başlamalı.";

        if (hatalar.Count == 0 && hak.SonrakiBaslangic != null)
        {
            // Bitiş uzayınca sonraki üyelikle üst üste binmemeli.
            int enCok = (hak.SonrakiBaslangic.Value.Date - hak.Bitis.Date).Days - 1;
            if (gun > enCok)
                hatalar[nameof(Dondurma.GunSayisi)] =
                    enCok <= 0
                        ? $"Üyenin sonraki üyeliği {Tarih(hak.SonrakiBaslangic.Value)} tarihinde başlıyor; bitiş uzatılamaz."
                        : $"Üyenin sonraki üyeliği {Tarih(hak.SonrakiBaslangic.Value)} tarihinde başlıyor; "
                            + $"en çok {enCok} gün dondurulabilir.";
        }
        return hatalar;
    }

    /// <summary>
    /// Üyeliği, paketini, dondurmalarını ve sonraki üyeliğin başlangıcını okuyup <see cref="DondurmaHakki"/> kurar.
    /// </summary>
    private static DondurmaHakki? HakkiOku(SporSalonuContext db, int uyelikId, DateTime bugun)
    {
        Uyelik? uyelik = db
            .Uyelikler.AsNoTracking()
            .Include(u => u.Uye)
            .Include(u => u.Paket)
            .Include(u => u.Dondurmalar)
            .FirstOrDefault(u => u.Id == uyelikId);
        if (uyelik == null)
            return null;

        Dondurma? acik = uyelik
            .Dondurmalar.Where(d => d.Bitis.Date >= bugun)
            .OrderBy(d => d.Baslangic)
            .FirstOrDefault();
        DateTime? sonraki = db
            .Uyelikler.AsNoTracking()
            .Where(u =>
                u.UyeId == uyelik.UyeId
                && u.Id != uyelik.Id
                && u.Durum != UyelikDurumu.IptalEdildi
                && u.Baslangic > uyelik.Baslangic
            )
            .OrderBy(u => u.Baslangic)
            .Select(u => (DateTime?)u.Baslangic)
            .FirstOrDefault();

        return new DondurmaHakki
        {
            UyelikId = uyelik.Id,
            UyeMetni = $"{uyelik.Uye.Ad} {uyelik.Uye.Soyad} · {uyelik.Uye.UyeNo}",
            PaketAdi = uyelik.Paket.Ad,
            Suruyor = UyelikServisi.SuruyorMu(uyelik.Durum) && uyelik.Bitis.Date >= bugun,
            Baslangic = uyelik.Baslangic,
            Bitis = uyelik.Bitis,
            ToplamGun = uyelik.Paket.DondurmaHakkiGun,
            KullanilanGun = uyelik.Dondurmalar.Sum(d => d.GunSayisi),
            AcikDondurmaId = acik?.Id,
            AcikBaslangic = acik?.Baslangic,
            AcikBitis = acik?.Bitis,
            SonrakiBaslangic = sonraki,
        };
    }

    private static string Tarih(DateTime tarih)
    {
        return tarih.ToString("dd.MM.yyyy", turkce);
    }
}
