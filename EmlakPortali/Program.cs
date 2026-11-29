/*
  BU DOSYA NE İŞE YARAR? (Program.cs — ANA ŞALTER / BAŞLANGIÇ DOSYASI)
  --------------------------------------------------------------------
  Projeyi çalıştırdığında ilk çalışan ana dosyadır. Bütün sistem parçaları burada açılır:
  1) SQL Server veritabanı bağlantısı (appsettings.json içindeki DefaultConnection).
  2) Repository sınıflarının sisteme tanıtılması (AddScoped).
  3) Cookie (çerez) tabanlı giriş ve yetki ayarları (LoginPath, LogoutPath, AccessDeniedPath).
  4) İlk açılışta veritabanı boşsa örnek ilanları ve admin hesabını yükleyen DbSeeder.
*/
using EmlakPortali.Data;
using EmlakPortali.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// SQL Server veritabanı bağlantısı (appsettings.json içindeki DefaultConnection)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository sınıflarının sisteme tanıtılması
builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// Cookie tabanlı oturum açma ayarları
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "EmlakPortali_20251129045_Auth";
        options.Cookie.HttpOnly = true;
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// İlk açılışta veritabanını güncelle ve başlangıç verilerini ekle
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbSeeder.SeedAsync(services);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Admin}/{action=Index}/{id?}");

app.Run();
