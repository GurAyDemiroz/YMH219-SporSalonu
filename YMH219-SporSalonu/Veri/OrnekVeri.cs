using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Veri;

/// <summary>
/// Boş veritabanını deneme verisiyle doldurur: paketler, antrenörler, üyeler ve her üyenin
/// son 18 aylık üyelik, ödeme, dondurma, giriş ve ölçüm kayıtları.
/// </summary>
/// <remarks>
/// Sabit tohum kullanıldığı için her çalıştırmada aynı veri üretilir; tarihler çalıştırılan güne
/// göre kaydırılır. Üyeliğin yenilenip yenilenmeyeceği bağlılığa, son 30 günün giriş sıklığına,
/// paket süresine, antrenöre ve borç durumuna göre belirlenir; tahmin modeli bu örüntüyü öğrenir.
/// </remarks>
public static class OrnekVeri
{
    private static readonly string[] kadinAdlari =
    {
        "Ayşe",
        "Fatma",
        "Zeynep",
        "Elif",
        "Merve",
        "Büşra",
        "Esra",
        "Selin",
        "Ece",
        "Derya",
        "Gamze",
        "Kübra",
        "İrem",
        "Melis",
        "Nur",
        "Sena",
        "Tuğba",
        "Yasemin",
        "Damla",
        "Ceren",
    };

    private static readonly string[] erkekAdlari =
    {
        "Mehmet",
        "Mustafa",
        "Ahmet",
        "Ali",
        "Hüseyin",
        "Emre",
        "Burak",
        "Can",
        "Murat",
        "Onur",
        "Serkan",
        "Oğuz",
        "Kerem",
        "Yusuf",
        "Furkan",
        "Eren",
        "Barış",
        "Tolga",
        "Umut",
        "Kaan",
    };

    private static readonly string[] soyadlar =
    {
        "Yılmaz",
        "Kaya",
        "Demir",
        "Şahin",
        "Çelik",
        "Yıldız",
        "Yıldırım",
        "Öztürk",
        "Aydın",
        "Özdemir",
        "Arslan",
        "Doğan",
        "Kılıç",
        "Aslan",
        "Çetin",
        "Kara",
        "Koç",
        "Kurt",
        "Özkan",
        "Şimşek",
        "Polat",
        "Erdem",
        "Güneş",
        "Aktaş",
        "Bulut",
        "Tekin",
        "Avcı",
        "Taş",
        "Korkmaz",
        "Ekinci",
    };

    private static readonly string[] saglikNotlari =
    {
        "Bel fıtığı, ağır squat yok",
        "Astım",
        "Sağ diz ameliyatı (2024)",
        "Yüksek tansiyon",
        "Omuz sakatlığı geçmişi",
        "Tip 2 diyabet",
    };

    private static Random rnd = new Random();

    // Telefon benzersizdir; aynı numara ikinci kez üretilirse yenisi denenir.
    private static readonly HashSet<string> uretilenTelefonlar = new HashSet<string>();
    private static DateTime bugun;

    public static void Olustur(SporSalonuContext db, int uyeSayisi = 300, int tohum = 2026)
    {
        rnd = new Random(tohum);
        uretilenTelefonlar.Clear();
        bugun = DateTime.Today;

        List<Paket> paketler = PaketleriOlustur();
        List<Antrenor> antrenorler = AntrenorleriOlustur();
        db.Paketler.AddRange(paketler);
        db.Antrenorler.AddRange(antrenorler);

        List<Uye> uyeler = new List<Uye>();
        for (int i = 0; i < uyeSayisi; i++)
            uyeler.Add(UyeOlustur(antrenorler));

        // Üye numarası kayıt sırasına göre verilir; Id de aynı sırada olsun diye açıkça atanır.
        uyeler = uyeler.OrderBy(u => u.KayitTarihi).ToList();
        for (int i = 0; i < uyeler.Count; i++)
        {
            uyeler[i].Id = i + 1;
            uyeler[i].UyeNo = "SS-" + (i + 1).ToString("0000");
        }

        foreach (Uye uye in uyeler)
        {
            double baglilik = Ortalama(rnd.NextDouble(), rnd.NextDouble());
            UyelikZinciriOlustur(uye, baglilik, paketler);
            OlcumleriOlustur(uye, baglilik, antrenorler);
        }

        db.Uyeler.AddRange(uyeler);
        db.SaveChanges();
    }

    private static List<Paket> PaketleriOlustur()
    {
        return new List<Paket>
        {
            new Paket
            {
                Ad = "Aylık",
                SureGun = 30,
                Fiyat = 1800,
            },
            new Paket
            {
                Ad = "3 Aylık",
                SureGun = 90,
                Fiyat = 4800,
                DondurmaHakkiGun = 15,
            },
            new Paket
            {
                Ad = "6 Aylık",
                SureGun = 180,
                Fiyat = 8400,
                PtSeansSayisi = 2,
                DondurmaHakkiGun = 30,
            },
            new Paket
            {
                Ad = "Yıllık",
                SureGun = 365,
                Fiyat = 14400,
                PtSeansSayisi = 4,
                DondurmaHakkiGun = 60,
            },
            new Paket
            {
                Ad = "10 Giriş Kartı",
                SureGun = 60,
                Fiyat = 1200,
                GirisHakki = 10,
            },
            new Paket
            {
                Ad = "Öğrenci Aylık",
                SureGun = 30,
                Fiyat = 1300,
            },
            new Paket
            {
                Ad = "PT Paketi (8 seans)",
                SureGun = 30,
                Fiyat = 6000,
                PtSeansSayisi = 8,
            },
            // Satıştan kalkmış paket: eski üyeliklerde görünür, yeni satışta seçilmez.
            new Paket
            {
                Ad = "Yaz Kampanyası 2025",
                SureGun = 60,
                Fiyat = 2500,
                Aktif = false,
            },
        };
    }

    /// <summary>
    /// İlk yöneticiyi ve (örnek veri açıksa) birer resepsiyon ve antrenör kullanıcısı ekler.
    /// </summary>
    /// <remarks>
    /// PIN'ler boş gelir: depo herkese açık olduğu için PIN yazılmaz, her kullanıcı ilk girişte kendi PIN'ini belirler.
    /// </remarks>
    public static void KullanicilariOlustur(SporSalonuContext db, bool ornekler)
    {
        db.Kullanicilar.Add(
            new Kullanici { AdSoyad = "Güray Demiröz", Rol = KullaniciRolu.Yonetici }
        );
        if (ornekler)
        {
            db.Kullanicilar.Add(
                new Kullanici { AdSoyad = "Elif Yıldız", Rol = KullaniciRolu.Resepsiyon }
            );
            Antrenor? antrenor = db.Antrenorler.OrderBy(a => a.Id).FirstOrDefault(a => a.Aktif);
            if (antrenor != null)
                db.Kullanicilar.Add(
                    new Kullanici
                    {
                        AdSoyad = antrenor.AdSoyad,
                        Rol = KullaniciRolu.Antrenor,
                        AntrenorId = antrenor.Id,
                    }
                );
        }
        db.SaveChanges();
    }

    private static List<Antrenor> AntrenorleriOlustur()
    {
        return new List<Antrenor>
        {
            new Antrenor
            {
                Ad = "Deniz",
                Soyad = "Acar",
                Telefon = "0532 410 22 18",
                Uzmanlik = "Fitness, kuvvet",
                SaatUcreti = 750,
            },
            new Antrenor
            {
                Ad = "Seda",
                Soyad = "Karaca",
                Telefon = "0545 318 77 02",
                Uzmanlik = "Pilates, esneklik",
                SaatUcreti = 700,
            },
            new Antrenor
            {
                Ad = "Volkan",
                Soyad = "Er",
                Telefon = "0507 902 15 64",
                Uzmanlik = "Vücut geliştirme",
                SaatUcreti = 800,
            },
            new Antrenor
            {
                Ad = "Gizem",
                Soyad = "Tunç",
                Telefon = "0553 276 40 91",
                Uzmanlik = "Kilo verme, beslenme",
                SaatUcreti = 700,
            },
            new Antrenor
            {
                Ad = "Hakan",
                Soyad = "Uslu",
                Telefon = "0538 664 13 25",
                Uzmanlik = "Fonksiyonel antrenman",
                SaatUcreti = 650,
                Aktif = false,
            },
        };
    }

    private static Uye UyeOlustur(List<Antrenor> antrenorler)
    {
        Uye uye = new Uye();

        double c = rnd.NextDouble();
        uye.Cinsiyet =
            c < 0.45 ? Cinsiyet.Kadin
            : c < 0.97 ? Cinsiyet.Erkek
            : Cinsiyet.Belirtilmedi;
        bool kadin =
            uye.Cinsiyet == Cinsiyet.Kadin
            || (uye.Cinsiyet == Cinsiyet.Belirtilmedi && rnd.Next(2) == 0);
        uye.Ad = Sec(kadin ? kadinAdlari : erkekAdlari);
        uye.Soyad = Sec(soyadlar);
        uye.Telefon = TelefonUret();

        // Yaş 17–60 arası, çoğunluk 20'li ve 30'lu yaşlarda.
        int yas = 17 + (int)(43 * Math.Pow(rnd.NextDouble(), 1.6));
        uye.DogumTarihi = bugun.AddYears(-yas).AddDays(-rnd.Next(365));

        if (rnd.NextDouble() < 0.7)
            uye.Eposta =
                Ascii(uye.Ad + "." + uye.Soyad).ToLowerInvariant()
                + rnd.Next(10, 99)
                + "@ornek.com";
        if (rnd.NextDouble() < 0.6)
        {
            uye.AcilKisi = Sec(kadin ? erkekAdlari : kadinAdlari) + " " + uye.Soyad;
            uye.AcilTelefon = TelefonUret();
        }
        if (rnd.NextDouble() < 0.1)
            uye.SaglikNotu = Sec(saglikNotlari);

        uye.Hedef = (UyeHedefi)rnd.Next(4);
        uye.KayitTarihi = bugun.AddDays(-rnd.Next(3, 540));

        // Üyelerin %60'ının sorumlu antrenörü var; ayrılan antrenör eski üyelerde kalabilir.
        if (rnd.NextDouble() < 0.6)
        {
            Antrenor antrenor = Sec(antrenorler.ToArray());
            if (antrenor.Aktif || uye.KayitTarihi < bugun.AddDays(-300))
                uye.Antrenor = antrenor;
        }

        return uye;
    }

    private static void UyelikZinciriOlustur(Uye uye, double baglilik, List<Paket> paketler)
    {
        DateTime baslangic = uye.KayitTarihi;
        Uyelik? onceki = null;

        while (baslangic <= bugun.AddDays(7))
        {
            Paket paket = PaketSec(uye, onceki, baslangic, paketler);
            Uyelik uyelik = new Uyelik
            {
                Paket = paket,
                OncekiUyelik = onceki,
                Baslangic = baslangic,
                Bitis = baslangic.AddDays(paket.SureGun - 1),
                KalanGiris = paket.GirisHakki,
                KalanPtSeans = paket.PtSeansSayisi,
                SatisTarihi = baslangic
                    .AddDays(-rnd.Next(0, 3))
                    .AddHours(9 + rnd.Next(12))
                    .AddMinutes(rnd.Next(60)),
                Fiyat = SatisFiyati(paket, baslangic),
            };
            // Yenileme önceden satılmış olabilir ama satış tarihi gelecekte olamaz.
            if (uyelik.SatisTarihi > DateTime.Now)
                uyelik.SatisTarihi = DateTime.Now.AddMinutes(-rnd.Next(30, 600));
            uye.Uyelikler.Add(uyelik);

            Dondurma? dondurma = DondurmaOlustur(uyelik, paket);
            bool kalacak = YenileyecekMi(uye, baglilik, paket);
            GirisleriOlustur(uye, uyelik, dondurma, baglilik, kalacak);
            bool borclu = OdemeleriOlustur(uyelik);

            // Üyeliklerin %2'si yarıda iptal edilir; ücret kısmen iade edilir ve zincir biter.
            if (uyelik.Baslangic < bugun.AddDays(-20) && rnd.NextDouble() < 0.02)
            {
                IptalEt(uyelik);
                return;
            }

            if (uyelik.Bitis >= bugun)
            {
                if (uyelik.Baslangic > bugun)
                    uyelik.Durum = UyelikDurumu.Bekliyor;
                else if (dondurma != null && dondurma.Baslangic <= bugun && dondurma.Bitis >= bugun)
                    uyelik.Durum = UyelikDurumu.Donduruldu;
                else
                    uyelik.Durum = UyelikDurumu.Aktif;
                return;
            }
            uyelik.Durum = UyelikDurumu.Bitti;

            // Borcu kalan üyenin yenileme olasılığı düşer.
            if (borclu && rnd.NextDouble() < 0.6)
                kalacak = false;

            if (!kalacak)
            {
                // Bırakanların bir kısmı süresi dolmuş kartla bir kez daha gelir.
                if (rnd.NextDouble() < 0.2)
                    RedGirisi(
                        uye,
                        null,
                        uyelik.Bitis.AddDays(rnd.Next(1, 8)),
                        "Üyelik süresi dolmuş"
                    );
                return;
            }

            onceki = uyelik;
            baslangic = uyelik.Bitis.AddDays(1 + (rnd.NextDouble() < 0.3 ? rnd.Next(1, 10) : 0));
            baglilik = Math.Clamp(baglilik + (rnd.NextDouble() - 0.5) * 0.15, 0, 1);
        }
    }

    private static Paket PaketSec(Uye uye, Uyelik? onceki, DateTime baslangic, List<Paket> paketler)
    {
        // Yenileyenlerin %70'i aynı paketle devam eder.
        if (onceki != null && onceki.Paket.Aktif && rnd.NextDouble() < 0.7)
            return onceki.Paket;

        Paket Bul(string ad) => paketler.First(p => p.Ad == ad);

        bool yazKampanyasi =
            baslangic >= new DateTime(2025, 6, 1) && baslangic <= new DateTime(2025, 8, 31);
        if (yazKampanyasi && rnd.NextDouble() < 0.4)
            return Bul("Yaz Kampanyası 2025");

        bool ogrenci = uye.Yas <= 24;
        var agirliklar = new (string ad, int agirlik)[]
        {
            ("Aylık", 35),
            ("3 Aylık", 22),
            ("6 Aylık", 10),
            ("Yıllık", 6),
            ("10 Giriş Kartı", 10),
            ("Öğrenci Aylık", ogrenci ? 25 : 0),
            ("PT Paketi (8 seans)", 5),
        };
        int toplam = agirliklar.Sum(a => a.agirlik);
        int r = rnd.Next(toplam);
        foreach (var a in agirliklar)
        {
            if (r < a.agirlik)
                return Bul(a.ad);
            r -= a.agirlik;
        }
        return Bul("Aylık");
    }

    /// <summary>
    /// Paketin verilen tarihteki satış fiyatı. Paketteki fiyat bugünün fiyatıdır; geriye doğru her ay ~%2,5 düşer.
    /// </summary>
    private static decimal SatisFiyati(Paket paket, DateTime tarih)
    {
        double ayFarki = (bugun - tarih).TotalDays / 30.0;
        double fiyat = (double)paket.Fiyat / Math.Pow(1.025, Math.Max(0, ayFarki));
        return Math.Round((decimal)fiyat / 50) * 50;
    }

    private static Dondurma? DondurmaOlustur(Uyelik uyelik, Paket paket)
    {
        if (paket.DondurmaHakkiGun == 0 || rnd.NextDouble() > 0.2)
            return null;

        int gun = rnd.Next(7, Math.Min(paket.DondurmaHakkiGun, 30) + 1);
        DateTime basla = uyelik.Baslangic.AddDays(rnd.Next(10, Math.Max(11, paket.SureGun - 20)));
        if (basla > bugun)
            return null;

        DondurmaNedeni neden = (DondurmaNedeni)rnd.Next(4);
        Dondurma dondurma = new Dondurma
        {
            Baslangic = basla,
            Bitis = basla.AddDays(gun - 1),
            Neden = neden,
            BelgeVar =
                (neden == DondurmaNedeni.Hastalik || neden == DondurmaNedeni.Sakatlik)
                && rnd.NextDouble() < 0.7,
            Aciklama = neden == DondurmaNedeni.Seyahat ? "Şehir dışı" : null,
        };
        uyelik.Dondurmalar.Add(dondurma);
        // Dondurulan gün sayısı kadar üyelik uzar.
        uyelik.Bitis = uyelik.Bitis.AddDays(dondurma.GunSayisi);
        return dondurma;
    }

    /// <summary>
    /// Üyeliğin yenilenip yenilenmeyeceğine bağlılık ve paket türüne göre karar verir.
    /// </summary>
    private static bool YenileyecekMi(Uye uye, double baglilik, Paket paket)
    {
        double skor = -1.6 + 3.4 * baglilik;
        if (paket.SureGun >= 90)
            skor += 0.4;
        if (paket.GirisHakki != null)
            skor -= 0.3;
        if (uye.Antrenor != null)
            skor += 0.35;
        if (uye.Yas >= 30)
            skor += 0.2;
        skor += (rnd.NextDouble() - 0.5) * 1.2;
        double olasilik = 1 / (1 + Math.Exp(-skor));
        return rnd.NextDouble() < olasilik;
    }

    private static void GirisleriOlustur(
        Uye uye,
        Uyelik uyelik,
        Dondurma? dondurma,
        double baglilik,
        bool kalacak
    )
    {
        double haftalik = 0.8 + 4.2 * baglilik;
        DateTime son = uyelik.Bitis < bugun ? uyelik.Bitis : bugun;
        double toplamGun = (uyelik.Bitis - uyelik.Baslangic).TotalDays + 1;

        for (DateTime gun = uyelik.Baslangic; gun <= son; gun = gun.AddDays(1))
        {
            if (dondurma != null && gun >= dondurma.Baslangic && gun <= dondurma.Bitis)
                continue;

            // Bırakacak üyenin girişleri son haftalarda giderek seyrekleşir.
            double ilerleme = (gun - uyelik.Baslangic).TotalDays / toplamGun;
            double carpan = kalacak ? 1.0 : Math.Max(0.15, 1.0 - 1.2 * Math.Max(0, ilerleme - 0.3));
            if (gun.DayOfWeek == DayOfWeek.Sunday)
                carpan *= 0.5;

            if (rnd.NextDouble() >= haftalik / 7 * carpan)
                continue;

            DateTime giris = gun.Add(GirisSaati());
            if (giris > DateTime.Now)
                continue;

            if (uyelik.KalanGiris == 0)
            {
                RedGirisi(uye, uyelik, giris, "Giriş hakkı bitmiş");
                return;
            }

            DateTime? cikis = giris.AddMinutes(rnd.Next(40, 121));
            if (cikis > DateTime.Now)
                cikis = null; // hâlâ salonda

            uye.Girisler.Add(
                new Giris
                {
                    Uyelik = uyelik,
                    GirisZamani = giris,
                    CikisZamani = cikis,
                    Sonuc = GirisSonucu.Kabul,
                    Yontem = rnd.NextDouble() < 0.6 ? GirisYontemi.QR : GirisYontemi.Elle,
                }
            );

            if (uyelik.KalanGiris != null)
                uyelik.KalanGiris--;
            if (uyelik.KalanPtSeans > 0 && rnd.NextDouble() < 0.25)
                uyelik.KalanPtSeans--;
        }
    }

    private static void RedGirisi(Uye uye, Uyelik? uyelik, DateTime zaman, string neden)
    {
        if (zaman > DateTime.Now)
            return;
        uye.Girisler.Add(
            new Giris
            {
                Uyelik = uyelik,
                GirisZamani = zaman,
                Sonuc = GirisSonucu.Red,
                RedNedeni = neden,
                Yontem = GirisYontemi.Elle,
            }
        );
    }

    /// <summary>
    /// Rastgele giriş saati üretir: akşam yoğun, sabah orta, öğlen seyrek.
    /// </summary>
    private static TimeSpan GirisSaati()
    {
        double r = rnd.NextDouble();
        int saat =
            r < 0.5 ? rnd.Next(17, 22)
            : r < 0.85 ? rnd.Next(6, 10)
            : rnd.Next(11, 16);
        return new TimeSpan(saat, rnd.Next(60), rnd.Next(60));
    }

    /// <summary>
    /// Üyeliğin ödemelerini oluşturur.
    /// </summary>
    /// <returns>Üyenin bu üyelikten borcu kaldıysa <see langword="true"/>.</returns>
    private static bool OdemeleriOlustur(Uyelik uyelik)
    {
        OdemeYontemi yontem = YontemSec();

        // %75 peşin, %25 iki taksit; ikinci taksit 15–30 gün sonra, bir kısmı hiç ödenmez.
        if (rnd.NextDouble() < 0.75)
        {
            uyelik.Odemeler.Add(
                new Odeme
                {
                    Tutar = uyelik.Fiyat,
                    Tarih = uyelik.SatisTarihi,
                    Yontem = yontem,
                }
            );
            return false;
        }

        decimal ilk = Math.Round(uyelik.Fiyat / 2 / 50) * 50;
        uyelik.Odemeler.Add(
            new Odeme
            {
                Tutar = ilk,
                Tarih = uyelik.SatisTarihi,
                Yontem = yontem,
                Aciklama = "1. taksit",
            }
        );

        DateTime ikinciTarih = uyelik.SatisTarihi.AddDays(rnd.Next(15, 31));
        if (ikinciTarih > DateTime.Now || rnd.NextDouble() < 0.12)
            return true;

        uyelik.Odemeler.Add(
            new Odeme
            {
                Tutar = uyelik.Fiyat - ilk,
                Tarih = ikinciTarih,
                Yontem = YontemSec(),
                Aciklama = "2. taksit",
            }
        );
        return false;
    }

    private static OdemeYontemi YontemSec()
    {
        double r = rnd.NextDouble();
        return r < 0.55 ? OdemeYontemi.Kart
            : r < 0.85 ? OdemeYontemi.Nakit
            : OdemeYontemi.Havale;
    }

    private static void IptalEt(Uyelik uyelik)
    {
        uyelik.Durum = UyelikDurumu.IptalEdildi;
        uyelik.IptalNedeni = Sec(
            new[] { "Taşınma", "Sağlık sorunu", "Memnuniyetsizlik", "Maddi sebep" }
        );

        DateTime iptalTarihi = uyelik.Baslangic.AddDays(rnd.Next(5, 20));
        decimal odenen = uyelik.Odemeler.Sum(o => o.Tutar);
        decimal iade = Math.Round(odenen * 0.5m / 50) * 50;
        if (iade > 0 && iptalTarihi <= DateTime.Now)
            uyelik.Odemeler.Add(
                new Odeme
                {
                    Tutar = iade,
                    Tarih = iptalTarihi,
                    Yontem = OdemeYontemi.Havale,
                    Tur = OdemeTuru.Iade,
                    Aciklama = "İptal iadesi",
                }
            );
    }

    /// <summary>
    /// Üyelerin yarısı için vücut ölçümleri oluşturur: kayıtta bir kez, üyelik sürdükçe 4–7 haftada bir.
    /// </summary>
    private static void OlcumleriOlustur(Uye uye, double baglilik, List<Antrenor> antrenorler)
    {
        if (rnd.NextDouble() > 0.5 || uye.Uyelikler.Count == 0)
            return;

        bool kadin = uye.Cinsiyet == Cinsiyet.Kadin;
        double boy = kadin ? rnd.Next(155, 176) : rnd.Next(167, 191);
        double bmi = 20 + rnd.NextDouble() * 12;
        double kilo = Math.Round(bmi * (boy / 100) * (boy / 100), 1);
        double yag = kadin ? 24 + rnd.NextDouble() * 14 : 14 + rnd.NextDouble() * 14;
        double kas = kilo * (kadin ? 0.33 : 0.40);
        double bel = kadin ? 68 + (bmi - 20) * 2.2 : 78 + (bmi - 20) * 2.3;

        // Aylık değişim hedefe ve bağlılığa göre belirlenir.
        double kiloAylik = uye.Hedef switch
        {
            UyeHedefi.KiloVerme => -1.2 * baglilik,
            UyeHedefi.KasKazanma => 0.5 * baglilik,
            UyeHedefi.Kondisyon => -0.4 * baglilik,
            _ => -0.1,
        };
        double yagAylik = uye.Hedef == UyeHedefi.KasKazanma ? -0.3 * baglilik : -0.6 * baglilik;

        DateTime sonGun = uye.Uyelikler.Max(u => u.Bitis);
        if (sonGun > bugun)
            sonGun = bugun;

        for (
            DateTime tarih = uye.KayitTarihi;
            tarih <= sonGun;
            tarih = tarih.AddDays(rnd.Next(28, 50))
        )
        {
            uye.Olcumler.Add(
                new VucutOlcumu
                {
                    OlcenAntrenor = uye.Antrenor
                        ?? (rnd.NextDouble() < 0.5 ? antrenorler[rnd.Next(4)] : null),
                    Tarih = tarih,
                    KiloKg = Math.Round(kilo, 1),
                    BoyCm = boy,
                    YagOrani = Math.Round(yag, 1),
                    KasKutlesiKg = Math.Round(kas, 1),
                    BelCm = Math.Round(bel, 1),
                    KalcaCm = Math.Round(bel * (kadin ? 1.35 : 1.18), 1),
                    GogusCm =
                        rnd.NextDouble() < 0.7 ? Math.Round(bel * (kadin ? 1.2 : 1.25), 1) : null,
                    KolCm =
                        rnd.NextDouble() < 0.7
                            ? Math.Round(kilo * 0.38 + (kadin ? 0 : 4), 1)
                            : null,
                }
            );

            double ay = rnd.Next(28, 50) / 30.0;
            kilo += (kiloAylik + (rnd.NextDouble() - 0.5) * 0.8) * ay;
            yag = Math.Max(8, yag + (yagAylik + (rnd.NextDouble() - 0.5) * 0.6) * ay);
            kas += (uye.Hedef == UyeHedefi.KasKazanma ? 0.35 * baglilik : 0.05) * ay;
            bel += kiloAylik * 0.8 * ay;
        }
    }

    private static T Sec<T>(T[] dizi)
    {
        return dizi[rnd.Next(dizi.Length)];
    }

    private static double Ortalama(double a, double b)
    {
        return (a + b) / 2;
    }

    private static string TelefonUret()
    {
        string telefon;
        do
        {
            telefon =
                "05"
                + rnd.Next(30, 56)
                + " "
                + rnd.Next(100, 1000)
                + " "
                + rnd.Next(10, 100)
                + " "
                + rnd.Next(10, 100);
        } while (!uretilenTelefonlar.Add(telefon));
        return telefon;
    }

    /// <summary>
    /// E-posta adresinde kullanmak için Türkçe harfleri ASCII karşılıklarına çevirir.
    /// </summary>
    private static string Ascii(string metin)
    {
        return metin
            .Replace("ç", "c")
            .Replace("Ç", "C")
            .Replace("ğ", "g")
            .Replace("Ğ", "G")
            .Replace("ı", "i")
            .Replace("İ", "I")
            .Replace("ö", "o")
            .Replace("Ö", "O")
            .Replace("ş", "s")
            .Replace("Ş", "S")
            .Replace("ü", "u")
            .Replace("Ü", "U");
    }
}
