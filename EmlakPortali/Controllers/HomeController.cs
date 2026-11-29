/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: BACKEND (Arka Plan)
  BU DOSYA NE İŞE YARAR? (Controllers/HomeController.cs — ARKA PLAN / BACKEND)
  ---------------------------------------------------------------------------
  Kısaca: DÜKKANIN VİTRİNİNİ YÖNETEN ARKA PLAN KODUDUR.
  Başında [Authorize] olmadığı için giriş yapmayan herkes vitrini görebilir.
*/
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    public class HomeController : Controller
    {
        // Vitrin için gerekli 3 Repository işçisi (İlan, Kategori, Müşteri Talepleri)
        private readonly IPropertyRepository _propertyRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IRepository<Inquiry> _inquiryRepo;

        public HomeController(
            IPropertyRepository propertyRepo,
            ICategoryRepository categoryRepo,
            IRepository<Inquiry> inquiryRepo)
        {
            _propertyRepo = propertyRepo;
            _categoryRepo = categoryRepo;
            _inquiryRepo = inquiryRepo;
        }

        // VİTRİN ANA SAYFASI (/Home/Index): Arama ve filtre parametrelerini alır
        public async Task<IActionResult> Index(string? search = null, int? categoryId = null, string? listingType = null)
        {
            // İlanları detaylarıyla çek ve SADECE yayında olanları (p.IsActive == true) filtrele
            var allActive = (await _propertyRepo.GetAllWithDetailsAsync(search, categoryId, listingType))
                .Where(p => p.IsActive)
                .ToList();

            // ViewBag = Controller'dan View sayfasına ekstra küçük veriler taşımak için kullanılan çanta
            ViewBag.Categories = await _categoryRepo.GetCategoriesWithCountAsync();
            ViewBag.Search = search;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedType = listingType;

            // Views/Home/Index.cshtml sayfasını bu ilan listesiyle aç
            return View(allActive);
        }

        // VİTRİN İLAN DETAY SAYFASI (/Home/Details/5)
        public async Task<IActionResult> Details(int id)
        {
            var prop = await _propertyRepo.GetByIdWithDetailsAsync(id);
            if (prop == null) return NotFound(); // Böyle bir ID yoksa 404 sayfası dön
            return View(prop);
        }

        // MÜŞTERİ BİLGİ / RANDEVU TALEBİ GÖNDERME ([HttpPost])
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendInquiry(int propertyId, string fullName, string email, string phone, string message)
        {
            // Zorunlu alanlar boşsa uyarı verip detay sayfasına geri dön
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(message))
            {
                TempData["ErrorMessage"] = "Lütfen ad soyad, telefon ve mesaj alanlarını doldurunuz.";
                return RedirectToAction(nameof(Details), new { id = propertyId });
            }

            // Yeni müşteri talebini SQL Server'daki Inquiries tablosuna kaydet
            await _inquiryRepo.AddAsync(new Inquiry
            {
                PropertyId = propertyId,
                FullName = fullName.Trim(),
                Email = string.IsNullOrWhiteSpace(email) ? "belirtilmedi@ornek.com" : email.Trim(),
                Phone = phone.Trim(),
                Message = message.Trim(),
                IsRead = false,
                CreatedAt = DateTime.Now
            });

            TempData["SuccessMessage"] = "Talebiniz emlak danışmanımıza iletildi! Yönetici panelinden görüntülenebilir.";
            return RedirectToAction(nameof(Details), new { id = propertyId });
        }
    }
}
