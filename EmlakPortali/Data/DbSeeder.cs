/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: VERİTABANI KÖPRÜSÜ (C# <-> SQL Server)
  BU DOSYA NE İŞE YARAR? (Data/DbSeeder.cs — BOŞ VERİTABANINA İLK VERİLERİ EKEN DOSYA)
  ------------------------------------------------------------------------------------
  Proje başka bir bilgisayarda (örneğin okul laboratuvarında) ilk kez açıldığında veritabanı
  bomboş oluşur; içinde ne bir ilan vardır ne de admin / 123456 hesabı. Bu dosya olmasaydı
  giriş ekranında "Böyle bir kullanıcı yok" hatası alır, içeri bile giremezdik.
  - DbSeeder.cs proje açılırken otomatik çalışır:
    1) Tablolar henüz yoksa Migration'ları çalıştırıp SQL Server tablolarını kurar.
    2) Tablolar boşsa içine hazır admin/editor hesaplarını (123456), 5 kategoriyi,
       4 il / 13 ilçeyi, 9 özelliği, 6 örnek emlak ilanını ve 3 müşteri mesajını doldurur.
    3) Zaten doluysa hiçbir şeye dokunmaz, geçer. (Seed = tohum ekmek demektir.)
*/
using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Veritabanı ve tabloları Migration üzerinden otomatik oluştur
            await context.Database.MigrateAsync();

            // 1. Yönetici Kullanıcıları (Cookie Oturum ve Yetkilendirme)
            if (!await context.AppUsers.AnyAsync())
            {
                context.AppUsers.AddRange(
                    new AppUser
                    {
                        FullName = "Bilal Şafak (20251129045)",
                        Username = "admin",
                        Email = "admin@emlakportali.com",
                        PasswordHash = "123456",
                        Role = "Admin",
                        Phone = "0532 202 50 45",
                        IsActive = true
                    },
                    new AppUser
                    {
                        FullName = "Selin Kaya (Portföy Yöneticisi)",
                        Username = "editor",
                        Email = "editor@emlakportali.com",
                        PasswordHash = "123456",
                        Role = "Editor",
                        Phone = "0544 309 13 30",
                        IsActive = true
                    }
                );
                await context.SaveChangesAsync();
            }

            // 2. Emlak Kategorileri
            if (!await context.Categories.AnyAsync())
            {
                context.Categories.AddRange(
                    new Category { Name = "Konut / Daire", Description = "Apartman dairesi, rezidans ve dubleks konut ilanları", IconClass = "bi-buildings", IsActive = true },
                    new Category { Name = "Müstakil Villa", Description = "Bahçeli, havuzlu lüks müstakil villa ve yalı portföyü", IconClass = "bi-house-heart", IsActive = true },
                    new Category { Name = "Ticari / İş Yeri", Description = "Plaza katı, ofis, cadde mağazası ve dükkan ilanları", IconClass = "bi-shop", IsActive = true },
                    new Category { Name = "Arsa & Arazi", Description = "Konut/ticari imarlı arsa, tarla ve yatırım arazileri", IconClass = "bi-map", IsActive = true },
                    new Category { Name = "Yazlık & Turistik", Description = "Sezonluk veya satılık sahil evleri ve butik tesisler", IconClass = "bi-sun", IsActive = true }
                );
                await context.SaveChangesAsync();
            }

            // 3. İller ve İlçeler (AJAX İl-İlçe testi için zengin veri)
            if (!await context.Cities.AnyAsync())
            {
                var istanbul = new City { Name = "İstanbul", PlateCode = 34 };
                var ankara = new City { Name = "Ankara", PlateCode = 6 };
                var izmir = new City { Name = "İzmir", PlateCode = 35 };
                var antalya = new City { Name = "Antalya", PlateCode = 7 };

                context.Cities.AddRange(istanbul, ankara, izmir, antalya);
                await context.SaveChangesAsync();

                context.Districts.AddRange(
                    new District { Name = "Kadıköy", CityId = istanbul.Id },
                    new District { Name = "Beşiktaş", CityId = istanbul.Id },
                    new District { Name = "Sarıyer", CityId = istanbul.Id },
                    new District { Name = "Ataşehir", CityId = istanbul.Id },
                    new District { Name = "Çankaya", CityId = ankara.Id },
                    new District { Name = "Gölbaşı", CityId = ankara.Id },
                    new District { Name = "Yenimahalle", CityId = ankara.Id },
                    new District { Name = "Çeşme", CityId = izmir.Id },
                    new District { Name = "Karşıyaka", CityId = izmir.Id },
                    new District { Name = "Urla", CityId = izmir.Id },
                    new District { Name = "Muratpaşa", CityId = antalya.Id },
                    new District { Name = "Kaş", CityId = antalya.Id },
                    new District { Name = "Konyaaltı", CityId = antalya.Id }
                );
                await context.SaveChangesAsync();
            }

            // 4. İlan Özellikleri (İç / Dış / Konum)
            if (!await context.Features.AnyAsync())
            {
                context.Features.AddRange(
                    new Feature { Name = "Kapalı Otopark", IconClass = "bi-p-square", GroupName = "Dış Özellikler" },
                    new Feature { Name = "7/24 Güvenlik & Kamera", IconClass = "bi-shield-check", GroupName = "Dış Özellikler" },
                    new Feature { Name = "Açık / Kapalı Yüzme Havuzu", IconClass = "bi-water", GroupName = "Dış Özellikler" },
                    new Feature { Name = "Asansör", IconClass = "bi-arrow-down-up", GroupName = "Dış Özellikler" },
                    new Feature { Name = "Akıllı Ev Sistemi", IconClass = "bi-cpu", GroupName = "İç Özellikler" },
                    new Feature { Name = "Ebeveyn Banyosu & Giyinme Odası", IconClass = "bi-door-open", GroupName = "İç Özellikler" },
                    new Feature { Name = "Geniş Teras / Balkon", IconClass = "bi-brightness-alt-high", GroupName = "İç Özellikler" },
                    new Feature { Name = "Krediye Uygun (Kat Mülkiyetli)", IconClass = "bi-bank", GroupName = "Finans & Tapu" },
                    new Feature { Name = "Metro ve Toplu Taşımaya Yakın", IconClass = "bi-train-front", GroupName = "Konum" }
                );
                await context.SaveChangesAsync();
            }

            // 5. Örnek Emlak İlanları ve Müşteri Talepleri
            if (!await context.Properties.AnyAsync())
            {
                var cats = await context.Categories.ToListAsync();
                var cities = await context.Cities.Include(c => c.Districts).ToListAsync();
                var features = await context.Features.ToListAsync();

                var ist = cities.First(c => c.Name == "İstanbul");
                var ank = cities.First(c => c.Name == "Ankara");
                var izm = cities.First(c => c.Name == "İzmir");
                var ant = cities.First(c => c.Name == "Antalya");

                var propList = new List<Property>
                {
                    new Property
                    {
                        ListingCode = "EML-2610-1045",
                        Title = "Bağdat Caddesi Yürüme Mesafesinde Balkonlu Lüks 3+1 Daire",
                        Description = "Suadiye sahiline ve Bağdat Caddesi'ne yalnızca 4 dakika yürüme mesafesinde, sıfır binada akıllı ev sistemli, çift banyolu ve kapalı otoparklı geniş 3+1 daire.",
                        Price = 16850000m,
                        ListingType = "Satılık",
                        SquareMeters = 155,
                        RoomCount = "3+1",
                        BuildingAge = 0,
                        FloorNumber = "5. Kat",
                        HeatingType = "Yerden Isıtma",
                        Address = "Suadiye Mah. Kazım Özalp Sok. No:14 Kadıköy / İstanbul",
                        ImageUrl = "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?auto=format&fit=crop&w=900&q=80",
                        AgentName = "Bilal Şafak",
                        AgentPhone = "0532 202 50 45",
                        IsFeatured = true,
                        IsActive = true,
                        CategoryId = cats[0].Id,
                        CityId = ist.Id,
                        DistrictId = ist.Districts.First(d => d.Name == "Kadıköy").Id,
                        CreatedAt = DateTime.Now.AddDays(-5)
                    },
                    new Property
                    {
                        ListingCode = "EML-2610-2089",
                        Title = "Sarıyer Zekeriyaköy'de Müstakil Havuzlu 5+2 Köşe Villa",
                        Description = "Orman manzaralı 650 m² bahçe payına sahip, özel ısıtmalı yüzme havuzlu, şömineli ve 7/24 güvenlikli prestijli sitede satılık ultra lüks müstakil villa.",
                        Price = 42500000m,
                        ListingType = "Satılık",
                        SquareMeters = 360,
                        RoomCount = "5+2",
                        BuildingAge = 2,
                        FloorNumber = "Müstakil Tripleks",
                        HeatingType = "Yerden Isıtma + VRV",
                        Address = "Zekeriyaköy Mah. Kilyos Cad. Orman Evleri No:8 Sarıyer / İstanbul",
                        ImageUrl = "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?auto=format&fit=crop&w=900&q=80",
                        AgentName = "Bilal Şafak",
                        AgentPhone = "0532 202 50 45",
                        IsFeatured = true,
                        IsActive = true,
                        CategoryId = cats[1].Id,
                        CityId = ist.Id,
                        DistrictId = ist.Districts.First(d => d.Name == "Sarıyer").Id,
                        CreatedAt = DateTime.Now.AddDays(-4)
                    },
                    new Property
                    {
                        ListingCode = "EML-2610-3112",
                        Title = "Ataşehir Finans Merkezi Karşısında Kurumsal Kiralık Plaza Katı",
                        Description = "İstanbul Finans Merkezi'ne komşu A+ plazada, hazır toplantı odaları, fiber altyapı ve 6 araçlık tahsisli kapalı otopark alanına sahip kurumsal ofis katı.",
                        Price = 145000m,
                        ListingType = "Kiralık",
                        SquareMeters = 280,
                        RoomCount = "6+2 Ofis Bölmesi",
                        BuildingAge = 3,
                        FloorNumber = "14. Kat",
                        HeatingType = "Merkezi VRV İklimlendirme",
                        Address = "Barbaros Mah. Mor Sümbül Sok. Finans Kule Ataşehir / İstanbul",
                        ImageUrl = "https://images.unsplash.com/photo-1497366216548-37526070297c?auto=format&fit=crop&w=900&q=80",
                        AgentName = "Selin Kaya",
                        AgentPhone = "0544 309 13 30",
                        IsFeatured = true,
                        IsActive = true,
                        CategoryId = cats[2].Id,
                        CityId = ist.Id,
                        DistrictId = ist.Districts.First(d => d.Name == "Ataşehir").Id,
                        CreatedAt = DateTime.Now.AddDays(-3)
                    },
                    new Property
                    {
                        ListingCode = "EML-2610-4051",
                        Title = "Çankaya Oran'da Panoramik Şehir Manzaralı 4+1 Rezidans",
                        Description = "Ankara Çankaya Oran bölgesinde sosyal tesisli, kapalı yüzme havuzlu ve geniş cam teraslı hemen taşınmaya hazır 4+1 lüks rezidans dairesi.",
                        Price = 11200000m,
                        ListingType = "Satılık",
                        SquareMeters = 195,
                        RoomCount = "4+1",
                        BuildingAge = 1,
                        FloorNumber = "18. Kat",
                        HeatingType = "Merkezi (Pay Ölçer)",
                        Address = "Oran Mah. Turan Güneş Bulvarı No:92 Çankaya / Ankara",
                        ImageUrl = "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?auto=format&fit=crop&w=900&q=80",
                        AgentName = "Bilal Şafak",
                        AgentPhone = "0532 202 50 45",
                        IsFeatured = true,
                        IsActive = true,
                        CategoryId = cats[0].Id,
                        CityId = ank.Id,
                        DistrictId = ank.Districts.First(d => d.Name == "Çankaya").Id,
                        CreatedAt = DateTime.Now.AddDays(-2)
                    },
                    new Property
                    {
                        ListingCode = "EML-2610-5098",
                        Title = "İzmir Urla Kuşçular'da %20 Konut İmarlı Köşe Yatırım Arsası",
                        Description = "Urla Bağ Yolu üzerinde, elektrik ve su altyapısı sınırında, müstakil taş villa yapımına uygun müstakil tapulu 1.250 m² köşe parsel arsa.",
                        Price = 14900000m,
                        ListingType = "Satılık",
                        SquareMeters = 1250,
                        RoomCount = "Arsa Parseli",
                        BuildingAge = 0,
                        FloorNumber = "Zemin / Müstakil",
                        HeatingType = "Yok",
                        Address = "Kuşçular Mah. Bağ Yolu Mevkii 142 Ada 8 Parsel Urla / İzmir",
                        ImageUrl = "https://images.unsplash.com/photo-1500382017468-9049fed747ef?auto=format&fit=crop&w=900&q=80",
                        AgentName = "Selin Kaya",
                        AgentPhone = "0544 309 13 30",
                        IsFeatured = false,
                        IsActive = true,
                        CategoryId = cats[3].Id,
                        CityId = izm.Id,
                        DistrictId = izm.Districts.First(d => d.Name == "Urla").Id,
                        CreatedAt = DateTime.Now.AddDays(-1)
                    },
                    new Property
                    {
                        ListingCode = "EML-2610-6140",
                        Title = "Antalya Kaş Kalkan'da Sonsuzluk Havuzlu Deniz Manzaralı Taş Villa",
                        Description = "Kalkan koyuna hakim konumda, tam eşyalı, yüksek kira getirili turizm ruhsatına uygun 4 yatak odalı özel tasarım yazlık taş villa.",
                        Price = 24750000m,
                        ListingType = "Satılık",
                        SquareMeters = 240,
                        RoomCount = "4+1",
                        BuildingAge = 1,
                        FloorNumber = "Dubleks",
                        HeatingType = "Klima + Yerden Isıtma",
                        Address = "Kalkan Mah. Kalamar Yolu Sok. No:21 Kaş / Antalya",
                        ImageUrl = "https://images.unsplash.com/photo-1613977257363-707ba9348227?auto=format&fit=crop&w=900&q=80",
                        AgentName = "Bilal Şafak",
                        AgentPhone = "0532 202 50 45",
                        IsFeatured = true,
                        IsActive = true,
                        CategoryId = cats[4].Id,
                        CityId = ant.Id,
                        DistrictId = ant.Districts.First(d => d.Name == "Kaş").Id,
                        CreatedAt = DateTime.Now
                    }
                };

                context.Properties.AddRange(propList);
                await context.SaveChangesAsync();

                // İlanlara özellik bağla
                foreach (var prop in propList)
                {
                    foreach (var feat in features.Take(5))
                    {
                        context.PropertyFeatures.Add(new PropertyFeature
                        {
                            PropertyId = prop.Id,
                            FeatureId = feat.Id
                        });
                    }
                }
                await context.SaveChangesAsync();

                // Örnek Müşteri Talepleri
                context.Inquiries.AddRange(
                    new Inquiry
                    {
                        FullName = "Ahmet Demir",
                        Email = "ahmet.demir@ornekmail.com",
                        Phone = "0533 411 22 33",
                        Message = "Suadiye 3+1 daire ilanı için bu Cumartesi saat 14:00'te yerinde görme randevusu oluşturabilir miyiz?",
                        PropertyId = propList[0].Id,
                        IsRead = false,
                        CreatedAt = DateTime.Now.AddHours(-6)
                    },
                    new Inquiry
                    {
                        FullName = "Zeynep Yılmaz",
                        Email = "zeynep.yilmaz@kurumsal.com",
                        Phone = "0542 889 10 20",
                        Message = "Ataşehir kiralık ofis katı için yıllık peşin ödemede kira indirimi uygulanıyor mu? Detaylı bilgi rica ederim.",
                        PropertyId = propList[2].Id,
                        IsRead = false,
                        CreatedAt = DateTime.Now.AddHours(-2)
                    },
                    new Inquiry
                    {
                        FullName = "Murat Özkan",
                        Email = "murat.ozkan@yatirim.com",
                        Phone = "0530 912 44 55",
                        Message = "Zekeriyaköy villanın tapu ve iskan belgeleri hazır mı? Krediye uygunluk durumu nedir?",
                        PropertyId = propList[1].Id,
                        IsRead = true,
                        CreatedAt = DateTime.Now.AddDays(-1)
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
