/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: BACKEND (Arka Plan)
  BU DOSYA NE İŞE YARAR? (Program.cs — ANA ŞALTER / BAŞLANGIÇ DOSYASI)
  --------------------------------------------------------------------
  Projeyi çalıştırdığında ilk çalışan ana dosyadır. Bütün sistem parçaları burada açılır.
*/
using EmlakPortali.Data;
using EmlakPortali.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

// Web uygulamasını kuracak "inşaatçı" (builder) nesnesini oluşturur
var builder = WebApplication.CreateBuilder(args);

// MVC (Model - View - Controller) yapısını sisteme ekler
builder.Services.AddControllersWithViews();

// SQL Server veritabanı bağlantısını açar.
// appsettings.json dosyasındaki "DefaultConnection" adresini okuyup AppDbContext'e verir.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// DEPENDENCY INJECTION (Bağımlılık Enjeksiyonu):
// AddScoped = "Her tarayıcı isteğinde bu Repository işçilerinden bir tane hazır ver" demektir.
// Böylece Controller'lar içinde sürekli "new PropertyRepository()" yazmak zorunda kalmayız.
builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// COOKIE (ÇEREZ) BAZLI OTURUM AÇMA AYARLARI:
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "EmlakPortali_20251129045_Auth"; // Tarayıcıda saklanacak biletin adı
        options.Cookie.HttpOnly = true;                        // JavaScript ile çalınmasını engeller (güvenlik)
        options.LoginPath = "/Account/Login";                  // Giriş yapmamış kişi buraya yönlendirilir
        options.LogoutPath = "/Account/Logout";                // Çıkış adresi
        options.AccessDeniedPath = "/Account/AccessDenied";    // Yetkisi yetmeyen kişi buraya yönlendirilir
        options.ExpireTimeSpan = TimeSpan.FromDays(7);         // Bilet 7 gün geçerli kalır
        options.SlidingExpiration = true;                      // Siteyi kullandıkça süre otomatik uzar
    });

// Yetkilendirme ([Authorize]) sistemini aktif eder
builder.Services.AddAuthorization();

// Yukarıdaki tüm ayarlarla uygulamayı inşa eder
var app = builder.Build();

// İLK AÇILIŞTA VERİTABANI KONTROLÜ (DbSeeder):
// Uygulama ayağa kalkarken tablolar yoksa kurar, boşsa örnek ilanları ve admin hesabını ekler.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbSeeder.SeedAsync(services);
}

// Hata yakalama (Canlı ortamda detaylı hata gizlenir)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();   // wwwroot klasöründeki fotoğraf, CSS ve JS dosyalarının açılmasını sağlar
app.UseRouting();       // Tarayıcıdaki URL adreslerini (/Admin/Properties gibi) Controller'lara yönlendirir

app.UseAuthentication(); // ÖNCE: "Sen kimsin?" (Cookie biletini okur)
app.UseAuthorization();  // SONRA: "Bu sayfaya girmeye yetkin var mı?" ([Authorize] kontrolü yapar)

// Varsayılan açılış rotası: Adres çubuğuna sadece localhost:5145 yazılırsa Admin/Index'i açar
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Admin}/{action=Index}/{id?}");

// Web sunucusunu başlatır ve istekleri dinlemeye başlar
app.Run();
