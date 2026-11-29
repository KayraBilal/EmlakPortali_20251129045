/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: EKRAN / FORM VERİ PAKETİ (Veritabanı tablosu değildir)
  BU DOSYA NE İŞE YARAR? (ViewModels/PropertyFormViewModel.cs — İLAN FORMU PAKETİ)
  --------------------------------------------------------------------------------
  Veritabanı tablosu DEĞİLDİR. İlan Ekle (CreateProperty) ve İlan Düzenle (EditProperty)
  sayfalarında kullanılır. Models/Property'den farkı: içinde bilgisayardan fotoğraf yüklemek
  için ImageFile (IFormFile) ve formdaki açılır kutular için Kategori/İl/İlçe listeleri de vardır.
*/
using System.ComponentModel.DataAnnotations;
using EmlakPortali.Models;
using Microsoft.AspNetCore.Http;

namespace EmlakPortali.ViewModels
{
    public class PropertyFormViewModel
    {
        public int Id { get; set; }

        [Display(Name = "İlan No")]
        public string ListingCode { get; set; } = $"EML-{DateTime.Now:yyMM}-{Random.Shared.Next(1000, 9999)}";

        [Required(ErrorMessage = "İlan başlığı zorunludur.")]
        [StringLength(180, ErrorMessage = "Başlık en fazla 180 karakter olabilir.")]
        [Display(Name = "İlan Başlığı")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Detaylı açıklama zorunludur.")]
        [Display(Name = "Detaylı Açıklama")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fiyat alanı zorunludur.")]
        [Range(1000, 1000000000, ErrorMessage = "Lütfen geçerli bir fiyat giriniz.")]
        [Display(Name = "Fiyat (₺)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "İşlem türü seçiniz.")]
        [Display(Name = "İşlem Türü")]
        public string ListingType { get; set; } = "Satılık";

        [Required(ErrorMessage = "Metrekare alanı zorunludur.")]
        [Range(10, 50000, ErrorMessage = "Metrekare 10 ile 50.000 arasında olmalıdır.")]
        [Display(Name = "Brüt m²")]
        public int SquareMeters { get; set; } = 120;

        [Required(ErrorMessage = "Oda sayısı seçiniz.")]
        [Display(Name = "Oda Sayısı")]
        public string RoomCount { get; set; } = "3+1";

        [Range(0, 100, ErrorMessage = "Bina yaşı 0 ile 100 arasında olmalıdır.")]
        [Display(Name = "Bina Yaşı")]
        public int BuildingAge { get; set; } = 0;

        [Display(Name = "Bulunduğu Kat")]
        public string FloorNumber { get; set; } = "3. Kat";

        [Display(Name = "Isıtma Tipi")]
        public string HeatingType { get; set; } = "Doğalgaz (Kombi)";

        [Required(ErrorMessage = "Açık adres zorunludur.")]
        [StringLength(350)]
        [Display(Name = "Açık Adres")]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Kapak Görseli URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Bilgisayardan Fotoğraf Yükle")]
        public IFormFile? ImageFile { get; set; }

        [Required(ErrorMessage = "Danışman adı zorunludur.")]
        [Display(Name = "Sorumlu Emlak Danışmanı")]
        public string AgentName { get; set; } = "Bilal Şafak";

        [Required(ErrorMessage = "Danışman telefonu zorunludur.")]
        [Display(Name = "Danışman Telefonu")]
        public string AgentPhone { get; set; } = "0532 202 50 45";

        [Display(Name = "Vitrin İlanı Olarak Öne Çıkar")]
        public bool IsFeatured { get; set; } = true;

        [Display(Name = "İlan Yayında (Aktif)")]
        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "İl seçimi zorunludur.")]
        [Display(Name = "İl")]
        public int CityId { get; set; }

        [Required(ErrorMessage = "İlçe seçimi zorunludur.")]
        [Display(Name = "İlçe")]
        public int DistrictId { get; set; }

        [Display(Name = "İlan Özellikleri")]
        public List<int> SelectedFeatureIds { get; set; } = new();

        // Açılır listeler için yardımcı koleksiyonlar
        public List<Category> Categories { get; set; } = new();
        public List<City> Cities { get; set; } = new();
        public List<District> Districts { get; set; } = new();
        public List<Feature> AvailableFeatures { get; set; } = new();
    }
}
