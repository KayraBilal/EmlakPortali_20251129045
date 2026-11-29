# 🚌 Otobüs Çalışma Notları (Sınav Öncesi Silinecek Geçici Dosya)

Bu dosya, içine yorum satırı yazılamayan ayar dosyalarını (`.json`, `.csproj`, `.sln`) ve sorularından çıkardığım en kritik **6 temel kavramı** tablette 2 dakikada tekrar edebilmen için eklendi.

---

## 1. Yorum Yazılamayan Ayar Dosyaları Ne İşe Yarar?

| Dosya | Kullanılan Dil / Format | Ne İşe Yarar? |
| :--- | :--- | :--- |
| **`EmlakPortali/appsettings.json`** | **JSON** (Ayar Formatı) | SQL Server veritabanının adresi (`DefaultConnection`) ve veritabanı adı (`EmlakPortaliDb_20251129045`) burada yazar. |
| **`EmlakPortali/EmlakPortali.csproj`** | **XML** (Proje Kimliği) | Projenin `.NET 8.0` olduğu ve dışarıdan yüklenen NuGet paketleri (`EntityFrameworkCore.SqlServer`, `Tools`, `Design`) burada listelenir. |
| **`EmlakPortali/Properties/launchSettings.json`** | **JSON** | Projenin hangi adreste (`http://localhost:5145`) açılacağını belirler. |
| **`EmlakPortali_20251129045.sln`** | **Visual Studio Çözümü** | Visual Studio 2022'de çift tıklayıp tüm projeyi açtığımız ana dosyadır. |
| **`.gitignore`** | **Git Kural Listesi** | `bin/`, `obj/`, `.vs/` gibi bilgisayarın kendi ürettiği ağır/gereksiz klasörleri GitHub'a yükleme der. |
| **`baslat.cmd`** | **Windows Batch (CMD)** | Çift tıklayınca önce SQL Server LocalDB'yi, sonra siteyi tek hamlede başlatan kısayoldur. |

---

## 2. Sınavda Karıştırabileceğin 6 Kritik Kavram (Tek Cümlede!)

1. **`[HttpGet]` vs `[HttpPost]`:**
   * **`[HttpGet]`** = Sayfayı tarayıcıda **açmak / görmek**.
   * **`[HttpPost]`** = Sayfadaki bir **formu doldurup "Kaydet / Giriş Yap" butonuna basmak**.
2. **`ViewBag` vs `TempData`:**
   * **`ViewBag`** = Controller'dan View'a o anki sayfa için ekstra küçük veri taşır *(örn. filtredeki kategori listesi)*.
   * **`TempData`** = Sayfa yönlendirilse bile (Redirect) bir sonraki sayfada **1 kez görünüp kaybolan** mesajdır *(örn. "İlan başarıyla eklendi!" yeşil uyarısı)*.
3. **`async` / `await` / `Task`:**
   * Veritabanından veri gelmesini beklerken sitenin donmamasını sağlayan **asenkron** çalışma kelimeleridir. (`await` = *"SQL Server'dan cevap gelene kadar bekle, gelince devam et"*).
4. **`return View()` vs `return Json()`:**
   * **`return View(...)`** = Kullanıcıya yeni bir **HTML (`.cshtml`) sayfası** açar.
   * **`return Json(...)`** = **AJAX** metotlarında kullanılır; sayfa açmaz, sadece arka planda küçük bir *"tamam güncellendi"* verisi yollar.
5. **`Models` vs `ViewModels`:**
   * **`Models`** = SQL Server'da **gerçek tablosu olan** kalıp.
   * **`ViewModels`** = Veritabanı tablosu **olmayan**, sadece ekrandaki form/sayfa için hazırlanmış özel paket.
6. **`AppDbContext` vs `Repositories`:**
   * **`AppDbContext`** = C# ile SQL Server arasındaki **telefon hattı / tercüman**.
   * **`Repositories`** = O telefonu eline alıp SQL Server'ı arayan ve ekle/sil/güncelle işini yapan **arşiv görevlisi**.
