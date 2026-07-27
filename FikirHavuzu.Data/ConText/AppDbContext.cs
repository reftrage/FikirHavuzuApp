using FikirHavuzu.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FikirHavuzu.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // C# sınıflarımızı SQL tabloları ile eşleştiriyoruz
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Fikir> Fikirler { get; set; }
        public DbSet<Yetki> Yetkiler { get; set; }
        public DbSet<KullaniciYetki> KullaniciYetkileri { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Tablo isimlerini SQL'deki gibi birebir eşliyoruz
            modelBuilder.Entity<Kullanici>().ToTable("Kullanicilar");
            modelBuilder.Entity<Fikir>().ToTable("Fikirler");
            modelBuilder.Entity<Yetki>().ToTable("Yetkiler");
            modelBuilder.Entity<KullaniciYetki>().ToTable("KullaniciYetkileri");
        }
    }
}