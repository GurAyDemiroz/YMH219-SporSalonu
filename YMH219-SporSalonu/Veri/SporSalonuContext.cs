using Microsoft.EntityFrameworkCore;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Veri;

public class SporSalonuContext : DbContext
{
    public DbSet<Uye> Uyeler { get; set; }
    public DbSet<Antrenor> Antrenorler { get; set; }
    public DbSet<Paket> Paketler { get; set; }
    public DbSet<Uyelik> Uyelikler { get; set; }
    public DbSet<Odeme> Odemeler { get; set; }
    public DbSet<Giris> Girisler { get; set; }
    public DbSet<Dondurma> Dondurmalar { get; set; }
    public DbSet<VucutOlcumu> VucutOlcumleri { get; set; }
    public DbSet<AntrenmanProgrami> AntrenmanProgramlari { get; set; }
    public DbSet<ProgramSatiri> ProgramSatirlari { get; set; }
    public DbSet<TahminSonucu> TahminSonuclari { get; set; }
    public DbSet<Kullanici> Kullanicilar { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlite("Data Source=" + Ayarlar.VeritabaniYolu);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Enum'lar veritabanında sayı yerine adıyla saklanır.
        configurationBuilder.Properties<Enum>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Uye>().HasIndex(u => u.UyeNo).IsUnique();
        modelBuilder.Entity<Uye>().HasIndex(u => u.Telefon).IsUnique();

        modelBuilder
            .Entity<Uye>()
            .HasOne(u => u.Antrenor)
            .WithMany(a => a.Uyeler)
            .HasForeignKey(u => u.AntrenorId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder
            .Entity<Uyelik>()
            .HasOne(u => u.OncekiUyelik)
            .WithMany()
            .HasForeignKey(u => u.OncekiUyelikId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<Uyelik>()
            .HasOne(u => u.Paket)
            .WithMany(p => p.Uyelikler)
            .HasForeignKey(u => u.PaketId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<Giris>()
            .HasOne(g => g.Uyelik)
            .WithMany()
            .HasForeignKey(g => g.UyelikId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder
            .Entity<VucutOlcumu>()
            .HasOne(v => v.OlcenAntrenor)
            .WithMany()
            .HasForeignKey(v => v.OlcenAntrenorId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder
            .Entity<TahminSonucu>()
            .HasOne(t => t.Uyelik)
            .WithMany()
            .HasForeignKey(t => t.UyelikId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder
            .Entity<Kullanici>()
            .HasOne(k => k.Antrenor)
            .WithMany()
            .HasForeignKey(k => k.AntrenorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
