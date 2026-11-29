/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: VERİTABANI KÖPRÜSÜ (C# <-> SQL Server)
  BU DOSYA NE İŞE YARAR? (Data/AppDbContext.cs — C# İLE SQL SERVER ARASINDAKİ TERCÜMAN)
  -------------------------------------------------------------------------------------
  - SQL Server ayrı bir veritabanı programıdır (SQL dili konuşur). Sitemiz ise C# konuşur.
  - AppDbContext bu ikisi arasındaki TERCÜMAN / TELEFON HATTIDIR.
*/
using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Data
{
    // DbContext sınıfından miras alır (Entity Framework Core'un ana veritabanı sınıfı)
    public class AppDbContext : DbContext
    {
        // Program.cs'de tanımlanan SQL Server bağlantı ayarlarını (options) buraya alır
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSet<SınıfAdı> = "Bu C# sınıfını SQL Server'da bir TABLO olarak oluştur ve takip et" demektir.
        // Projemizde toplam 8 tablo var:
        public DbSet<Category> Categories => Set<Category>();                   // 1. Kategoriler tablosu
        public DbSet<City> Cities => Set<City>();                               // 2. İller tablosu
        public DbSet<District> Districts => Set<District>();                    // 3. İlçeler tablosu
        public DbSet<Property> Properties => Set<Property>();                   // 4. Ana Emlak İlanları tablosu
        public DbSet<Feature> Features => Set<Feature>();                       // 5. İlan Özellikleri tablosu
        public DbSet<PropertyFeature> PropertyFeatures => Set<PropertyFeature>(); // 6. İlan-Özellik eşleştirme tablosu
        public DbSet<Inquiry> Inquiries => Set<Inquiry>();                      // 7. Müşteri Talepleri tablosu
        public DbSet<AppUser> AppUsers => Set<AppUser>();                       // 8. Yöneticiler tablosu

        // OnModelCreating = Tablolar oluşturulurken aralarındaki İLİŞKİ (Foreign Key) kurallarını belirler
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Fiyat sütunu SQL Server'da decimal(18,2) yani kuruş hassasiyetli para birimi olsun
            modelBuilder.Entity<Property>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            // BİR İLANIN BİR KATEGORİSİ OLUR (1-Çok İlişki):
            // DeleteBehavior.Restrict = İçinde ilan olan bir kategoriyi yanlışlıkla silmeye izin verme!
            modelBuilder.Entity<Property>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Properties)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // BİR İLANIN BİR İLİ OLUR
            modelBuilder.Entity<Property>()
                .HasOne(p => p.City)
                .WithMany(c => c.Properties)
                .HasForeignKey(p => p.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            // BİR İLANIN BİR İLÇESİ OLUR
            modelBuilder.Entity<Property>()
                .HasOne(p => p.District)
                .WithMany(d => d.Properties)
                .HasForeignKey(p => p.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);

            // BİR İLÇE BİR İLE BAĞLIDIR (DeleteBehavior.Cascade = İl silinirse ilçeleri de silinir)
            modelBuilder.Entity<District>()
                .HasOne(d => d.City)
                .WithMany(c => c.Districts)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.Cascade);

            // İLAN <-> ÖZELLİK ÇOKA-ÇOK İLİŞKİSİ (Bir ilanın birden çok özelliği olabilir)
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

            // BİR MÜŞTERİ TALEBİ BİR İLANA BAĞLIDIR (İlan silinirse o ilana gelen talepler de silinir)
            modelBuilder.Entity<Inquiry>()
                .HasOne(i => i.Property)
                .WithMany(p => p.Inquiries)
                .HasForeignKey(i => i.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
