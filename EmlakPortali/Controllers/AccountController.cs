/*
  BU DOSYA NE İŞE YARAR? (Controllers/AccountController.cs — ARKA PLAN / BACKEND)
  ------------------------------------------------------------------------------
  Kısaca: KAPIDAKİ GÜVENLİK GÖREVLİSİDİR.
  - Views/Account/Login.cshtml ekranında gördüğün "Giriş Yap" butonuna basınca kod buraya gelir.
  - Yazılan kullanıcı adı ve şifre veritabanında (AppUsers) doğru mu diye kontrol eder.
  - Doğruysa tarayıcıya Cookie (giriş bileti) verir ve seni yönetim paneline (Admin/Index) yollar.
  - "Çıkış Yap"a basınca (Logout) o giriş biletini iptal eder.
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
        private readonly IRepository<AppUser> _userRepository;

        public AccountController(IRepository<AppUser> userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Admin");
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var input = model.UsernameOrEmail.Trim().ToLower();
            var users = await _userRepository.FindAsync(u =>
                (u.Username.ToLower() == input || u.Email.ToLower() == input) &&
                u.PasswordHash == model.Password &&
                u.IsActive);

            var user = users.FirstOrDefault();
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı adı/e-posta veya şifre hatalı!");
                return View(model);
            }

            // Cookie Bazlı Oturum Açma ve Yetkilendirme (Claims)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("FullName", user.FullName)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(7) : DateTimeOffset.UtcNow.AddHours(4),
                AllowRefresh = true
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            TempData["SuccessMessage"] = $"Hoş geldiniz, {user.FullName}! Cookie oturumu başarıyla başlatıldı.";

            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Admin");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["InfoMessage"] = "Güvenli çıkış yapıldı.";
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
