/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: BACKEND (Arka Plan)
  BU DOSYA NE İŞE YARAR? (Controllers/AdminController.cs — ARKA PLAN / BACKEND)
  ----------------------------------------------------------------------------
  Kısaca: YÖNETİM PANELİNİN BEYNİDİR (PATRONUN ODASI).
  - Views/Admin/ içindeki ekranlar sadece görüntüdür (Frontend); o ekranlardaki butonlara
    (İlan Ekle, Düzenle, Sil, Kategori Ekle, Yayında Aç/Kapa) basınca asıl işi yapan kod buradadır.
  - En üstteki [Authorize(Roles = "Admin,Editor")] satırı kilit görevi görür: giriş bileti (Cookie)
    olmayan hiç kimseyi bu sayfalara sokmaz, direkt Login ekranına atar.
  - En altta sayfa yenilenmeden (F5 olmadan) çalışan 5 tane AJAX metodu vardır:
    Yayında değiştir, Vitrin değiştir, İl seçilince İlçeleri getir, İlanı Sil ve Mesajı Okundu yap.
*/
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class AdminController : Controller
    {
        private readonly IPropertyRepository _propertyRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IRepository<City> _cityRepo;
        private readonly IRepository<District> _districtRepo;
        private readonly IRepository<Feature> _featureRepo;
        private readonly IRepository<Inquiry> _inquiryRepo;
        private readonly IRepository<AppUser> _userRepo;
        private readonly IWebHostEnvironment _env;

        public AdminController(
            IPropertyRepository propertyRepo,
            ICategoryRepository categoryRepo,
            IRepository<City> cityRepo,
            IRepository<District> districtRepo,
            IRepository<Feature> featureRepo,
            IRepository<Inquiry> inquiryRepo,
            IRepository<AppUser> userRepo,
            IWebHostEnvironment env)
        {
            _propertyRepo = propertyRepo;
            _categoryRepo = categoryRepo;
            _cityRepo = cityRepo;
            _districtRepo = districtRepo;
            _featureRepo = featureRepo;
            _inquiryRepo = inquiryRepo;
            _userRepo = userRepo;
            _env = env;
        }

        // 1. YÖNETİCİ DASHBOARD SAYFASI
        public async Task<IActionResult> Index()
        {
            var allProps = await _propertyRepo.GetAllWithDetailsAsync();
            var inquiries = await _inquiryRepo.GetAllAsync();
            var catSummaries = await _categoryRepo.GetCategoriesWithCountAsync();

            var vm = new DashboardViewModel
            {
                TotalProperties = allProps.Count,
                ActiveProperties = allProps.Count(p => p.IsActive),
                ForSaleCount = allProps.Count(p => p.ListingType == "Satılık"),
                ForRentCount = allProps.Count(p => p.ListingType == "Kiralık"),
                FeaturedCount = allProps.Count(p => p.IsFeatured),
                TotalCategories = catSummaries.Count,
                TotalInquiries = inquiries.Count,
                UnreadInquiries = inquiries.Count(i => !i.IsRead),
                TotalPortfolioValue = allProps.Where(p => p.ListingType == "Satılık").Sum(p => p.Price),
                RecentProperties = allProps.Take(6).ToList(),
                RecentInquiries = inquiries.OrderByDescending(i => i.CreatedAt).Take(5).ToList(),
                CategorySummaries = catSummaries
            };

            return View(vm);
        }

        // 2. İLAN LİSTESİ VE FİLTRELEME
        public async Task<IActionResult> Properties(string? search = null, int? categoryId = null, string? listingType = null)
        {
            var props = await _propertyRepo.GetAllWithDetailsAsync(search, categoryId, listingType);
            ViewBag.Categories = await _categoryRepo.GetAllAsync();
            ViewBag.Search = search;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedType = listingType;
            return View(props);
        }

        // 3. YENİ İLAN EKLEME (GET)
        [HttpGet]
        public async Task<IActionResult> CreateProperty()
        {
            var cities = await _cityRepo.GetAllAsync();
            var firstCityId = cities.FirstOrDefault()?.Id ?? 0;

            var vm = new PropertyFormViewModel
            {
                Categories = await _categoryRepo.GetAllAsync(),
                Cities = cities,
                Districts = await _districtRepo.FindAsync(d => d.CityId == firstCityId),
                AvailableFeatures = await _featureRepo.GetAllAsync(),
                CityId = firstCityId
            };
            return View(vm);
        }

        // 4. YENİ İLAN EKLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProperty(PropertyFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await _categoryRepo.GetAllAsync();
                model.Cities = await _cityRepo.GetAllAsync();
                model.Districts = await _districtRepo.FindAsync(d => d.CityId == model.CityId);
                model.AvailableFeatures = await _featureRepo.GetAllAsync();
                return View(model);
            }

            string finalImageUrl = !string.IsNullOrWhiteSpace(model.ImageUrl)
                ? model.ImageUrl.Trim()
                : "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?auto=format&fit=crop&w=900&q=80";

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsDir);
                var ext = Path.GetExtension(model.ImageFile.FileName);
                var fileName = $"prop_{Guid.NewGuid():N}{ext}";
                var filePath = Path.Combine(uploadsDir, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await model.ImageFile.CopyToAsync(stream);
                finalImageUrl = $"/uploads/{fileName}";
            }

            var entity = new Property
            {
                ListingCode = string.IsNullOrWhiteSpace(model.ListingCode)
                    ? $"EML-{DateTime.Now:yyMM}-{Random.Shared.Next(1000, 9999)}"
                    : model.ListingCode,
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                Price = model.Price,
                ListingType = model.ListingType,
                SquareMeters = model.SquareMeters,
                RoomCount = model.RoomCount,
                BuildingAge = model.BuildingAge,
                FloorNumber = model.FloorNumber,
                HeatingType = model.HeatingType,
                Address = model.Address.Trim(),
                ImageUrl = finalImageUrl,
                AgentName = model.AgentName,
                AgentPhone = model.AgentPhone,
                IsFeatured = model.IsFeatured,
                IsActive = model.IsActive,
                CategoryId = model.CategoryId,
                CityId = model.CityId,
                DistrictId = model.DistrictId,
                CreatedAt = DateTime.Now
            };

            await _propertyRepo.AddAsync(entity);

            if (model.SelectedFeatureIds != null && model.SelectedFeatureIds.Any())
            {
                await _propertyRepo.UpdatePropertyFeaturesAsync(entity.Id, model.SelectedFeatureIds);
            }

            TempData["SuccessMessage"] = $"'{entity.Title}' başlıklı ilan ({entity.ListingCode}) başarıyla eklendi.";
            return RedirectToAction(nameof(Properties));
        }

        // 5. İLAN DÜZENLEME (GET)
        [HttpGet]
        public async Task<IActionResult> EditProperty(int id)
        {
            var prop = await _propertyRepo.GetByIdWithDetailsAsync(id);
            if (prop == null) return NotFound();

            var vm = new PropertyFormViewModel
            {
                Id = prop.Id,
                ListingCode = prop.ListingCode,
                Title = prop.Title,
                Description = prop.Description,
                Price = prop.Price,
                ListingType = prop.ListingType,
                SquareMeters = prop.SquareMeters,
                RoomCount = prop.RoomCount,
                BuildingAge = prop.BuildingAge,
                FloorNumber = prop.FloorNumber,
                HeatingType = prop.HeatingType,
                Address = prop.Address,
                ImageUrl = prop.ImageUrl,
                AgentName = prop.AgentName,
                AgentPhone = prop.AgentPhone,
                IsFeatured = prop.IsFeatured,
                IsActive = prop.IsActive,
                CategoryId = prop.CategoryId,
                CityId = prop.CityId,
                DistrictId = prop.DistrictId,
                SelectedFeatureIds = prop.PropertyFeatures.Select(pf => pf.FeatureId).ToList(),
                Categories = await _categoryRepo.GetAllAsync(),
                Cities = await _cityRepo.GetAllAsync(),
                Districts = await _districtRepo.FindAsync(d => d.CityId == prop.CityId),
                AvailableFeatures = await _featureRepo.GetAllAsync()
            };

            return View(vm);
        }

        // 6. İLAN DÜZENLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProperty(PropertyFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await _categoryRepo.GetAllAsync();
                model.Cities = await _cityRepo.GetAllAsync();
                model.Districts = await _districtRepo.FindAsync(d => d.CityId == model.CityId);
                model.AvailableFeatures = await _featureRepo.GetAllAsync();
                return View(model);
            }

            var prop = await _propertyRepo.GetByIdAsync(model.Id);
            if (prop == null) return NotFound();

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsDir);
                var ext = Path.GetExtension(model.ImageFile.FileName);
                var fileName = $"prop_{Guid.NewGuid():N}{ext}";
                var filePath = Path.Combine(uploadsDir, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await model.ImageFile.CopyToAsync(stream);
                prop.ImageUrl = $"/uploads/{fileName}";
            }
            else if (!string.IsNullOrWhiteSpace(model.ImageUrl))
            {
                prop.ImageUrl = model.ImageUrl.Trim();
            }

            prop.Title = model.Title.Trim();
            prop.Description = model.Description.Trim();
            prop.Price = model.Price;
            prop.ListingType = model.ListingType;
            prop.SquareMeters = model.SquareMeters;
            prop.RoomCount = model.RoomCount;
            prop.BuildingAge = model.BuildingAge;
            prop.FloorNumber = model.FloorNumber;
            prop.HeatingType = model.HeatingType;
            prop.Address = model.Address.Trim();
            prop.AgentName = model.AgentName;
            prop.AgentPhone = model.AgentPhone;
            prop.IsFeatured = model.IsFeatured;
            prop.IsActive = model.IsActive;
            prop.CategoryId = model.CategoryId;
            prop.CityId = model.CityId;
            prop.DistrictId = model.DistrictId;

            await _propertyRepo.UpdateAsync(prop);
            await _propertyRepo.UpdatePropertyFeaturesAsync(prop.Id, model.SelectedFeatureIds ?? new List<int>());

            TempData["SuccessMessage"] = $"'{prop.Title}' ilanı başarıyla güncellendi.";
            return RedirectToAction(nameof(Properties));
        }

        // 7. İLAN DETAY SAYFASI
        [HttpGet]
        public async Task<IActionResult> PropertyDetails(int id)
        {
            var prop = await _propertyRepo.GetByIdWithDetailsAsync(id);
            if (prop == null) return NotFound();
            return View(prop);
        }

        // 8. KATEGORİ YÖNETİMİ
        [HttpGet]
        public async Task<IActionResult> Categories()
        {
            var list = await _categoryRepo.GetCategoriesWithCountAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(string name, string? description, string iconClass = "bi-buildings")
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["ErrorMessage"] = "Kategori adı boş bırakılamaz.";
                return RedirectToAction(nameof(Categories));
            }

            await _categoryRepo.AddAsync(new Category
            {
                Name = name.Trim(),
                Description = description?.Trim(),
                IconClass = string.IsNullOrWhiteSpace(iconClass) ? "bi-buildings" : iconClass.Trim(),
                IsActive = true
            });

            TempData["SuccessMessage"] = $"'{name}' kategorisi başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Categories));
        }

        // Kategori güncelleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(int id, string name, string? description, string iconClass = "bi-buildings")
        {
            var cat = await _categoryRepo.GetByIdAsync(id);
            if (cat == null) return NotFound();

            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["ErrorMessage"] = "Kategori adı boş bırakılamaz.";
                return RedirectToAction(nameof(Categories));
            }

            cat.Name = name.Trim();
            cat.Description = description?.Trim();
            cat.IconClass = string.IsNullOrWhiteSpace(iconClass) ? "bi-buildings" : iconClass.Trim();

            await _categoryRepo.UpdateAsync(cat);
            TempData["SuccessMessage"] = $"'{cat.Name}' kategorisi güncellendi.";
            return RedirectToAction(nameof(Categories));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var cat = await _categoryRepo.GetByIdAsync(id);
            if (cat == null) return NotFound();

            var propCount = await _propertyRepo.CountAsync(p => p.CategoryId == id);
            if (propCount > 0)
            {
                TempData["ErrorMessage"] = $"Bu kategoriye bağlı {propCount} adet ilan bulunduğu için silinemez!";
                return RedirectToAction(nameof(Categories));
            }

            await _categoryRepo.DeleteAsync(cat);
            TempData["SuccessMessage"] = "Kategori silindi.";
            return RedirectToAction(nameof(Categories));
        }

        // 9. İLAN ÖZELLİKLERİ YÖNETİMİ
        [HttpGet]
        public async Task<IActionResult> Features()
        {
            var list = await _featureRepo.GetAllAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFeature(string name, string groupName = "İç Özellikler", string iconClass = "bi-check2-circle")
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                await _featureRepo.AddAsync(new Feature
                {
                    Name = name.Trim(),
                    GroupName = groupName,
                    IconClass = iconClass
                });
                TempData["SuccessMessage"] = $"'{name}' özelliği eklendi.";
            }
            return RedirectToAction(nameof(Features));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFeature(int id)
        {
            var feat = await _featureRepo.GetByIdAsync(id);
            if (feat != null)
            {
                await _featureRepo.DeleteAsync(feat);
                TempData["SuccessMessage"] = "Özellik silindi.";
            }
            return RedirectToAction(nameof(Features));
        }

        // 10. MÜŞTERİ TALEPLERİ (INQUIRIES)
        [HttpGet]
        public async Task<IActionResult> Inquiries()
        {
            var list = await _inquiryRepo.GetAllAsync();
            var props = await _propertyRepo.GetAllAsync();
            var propDict = props.ToDictionary(p => p.Id, p => p);
            foreach (var item in list)
            {
                if (propDict.TryGetValue(item.PropertyId, out var p))
                    item.Property = p;
            }
            return View(list.OrderByDescending(i => i.CreatedAt).ToList());
        }

        // 11. YÖNETİCİ KULLANICILARI YÖNETİMİ
        [HttpGet]
        public async Task<IActionResult> Users()
        {
            var users = await _userRepo.GetAllAsync();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(UserFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Lütfen tüm alanları eksiksiz doldurun.";
                return RedirectToAction(nameof(Users));
            }

            await _userRepo.AddAsync(new AppUser
            {
                FullName = model.FullName.Trim(),
                Username = model.Username.Trim(),
                Email = model.Email.Trim(),
                PasswordHash = model.Password,
                Role = model.Role,
                Phone = model.Phone,
                IsActive = true
            });

            TempData["SuccessMessage"] = $"'{model.FullName}' kullanıcısı ({model.Role}) eklendi.";
            return RedirectToAction(nameof(Users));
        }

        // İlan durumunu (Yayında / Pasif) sayfa yenilenmeden değiştiren AJAX metodu
        // [HttpPost] = Sadece POST isteğiyle çağrılır; return Json(...) = HTML sayfası değil, küçük veri cevabı döner
        [HttpPost]
        public async Task<IActionResult> TogglePropertyStatusAjax(int id)
        {
            var prop = await _propertyRepo.GetByIdAsync(id); // Tıklanan ilanı ID ile bul
            if (prop == null)
                return Json(new { success = false, message = "İlan bulunamadı." });

            prop.IsActive = !prop.IsActive;          // true ise false, false ise true yap (tersine çevir)
            await _propertyRepo.UpdateAsync(prop);   // Yeni durumu SQL Server'a kaydet

            // Tarayıcıdaki JavaScript'e (AJAX) JSON formatında başarı mesajı gönder
            return Json(new
            {
                success = true,
                isActive = prop.IsActive,
                message = prop.IsActive
                    ? $"'{prop.ListingCode}' nolu ilan yayına alındı."
                    : $"'{prop.ListingCode}' nolu ilan pasife alındı."
            });
        }

        // İlanın Vitrin (Öne Çıkan) durumunu sayfa yenilenmeden değiştiren AJAX metodu
        [HttpPost]
        public async Task<IActionResult> TogglePropertyFeaturedAjax(int id)
        {
            var prop = await _propertyRepo.GetByIdAsync(id);
            if (prop == null)
                return Json(new { success = false, message = "İlan bulunamadı." });

            prop.IsFeatured = !prop.IsFeatured;      // Vitrin değerini tersine çevir
            await _propertyRepo.UpdateAsync(prop);   // Veritabanına kaydet

            return Json(new
            {
                success = true,
                isFeatured = prop.IsFeatured,
                message = prop.IsFeatured
                    ? $"'{prop.ListingCode}' vitrin ilanlarına eklendi."
                    : $"'{prop.ListingCode}' vitrinden çıkarıldı."
            });
        }

        // Seçilen İle (cityId) göre o ilin ilçelerini sayfa yenilenmeden JSON olarak dönen AJAX metodu
        [HttpGet]
        public async Task<IActionResult> GetDistrictsByCityAjax(int cityId)
        {
            // Districts tablosundan sadece CityId'si eşleşen ilçeleri getir
            var districts = await _districtRepo.FindAsync(d => d.CityId == cityId);
            // İsme göre sırala ve sadece { id, name } şeklinde hafif JSON listesi oluştur
            var result = districts
                .OrderBy(d => d.Name)
                .Select(d => new { id = d.Id, name = d.Name })
                .ToList();

            return Json(result);
        }

        // İlanı sayfa yenilenmeden veritabanından silen AJAX metodu
        [HttpPost]
        public async Task<IActionResult> DeletePropertyAjax(int id)
        {
            var prop = await _propertyRepo.GetByIdAsync(id);
            if (prop == null)
                return Json(new { success = false, message = "İlan bulunamadı." });

            var code = prop.ListingCode;
            await _propertyRepo.DeleteAsync(prop); // SQL Server'dan sil

            return Json(new
            {
                success = true,
                message = $"{code} kodlu ilan veritabanından silindi."
            });
        }

        // Müşteri talebini sayfa yenilenmeden Okundu/Okunmadı yapan AJAX metodu
        [HttpPost]
        public async Task<IActionResult> ToggleInquiryReadAjax(int id)
        {
            var inq = await _inquiryRepo.GetByIdAsync(id);
            if (inq == null)
                return Json(new { success = false, message = "Talep bulunamadı." });

            inq.IsRead = !inq.IsRead;
            await _inquiryRepo.UpdateAsync(inq);

            return Json(new
            {
                success = true,
                isRead = inq.IsRead,
                message = inq.IsRead ? "Mesaj okundu olarak işaretlendi." : "Mesaj okunmadı olarak işaretlendi."
            });
        }
    }
}
