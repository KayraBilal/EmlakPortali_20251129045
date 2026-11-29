/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: BACKEND (Arka Plan)
  BU DOSYA NE İŞE YARAR? (Controllers/AccountController.cs — ARKA PLAN / BACKEND)
  ------------------------------------------------------------------------------
  Kısaca: KAPIDAKİ GÜVENLİK GÖREVLİSİDİR (Giriş - Çıkış - Cookie Bileti).
*/
using System.Security.Claims;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    public class AccountController : Controller
    {
        // AppUsers (Yöneticiler) tablosuyla konuşacak Repository işçisi
        private readonly IRepository<AppUser> _userRepository;

        // Constructor (Yapıcı Metot): Program.cs'den hazır IRepository<AppUser> nesnesini alır
        public AccountController(IRepository<AppUser> userRepository)
        {
            _userRepository = userRepository;
        }

        // [HttpGet] = Sayfayı tarayıcıda ilk kez AÇMA isteği (/Account/Login)
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            // Eğer kullanıcı zaten giriş yapmışsa tekrar Login ekranını gösterme, direkt Admin'e gönder
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Admin");
            }

            // Boş giriş formunu (Views/Account/Login.cshtml) ekrana gönder
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // [HttpPost] = Formu doldurup "Giriş Yap" butonuna BASILDIĞINDA burası çalışır
        // [ValidateAntiForgeryToken] = Sahte dış sitelerden form gönderilmesini (CSRF saldırısı) engeller
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // ModelState.IsValid = Kutular boş bırakılmış mı veya kural hatası var mı kontrol eder
            if (!ModelState.IsValid)
            {
                return View(model); // Hata varsa formu kırmızı uyarılarla tekrar göster
            }

            // Kullanıcının yazdığı metni küçük harfe çevirip boşlukları temizler
            var input = model.UsernameOrEmail.Trim().ToLower();

            // Veritabanında (AppUsers) bu kullanıcı adı/e-posta ve şifreye uyan aktif kullanıcıyı arar
            // await = Veritabanı cevabı gelene kadar bekle (asenkron çalışma)
            var users = await _userRepository.FindAsync(u =>
                (u.Username.ToLower() == input || u.Email.ToLower() == input) &&
                u.PasswordHash == model.Password &&
                u.IsActive);

            var user = users.FirstOrDefault(); // Bulunan ilk kullanıcıyı al (yoksa null döner)
            if (user == null)
            {
                // Kullanıcı bulunamazsa ekrana hata mesajı ekle
                ModelState.AddModelError(string.Empty, "Kullanıcı adı/e-posta veya şifre hatalı!");
                return View(model);
            }

            // CLAIM (KİMLİK KARTI BİLGİLERİ):
            // Tarayıcıya vereceğimiz Cookie (giriş bileti) içine kullanıcının kimlik bilgilerini koyuyoruz
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // Kullanıcı ID'si
                new Claim(ClaimTypes.Name, user.Username),                // Kullanıcı adı (admin)
                new Claim(ClaimTypes.Email, user.Email),                  // E-posta
                new Claim(ClaimTypes.Role, user.Role),                    // Yetki rolü (Admin veya Editor)
                new Claim("FullName", user.FullName)                      // Ekranda yazacak Ad Soyad
            };

            // Bu kimlik bilgilerini Cookie şemasıyla paketle
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // Biletin (Cookie) ne kadar süre geçerli olacağını ayarla ("Beni Hatırla" seçiliyse 7 gün)
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(7) : DateTimeOffset.UtcNow.AddHours(4),
                AllowRefresh = true
            };

            // ASIL GİRİŞ KOMUTU: Tarayıcıya şifreli Cookie (giriş bileti) yazar!
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // TempData = Sadece bir sonraki sayfada 1 kez görünüp kaybolan yeşil bildirim mesajı
            TempData["SuccessMessage"] = $"Hoş geldiniz, {user.FullName}! Cookie oturumu başarıyla başlatıldı.";

            // Kullanıcı giriş yapmadan önce başka bir sayfaya gitmeye çalıştıysa oraya geri döndür
            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            // Her şey tamamsa Yönetim Paneli Dashboard sayfasına (AdminController -> Index) yönlendir
            return RedirectToAction("Index", "Admin");
        }

        // ÇIKIŞ YAPMA (/Account/Logout): Tarayıcıdaki Cookie biletini siler
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["InfoMessage"] = "Güvenli çıkış yapıldı.";
            return RedirectToAction("Login", "Account");
        }

        // YETKİSİZ ERİŞİM (/Account/AccessDenied): Yetkisi yetmeyen kullanıcıya açılan uyarı sayfası
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
