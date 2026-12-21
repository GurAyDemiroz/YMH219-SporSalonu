using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Moduller;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Veri;

namespace YMH219_SporSalonu;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Tercihler tercihler = Tercihler.Oku();
        Tema.Uygula(tercihler.Koyu);
        Vurgu.Uygula(tercihler.Renk);
        DevExpress.XtraEditors.Controls.Localizer.Active = new TurkceYerellestirici();
        VeritabaniniHazirla();
        using (GirisFormu giris = new GirisFormu())
            if (giris.ShowDialog() != DialogResult.OK)
                return;
        // Yazı boyutu girişten sonra uygulanır: giriş ekranı her kullanıcıda aynı boyutta açılır.
        YaziBoyutu.Uygula(tercihler.YaziBoyutu);
        Application.Run(new AnaForm());
    }

    /// <summary>
    /// Veritabanını oluşturur ya da bekleyen göçleri uygular; boşsa örnek veriyle doldurur.
    /// </summary>
    static void VeritabaniniHazirla()
    {
        using SporSalonuContext db = new SporSalonuContext();
        db.Database.Migrate();
        if (Ayarlar.OrnekVeriOlustur && !db.Uyeler.Any())
            OrnekVeri.Olustur(db);
        // Kullanıcı yoksa (yeni ya da eski veritabanı) en az ilk yönetici eklenir; yoksa kimse giriş yapamaz.
        if (!db.Kullanicilar.Any())
            OrnekVeri.KullanicilariOlustur(db, Ayarlar.OrnekVeriOlustur);
        // Dün açık bırakılan uygulamada değişmeyen durumlar (başlayan dondurma, biten üyelik) bugüne göre düzeltilir.
        UyelikServisi.DurumlariEsitle(db, DateTime.Today);
    }
}
