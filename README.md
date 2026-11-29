# Emlak Portalı — İnternet Programcılığı I Dersi Proje Ödevi (20251129045)

* **Öğrenci Numarası:** `20251129045` (Son Rakam: `5`)
* **Proje Ödev Konusu:** **Emlak Portalı**
* **Platform & Altyapı:** Visual Studio 2022 • .NET 8.0 ASP.NET Core MVC • SQL Server (Code-First) • Generic Repository Deseni • Bootstrap 5

---

## Tamamlanan Ara Sınav (Vize) İş Paketleri

| # | İş Paketi | Durum | Uygulanan Mimari / Dosya Karşılığı |
|---|---|---|---|
| 1 | Veritabanının tasarımı | ✅ Tamamlandı | `Categories`, `Cities`, `Districts`, `Properties`, `Features`, `PropertyFeatures`, `Inquiries`, `AppUsers` |
| 2 | Model ve ViewModellerin oluşturulması | ✅ Tamamlandı | `Models/*` ve `ViewModels/*` (`PropertyFormViewModel`, `DashboardViewModel`, `LoginViewModel`, `UserFormViewModel`) |
| 3 | Veritabanı bağlantısı ve Migration işlemleri | ✅ Tamamlandı | `Data/AppDbContext.cs`, `Migrations/*` ve `Data/DbSeeder.cs` |
| 4 | Repository yapısının oluşturulması | ✅ Tamamlandı | `Repositories/IRepository.cs`, `GenericRepository.cs`, `PropertyRepository.cs`, `CategoryRepository.cs` |
| 5 | Yönetici (Admin) Panelin tasarımı | ✅ Tamamlandı | `Views/Shared/_AdminLayout.cshtml` (Bootstrap 5 + Bootstrap Icons) |
| 6 | Cookie bazlı oturum açma ve yetkilendirme sistemi | ✅ Tamamlandı | `AccountController.cs` (`CookieAuthenticationDefaults.AuthenticationScheme`, `[Authorize(Roles = "Admin,Editor")]`) |
| 7 | Yönetici sayfalarının kodlanması | ✅ Tamamlandı | `AdminController.cs` ve `Views/Admin/*` (Tam CRUD) |
| 8 | En az bir bölümde AJAX metodunun kullanılması | ✅ Tamamlandı | 4 ayrı noktada jQuery `$.ajax` (`TogglePropertyStatusAjax`, `TogglePropertyFeaturedAjax`, `GetDistrictsByCityAjax`, `DeletePropertyAjax`) |
| 9 | Proje kodlarının GitHub platformuna yüklenmesi | ✅ Hazır | `.gitignore`, `.sln` ve proje yapısı GitHub'a yüklenmeye hazır |

---

## Hazır Yönetici Giriş Bilgileri (Cookie Auth)

* **Kullanıcı Adı:** `admin` | **Şifre:** `123456` (Rol: `Admin`)
* **Kullanıcı Adı:** `editor` | **Şifre:** `123456` (Rol: `Editor`)
