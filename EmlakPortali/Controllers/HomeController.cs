/*
  BU DOSYA NE İŞE YARAR? (Controllers/HomeController.cs — ARKA PLAN / BACKEND)
  ---------------------------------------------------------------------------
  Kısaca: DÜKKANIN VİTRİNİNİ YÖNETEN ARKA PLAN KODUDUR.
  - Başında [Authorize] yoktur, yani şifre istemez; dışarıdan gelen her müşteri vitrini görebilir.
  - Index(): Veritabanından sadece "Yayında" olan ilanları çeker ve Views/Home/Index.cshtml ekranına yollar.
  - Details(): Müşteri bir ilana tıklayınca o ilanın detay bilgilerini getirir.
  - SendInquiry(): Müşteri "Talep Gönder" butonuna basınca mesajını veritabanına (Inquiries) kaydeder.
*/
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    public class HomeController : Controller
    {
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

        public async Task<IActionResult> Index(string? search = null, int? categoryId = null, string? listingType = null)
        {
            var allActive = (await _propertyRepo.GetAllWithDetailsAsync(search, categoryId, listingType))
                .Where(p => p.IsActive)
                .ToList();

            ViewBag.Categories = await _categoryRepo.GetCategoriesWithCountAsync();
            ViewBag.Search = search;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedType = listingType;

            return View(allActive);
        }

        public async Task<IActionResult> Details(int id)
        {
            var prop = await _propertyRepo.GetByIdWithDetailsAsync(id);
            if (prop == null) return NotFound();
            return View(prop);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendInquiry(int propertyId, string fullName, string email, string phone, string message)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(message))
            {
                TempData["ErrorMessage"] = "Lütfen ad soyad, telefon ve mesaj alanlarını doldurunuz.";
                return RedirectToAction(nameof(Details), new { id = propertyId });
            }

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
