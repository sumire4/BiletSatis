using BiletSatis.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BiletSatis.Data;

public class BiletSatisContext : DbContext
{
    public DbSet<Firma> Firmalar => Set<Firma>();
    public DbSet<Sehir> Sehirler => Set<Sehir>();
    public DbSet<Otobus> Otobusler => Set<Otobus>();
    public DbSet<Sefer> Seferler => Set<Sefer>();
    public DbSet<Yolcu> Yolcular => Set<Yolcu>();
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<Bilet> Biletler => Set<Bilet>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=biletsatis.db");

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<StandartOtobus>();
        mb.Entity<VipOtobus>();
        mb.Entity<Bilet>()
        .HasIndex(b => new { b.SeferId, b.KoltukNo })
        .IsUnique()
        .HasFilter("\"Durum\" = 0");   // sadece satılmış (aktif) biletler için benzersiz

        // Sefer -> Sehir iki ilişki var, silme zinciri oluşmasın
        mb.Entity<Sefer>().HasOne(s => s.KalkisSehir).WithMany()
          .HasForeignKey(s => s.KalkisSehirId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<Sefer>().HasOne(s => s.VarisSehir).WithMany()
          .HasForeignKey(s => s.VarisSehirId).OnDelete(DeleteBehavior.Restrict);

        // Örnek veri
        mb.Entity<Sehir>().HasData(
            new Sehir { Id = 1, Ad = "İstanbul" },
            new Sehir { Id = 2, Ad = "Ankara" },
            new Sehir { Id = 3, Ad = "İzmir" },
            new Sehir { Id = 4, Ad = "Antalya" });

        mb.Entity<Firma>().HasData(
            new Firma { Id = 1, Ad = "Demo Turizm", Telefon = "0312 000 00 00" });
    }
}