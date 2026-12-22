# Emlak Portalı

İnternet Programcılığı I dersi final projesi.

- Öğrenci: Bilal Şafak - 20251129045
- Konu: Emlak Portalı (öğrenci numarasının son hanesi 5)
- Tanıtım videosu: https://www.youtube.com/watch?v=VIDEO_LINKI

## Proje Hakkında

Satılık ve kiralık gayrimenkul ilanlarının yayınlandığı bir ilan sitesi. Projede üç bölüm var:

**Site (ziyaretçi tarafı):** Ana sayfada vitrin ilanları, kategoriler ve son eklenen ilanlar listeleniyor. İlanlar sayfasında ilan tipi, kategori, il, ilçe, oda sayısı ve fiyat aralığına göre filtreleme ve sıralama yapılabiliyor. İlan detay sayfasında ilanın fotoğraf galerisi, bilgileri, özellikleri ve benzer ilanlar görünüyor; buradan ilan sahibine mesaj gönderilebiliyor. Ayrıca Hakkımızda ve İletişim sayfaları var.

**Üye sayfaları:** Siteye kayıt olan kullanıcı ilanları favorilerine ekleyebiliyor, kendi ilanını fotoğraflarıyla birlikte verebiliyor, ilanlarını düzenleyip silebiliyor ve gönderdiği mesajları görebiliyor. Üyelerin verdiği ilanlar önce pasif olarak kaydediliyor, yönetici veya danışman onayladıktan sonra sitede görünüyor. Profil sayfasından bilgiler, fotoğraf ve parola değiştirilebiliyor.

**Yönetim paneli:** SB Admin 2 teması kullanıldı. Panelde ilan, kategori, ilan özelliği, mesaj, üye ve yetki yönetimi yapılıyor. Ana sayfada özet kartları, son gelen mesajlar ve kategorilere göre ilan sayısı grafiği var.

## Kullanılan Teknolojiler

- Visual Studio 2022, .NET 8 ASP.NET Core MVC
- SQL Server (LocalDB), Entity Framework Core 8 - Code First
- Repository yapısı (GenericRepository ve tablolara özel repository sınıfları)
- ASP.NET Core Identity ve Cookie ile oturum yönetimi
- Rol yönetimi: Admin, Danisman, Uye
- AutoMapper (Model - ViewModel dönüşümleri)
- SignalR (yönetim panelinde canlı bildirimler)
- jQuery AJAX
- Bootstrap 5 (site), SB Admin 2 / Bootstrap 4 (yönetim paneli)
- AspNetCoreHero.ToastNotification (Notyf bildirimleri)

## Yetkiler

| Yetki | Yapabildikleri |
|-------|----------------|
| Admin | Yönetim panelinin tamamı, üye ve yetki yönetimi dahil |
| Danisman | Yönetim panelinde ilan, kategori, özellik ve mesaj işlemleri |
| Uye | Favoriler, ilan verme, kendi ilanlarını yönetme, mesaj gönderme |

Siteden kayıt olan kullanıcıya otomatik olarak Uye yetkisi veriliyor. Parola en az 6 karakter olmalı, büyük-küçük harf, rakam ve özel karakter içermeli. Üst üste 3 hatalı girişte hesap 3 dakika kilitleniyor.

## AJAX Kullanılan Yerler

- İlan Özellikleri sayfasında ekleme, düzenleme, silme ve listeleme (sayfa yenilenmeden)
- İlan listesinde aktif/pasif ve vitrin butonları
- İlan düzenleme sayfasında galeri fotoğraflarını silme
- Mesajlar sayfasında okundu/okunmadı işaretleme
- İlan formlarında ve aramada il seçilince ilçelerin gelmesi
- Sitede ilan kartlarındaki favori butonu

## SignalR

`Hubs/GeneralHub.cs` hub'ı `/general-hub` adresinde çalışıyor. İlan, kategori, üye eklendiğinde veya siteden yeni mesaj geldiğinde yönetim panelinin ana sayfasındaki sayılar sayfa yenilenmeden güncelleniyor ve bildirim gösteriliyor.

## Klasör Yapısı

```
EmlakPortali
├── Controllers     Account, Home, Member, Admin, Property, Category, Feature, Inquiry, User, Role
├── Hubs            GeneralHub
├── Localisation    Identity hata mesajlarının Türkçesi
├── Mapping         AutoMapper MapProfile
├── Migrations
├── Models          Tablolar, AppDbContext, SeedData
├── Repositories    GenericRepository ve diğer repository sınıfları
├── ViewModels
├── Views
└── wwwroot         css, js, sbadmin, userPhotos, propertyPhotos
```

## Fotoğraflar

Her ilanın bir kapak fotoğrafı ve en fazla 10 galeri fotoğrafı olabiliyor. Galeri fotoğrafları `PropertyPhotos` tablosunda tutuluyor, yüklenen dosyalar `wwwroot/propertyPhotos` klasörüne kaydediliyor. İlan detay sayfasında fotoğraflar kaydırmalı galeri (carousel) olarak gösteriliyor.

## Veritabanı Tabloları

Categories, Cities, Districts, Features, Properties, PropertyFeatures, PropertyPhotos, Inquiries, Favorites ve Identity tabloları (AspNetUsers, AspNetRoles, AspNetUserRoles ...).

## Çalıştırma

1. `EmlakPortali_20251129045.sln` dosyasını Visual Studio 2022 ile açın.
2. Bağlantı cümlesi `appsettings.json` içinde `sqlCon` adıyla duruyor. Varsayılan olarak LocalDB kullanılıyor, gerekirse kendi SQL Server adınızı yazın.
3. Projeyi çalıştırın. Uygulama ilk açılışta migration'ı uygulayıp veritabanını (`EmlakPortaliDB`) oluşturuyor ve örnek verileri ekliyor. İsterseniz Package Manager Console'dan `Update-Database` komutuyla da oluşturabilirsiniz.

Örnek veriler: 5 kategori, 5 il ve ilçeleri, 9 ilan özelliği, galeri fotoğraflarıyla birlikte 8 ilan, birkaç mesaj ve favori.

## Deneme Hesapları

| Kullanıcı Adı | Parola | Yetki |
|---------------|--------|-------|
| admin | Admin.123 | Admin |
| danisman | Danisman.123 | Danisman |
| uye | Uye.123 | Uye |
