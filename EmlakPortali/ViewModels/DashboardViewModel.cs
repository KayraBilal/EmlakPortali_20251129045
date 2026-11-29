/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: EKRAN / FORM VERİ PAKETİ (Veritabanı tablosu değildir)
  BU DOSYA NE İŞE YARAR? (ViewModels/DashboardViewModel.cs — DASHBOARD ÖZET PAKETİ)
  ---------------------------------------------------------------------------------
  Veritabanı tablosu DEĞİLDİR. Yönetim panelinin ilk ekranında (Views/Admin/Index.cshtml)
  gösterilen 4 renkli istatistik kartının sayılarını (Toplam İlan, Satılık/Kiralık,
  Portföy Değeri, Müşteri Talepleri) ve son ilan/mesaj listelerini tek pakette taşır.
*/
using EmlakPortali.Models;

namespace EmlakPortali.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProperties { get; set; }
        public int ActiveProperties { get; set; }
        public int ForSaleCount { get; set; }
        public int ForRentCount { get; set; }
        public int FeaturedCount { get; set; }
        public int TotalCategories { get; set; }
        public int TotalInquiries { get; set; }
        public int UnreadInquiries { get; set; }
        public decimal TotalPortfolioValue { get; set; }

        public List<Property> RecentProperties { get; set; } = new();
        public List<Inquiry> RecentInquiries { get; set; } = new();
        public List<CategorySummaryViewModel> CategorySummaries { get; set; } = new();
    }

    public class CategorySummaryViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string IconClass { get; set; } = "bi-house-door";
        public bool IsActive { get; set; }
        public int PropertyCount { get; set; }
    }
}
