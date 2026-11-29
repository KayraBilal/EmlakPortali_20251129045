/*
  BU DOSYA NE İŞE YARAR? (Data/AppDbContext.cs — C# İLE SQL SERVER ARASINDAKİ TERCÜMAN)
  -------------------------------------------------------------------------------------
  - SQL Server, bilgisayarımızda çalışan ayrı bir veritabanı programıdır ve sadece SQL dili anlar.
  - Bizim sitemiz ise C# dili konuşan ayrı bir programdır. İkisi farklı diller konuştuğu için
    C# kodumuz tek başına gidip SQL Server'ın içinden veri alamaz.
  - İşte AppDbContext.cs bu ikisi arasındaki TERCÜMAN / TELEFON HATTIDIR:
    C# tarafı "Bana ilanları getir" dediğinde bunu SQL diline çevirip SQL Server'a sorar,
    gelen cevabı tekrar C#'a çevirip bize verir.
  - Aşağıdaki DbSet<...> satırları da tercümana "Veritabanındaki 8 tablomuz bunlardır" diye tanıtır.
  - En alttaki OnModelCreating kısmı ise tabloların birbirine nasıl bağlandığını (Foreign Key) belirler.
*/
using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<City> Cities => Set<City>();
        public DbSet<District> Districts => Set<District>();
        public DbSet<Property> Properties => Set<Property>();
        public DbSet<Feature> Features => Set<Feature>();
        public DbSet<PropertyFeature> PropertyFeatures => Set<PropertyFeature>();
        public DbSet<Inquiry> Inquiries => Set<Inquiry>();
        public DbSet<AppUser> AppUsers => Set<AppUser>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Property>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Property>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Properties)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Property>()
                .HasOne(p => p.City)
                .WithMany(c => c.Properties)
                .HasForeignKey(p => p.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Property>()
                .HasOne(p => p.District)
                .WithMany(d => d.Properties)
                .HasForeignKey(p => p.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<District>()
                .HasOne(d => d.City)
                .WithMany(c => c.Districts)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PropertyFeature>()
                .HasOne(pf => pf.Property)
                .WithMany(p => p.PropertyFeatures)
                .HasForeignKey(pf => pf.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PropertyFeature>()
                .HasOne(pf => pf.Feature)
                .WithMany(f => f.PropertyFeatures)
                .HasForeignKey(pf => pf.FeatureId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Inquiry>()
                .HasOne(i => i.Property)
                .WithMany(p => p.Inquiries)
                .HasForeignKey(i => i.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
