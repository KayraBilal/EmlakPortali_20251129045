/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: VERİTABANI KALIBI (SQL Server Tablo Şablonu)
  BU DOSYA NE İŞE YARAR? (Models/Property.cs — İLANLAR VERİTABANI TABLOSU)
  ------------------------------------------------------------------------
  SQL Server'daki "Properties" (Emlak İlanları) tablosunun BOŞ KALIBIDIR.
  İçinde gerçek veri yoktur; sadece hangi sütunların ve kuralların olacağını tarif eder.
*/
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmlakPortali.Models
{
    public class Property
    {
        [Key] // Primary Key: Her ilanın 1, 2, 3... diye otomatik artan benzersiz kimlik numarası
        public int Id { get; set; }

        [Required]             // Boş bırakılamaz (NOT NULL)
        [StringLength(30)]     // En fazla 30 karakter uzunluğunda olabilir
        [Display(Name = "İlan No")] // Ekranda etiket olarak yazacak Türkçe isim
        public string ListingCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "İlan başlığı zorunludur.")]
        [StringLength(180, ErrorMessage = "Başlık en fazla 180 karakter olabilir.")]
        [Display(Name = "İlan Başlığı")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "İlan açıklaması zorunludur.")]
        [Display(Name = "Detaylı Açıklama")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fiyat alanı zorunludur.")]
        [Column(TypeName = "decimal(18,2)")] // SQL Server'da kuruşlu para formatı (18 basamak, 2 ondalık)
        [Display(Name = "Fiyat (₺)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "İşlem türü seçilmelidir.")]
        [StringLength(30)]
        [Display(Name = "İşlem Türü")]
        public string ListingType { get; set; } = "Satılık"; // "Satılık" veya "Kiralık"

        [Required(ErrorMessage = "Metrekare alanı zorunludur.")]
        [Display(Name = "Brüt m²")]
        public int SquareMeters { get; set; }

        [Required(ErrorMessage = "Oda sayısı zorunludur.")]
        [StringLength(30)]
        [Display(Name = "Oda Sayısı")]
        public string RoomCount { get; set; } = "3+1";

        [Display(Name = "Bina Yaşı")]
        public int BuildingAge { get; set; }

        [StringLength(40)]
        [Display(Name = "Bulunduğu Kat")]
        public string FloorNumber { get; set; } = "3. Kat";

        [StringLength(60)]
        [Display(Name = "Isıtma Tipi")]
        public string HeatingType { get; set; } = "Doğalgaz (Kombi)";

        [Required(ErrorMessage = "Açık adres zorunludur.")]
        [StringLength(350)]
        [Display(Name = "Açık Adres")]
        public string Address { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Kapak Fotoğrafı URL")]
        public string ImageUrl { get; set; } = "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?auto=format&fit=crop&w=900&q=80";

        [StringLength(100)]
        [Display(Name = "Danışman Adı")]
        public string AgentName { get; set; } = "Bilal Şafak";

        [StringLength(30)]
        [Display(Name = "Danışman Telefon")]
        public string AgentPhone { get; set; } = "0532 000 00 45";

        // bool = Sadece true (Evet) veya false (Hayır) değeri alır (AJAX switch butonları bunları değiştirir)
        [Display(Name = "Vitrin İlanı mı?")]
        public bool IsFeatured { get; set; } = false;

        [Display(Name = "Yayında mı?")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Eklenme Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // FOREIGN KEY (YABANCI ANAHTAR) İLİŞKİLERİ:
        // Bu ilan hangi kategoriye, hangi ile ve hangi ilçeye bağlı?
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; } // Veritabanında tutulan Kategori ID numarası
        public Category? Category { get; set; } // Include() ile gelen Kategori nesnesi (Navigation Property)

        [Display(Name = "İl")]
        public int CityId { get; set; }
        public City? City { get; set; }

        [Display(Name = "İlçe")]
        public int DistrictId { get; set; }
        public District? District { get; set; }

        // Bu ilana bağlı özellikler (PropertyFeatures) ve gelen müşteri mesajları (Inquiries)
        public ICollection<PropertyFeature> PropertyFeatures { get; set; } = new List<PropertyFeature>();
        public ICollection<Inquiry> Inquiries { get; set; } = new List<Inquiry>();
    }
}
