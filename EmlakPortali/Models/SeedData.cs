using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    public static class SeedData
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();

            await context.Database.MigrateAsync();

            foreach (var roleName in new[] { "Admin", "Danisman", "Uye" })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new AppRole { Name = roleName });
                }
            }

            var admin = await AddUser(userManager, "admin", "Bilal Şafak", "admin@emlakportali.com", "0532 202 50 45", "Admin.123", "Admin");
            var danisman = await AddUser(userManager, "danisman", "Selin Kaya", "danisman@emlakportali.com", "0544 309 13 30", "Danisman.123", "Danisman");
            var uye = await AddUser(userManager, "uye", "Emre Aydın", "uye@emlakportali.com", "0555 412 88 99", "Uye.123", "Uye");

            if (!await context.Categories.AnyAsync())
            {
                await AddSampleData(context, admin, danisman, uye);
            }
            await AddSamplePhotos(context);
        }

        private static async Task AddSampleData(AppDbContext context, AppUser? admin, AppUser? danisman, AppUser? uye)
        {
            var now = DateTime.Now;

            var categories = new List<Category>
            {
                new Category { Name = "Daire", Description = "Apartman dairesi ve rezidans ilanları", Icon = "bi-building", IsActive = true, Created = now, Updated = now },
                new Category { Name = "Villa", Description = "Müstakil, bahçeli ev ve villalar", Icon = "bi-house-heart", IsActive = true, Created = now, Updated = now },
                new Category { Name = "İş Yeri", Description = "Ofis, dükkan ve mağaza ilanları", Icon = "bi-shop", IsActive = true, Created = now, Updated = now },
                new Category { Name = "Arsa", Description = "İmarlı arsa ve tarla ilanları", Icon = "bi-map", IsActive = true, Created = now, Updated = now },
                new Category { Name = "Yazlık", Description = "Sahil kenarında yazlık evler", Icon = "bi-sun", IsActive = true, Created = now, Updated = now }
            };
            context.Categories.AddRange(categories);

            var cityData = new Dictionary<string, (int plate, string[] districts)>
            {
                { "İstanbul", (34, new[] { "Kadıköy", "Beşiktaş", "Sarıyer", "Ataşehir", "Üsküdar" }) },
                { "Ankara", (6, new[] { "Çankaya", "Yenimahalle", "Keçiören", "Gölbaşı" }) },
                { "İzmir", (35, new[] { "Karşıyaka", "Bornova", "Urla", "Çeşme" }) },
                { "Antalya", (7, new[] { "Muratpaşa", "Konyaaltı", "Kaş", "Alanya" }) },
                { "Bursa", (16, new[] { "Nilüfer", "Osmangazi", "Mudanya" }) }
            };

            var cities = new List<City>();
            foreach (var item in cityData)
            {
                var city = new City { Name = item.Key, PlateCode = item.Value.plate, IsActive = true, Created = now, Updated = now, Districts = new List<District>() };
                foreach (var d in item.Value.districts)
                {
                    city.Districts.Add(new District { Name = d, IsActive = true, Created = now, Updated = now });
                }
                cities.Add(city);
            }
            context.Cities.AddRange(cities);

            var features = new List<Feature>
            {
                new Feature { Name = "Asansör", GroupName = "Dış Özellikler", IsActive = true, Created = now, Updated = now },
                new Feature { Name = "Kapalı Otopark", GroupName = "Dış Özellikler", IsActive = true, Created = now, Updated = now },
                new Feature { Name = "Güvenlik", GroupName = "Dış Özellikler", IsActive = true, Created = now, Updated = now },
                new Feature { Name = "Yüzme Havuzu", GroupName = "Dış Özellikler", IsActive = true, Created = now, Updated = now },
                new Feature { Name = "Balkon", GroupName = "İç Özellikler", IsActive = true, Created = now, Updated = now },
                new Feature { Name = "Ankastre Mutfak", GroupName = "İç Özellikler", IsActive = true, Created = now, Updated = now },
                new Feature { Name = "Ebeveyn Banyosu", GroupName = "İç Özellikler", IsActive = true, Created = now, Updated = now },
                new Feature { Name = "Metroya Yakın", GroupName = "Konum", IsActive = true, Created = now, Updated = now },
                new Feature { Name = "Krediye Uygun", GroupName = "Diğer", IsActive = true, Created = now, Updated = now }
            };
            context.Features.AddRange(features);
            await context.SaveChangesAsync();

            District D(string name) => cities.SelectMany(c => c.Districts).First(x => x.Name == name);

            var properties = new List<Property>
            {
                NewProperty("EML-1001", "Kadıköy Suadiye'de Sahile Yakın 3+1 Daire", "Bağdat Caddesine 4 dakika yürüme mesafesinde, yeni binada 3+1 daire. Çift banyolu, kapalı otoparklı.",
                    16850000, "Satılık", 155, "3+1", 0, "5. Kat", "Kombi", "Suadiye Mah. Kadıköy / İstanbul",
                    "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?auto=format&fit=crop&w=900&q=80", true, categories[0], D("Kadıköy"), admin),
                NewProperty("EML-1002", "Sarıyer Zekeriyaköy'de Havuzlu Villa", "Orman manzaralı, 650 m² bahçe içinde, özel havuzlu ve şömineli 5+2 villa.",
                    42500000, "Satılık", 360, "5+2", 2, "Tripleks", "Yerden Isıtma", "Zekeriyaköy Mah. Sarıyer / İstanbul",
                    "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?auto=format&fit=crop&w=900&q=80", true, categories[1], D("Sarıyer"), admin),
                NewProperty("EML-1003", "Ataşehir'de Kiralık Ofis Katı", "Finans merkezine yakın plazada, toplantı odalı ve 6 araçlık otoparklı ofis katı.",
                    145000, "Kiralık", 280, "6+1", 3, "14. Kat", "Merkezi", "Barbaros Mah. Ataşehir / İstanbul",
                    "https://images.unsplash.com/photo-1497366216548-37526070297c?auto=format&fit=crop&w=900&q=80", true, categories[2], D("Ataşehir"), danisman),
                NewProperty("EML-1004", "Çankaya'da Şehir Manzaralı 4+1 Rezidans", "Sosyal tesisli, kapalı havuzlu sitede geniş teraslı 4+1 daire.",
                    11200000, "Satılık", 195, "4+1", 1, "18. Kat", "Merkezi", "Oran Mah. Çankaya / Ankara",
                    "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?auto=format&fit=crop&w=900&q=80", true, categories[0], D("Çankaya"), danisman),
                NewProperty("EML-1005", "Urla'da Köşe Parsel İmarlı Arsa", "Bağ yolu üzerinde, elektrik ve suya yakın, villa yapımına uygun 1250 m² arsa.",
                    14900000, "Satılık", 1250, "Arsa", 0, null, null, "Kuşçular Mah. Urla / İzmir",
                    "https://images.unsplash.com/photo-1500382017468-9049fed747ef?auto=format&fit=crop&w=900&q=80", false, categories[3], D("Urla"), danisman),
                NewProperty("EML-1006", "Kaş Kalkan'da Deniz Manzaralı Taş Villa", "Koya hakim konumda, eşyalı, sonsuzluk havuzlu 4+1 yazlık villa.",
                    24750000, "Satılık", 240, "4+1", 1, "Dubleks", "Klima", "Kalkan Mah. Kaş / Antalya",
                    "https://images.unsplash.com/photo-1613977257363-707ba9348227?auto=format&fit=crop&w=900&q=80", true, categories[4], D("Kaş"), uye),
                NewProperty("EML-1007", "Karşıyaka'da Kiralık 2+1 Daire", "Çarşıya ve iskeleye yürüme mesafesinde, bakımlı 2+1 daire.",
                    22000, "Kiralık", 95, "2+1", 12, "2. Kat", "Kombi", "Bostanlı Mah. Karşıyaka / İzmir",
                    "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?auto=format&fit=crop&w=900&q=80", false, categories[0], D("Karşıyaka"), uye),
                NewProperty("EML-1008", "Nilüfer'de Bahçeli Müstakil Ev", "Site içinde, bahçeli ve otoparklı 4+1 müstakil ev.",
                    9350000, "Satılık", 210, "4+1", 6, "Dubleks", "Kombi", "Görükle Mah. Nilüfer / Bursa",
                    "https://images.unsplash.com/photo-1568605114967-8130f3a36994?auto=format&fit=crop&w=900&q=80", false, categories[1], D("Nilüfer"), admin)
            };

            for (int i = 0; i < properties.Count; i++)
            {
                properties[i].Created = now.AddDays(-(properties.Count - i));
                properties[i].Updated = properties[i].Created;
                properties[i].PropertyFeatures = features.Skip(i % 3).Take(4).Select(f => new PropertyFeature { FeatureId = f.Id }).ToList();
            }
            context.Properties.AddRange(properties);
            await context.SaveChangesAsync();

            if (uye != null)
            {
                context.Favorites.Add(new Favorite { UserId = uye.Id, PropertyId = properties[0].Id, IsActive = true, Created = now, Updated = now });
                context.Favorites.Add(new Favorite { UserId = uye.Id, PropertyId = properties[1].Id, IsActive = true, Created = now, Updated = now });
            }

            context.Inquiries.Add(new Inquiry { FullName = "Emre Aydın", Email = "uye@emlakportali.com", Phone = "0555 412 88 99", Subject = "İlan Talebi", Message = "Cumartesi günü daireyi görmeye gelebilir miyim?", PropertyId = properties[0].Id, UserId = uye?.Id, IsActive = true, Created = now.AddHours(-5), Updated = now });
            context.Inquiries.Add(new Inquiry { FullName = "Zeynep Yılmaz", Email = "zeynep@ornek.com", Phone = "0542 889 10 20", Subject = "İlan Talebi", Message = "Yıllık peşin ödemede indirim var mı?", PropertyId = properties[2].Id, IsActive = true, Created = now.AddHours(-2), Updated = now });
            context.Inquiries.Add(new Inquiry { FullName = "Murat Özkan", Email = "murat@ornek.com", Phone = "0530 912 44 55", Subject = "Genel", Message = "Bölgenizde satılık arsa portföyü var mı?", IsRead = true, IsActive = true, Created = now.AddDays(-1), Updated = now });
            await context.SaveChangesAsync();
        }

        // ornek ilanlarin galeri fotograflari
        private static async Task AddSamplePhotos(AppDbContext context)
        {
            if (await context.PropertyPhotos.AnyAsync())
            {
                return;
            }

            var gallery = new Dictionary<string, string[]>
            {
                { "EML-1001", new[] { "1502005229762-cf1b2da7c5d6", "1556911220-bff31c812dba", "1505691938895-1758d7feb511", "1552321554-5fefe8c9ef14" } },
                { "EML-1002", new[] { "1580587771525-78b9dba3b914", "1600607687939-ce8a6c25118c", "1600566753190-17f0baa2a6c3", "1571896349842-33c89424de2d" } },
                { "EML-1003", new[] { "1497366811353-6870744d04b2", "1497215728101-856f4ea42174", "1524758631624-e2822e304c36" } },
                { "EML-1004", new[] { "1522708323590-d24dbb6b0267", "1484154218962-a197022b5858", "1540518614846-7eded433c457" } },
                { "EML-1005", new[] { "1500076656116-558758c991c1" } },
                { "EML-1006", new[] { "1499793983690-e29da59ef1c2", "1600210492486-724fe5c67fb0", "1507525428034-b723cf961d3e" } },
                { "EML-1007", new[] { "1493809842364-78817add7ffb", "1560448204-e02f11c3d0e2", "1586023492125-27b2c045efd7" } },
                { "EML-1008", new[] { "1600585154340-be6161a56a0c", "1600047509807-ba8f99d2cdde", "1583847268964-b28dc8f51f92", "1600573472550-8090b5e0745e" } }
            };

            var now = DateTime.Now;
            foreach (var item in gallery)
            {
                var property = await context.Properties.FirstOrDefaultAsync(p => p.ListingCode == item.Key);
                if (property == null)
                {
                    continue;
                }
                foreach (var photoId in item.Value)
                {
                    context.PropertyPhotos.Add(new PropertyPhoto
                    {
                        PropertyId = property.Id,
                        PhotoUrl = "https://images.unsplash.com/photo-" + photoId + "?auto=format&fit=crop&w=900&q=80",
                        IsActive = true,
                        Created = now,
                        Updated = now
                    });
                }
            }
            await context.SaveChangesAsync();
        }

        private static async Task<AppUser?> AddUser(UserManager<AppUser> userManager, string userName, string fullName, string email, string phone, string password, string role)
        {
            var user = await userManager.FindByNameAsync(userName);
            if (user == null)
            {
                user = new AppUser { UserName = userName, FullName = fullName, Email = email, PhoneNumber = phone, PhotoUrl = "no-img.png", EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    return null;
                }
            }
            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }
            return user;
        }

        private static Property NewProperty(string code, string title, string description, decimal price, string listingType, int m2, string rooms, int age,
            string? floor, string? heating, string address, string photo, bool featured, Category category, District district, AppUser? user)
        {
            return new Property
            {
                ListingCode = code,
                Title = title,
                Description = description,
                Price = price,
                ListingType = listingType,
                SquareMeters = m2,
                RoomCount = rooms,
                BuildingAge = age,
                FloorNumber = floor,
                HeatingType = heating,
                Address = address,
                PhotoUrl = photo,
                IsFeatured = featured,
                IsActive = true,
                CategoryId = category.Id,
                CityId = district.CityId,
                DistrictId = district.Id,
                UserId = user?.Id
            };
        }
    }
}
