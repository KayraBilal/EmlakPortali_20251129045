using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class PropertyModel : BaseModel
    {
        [Display(Name = "İlan No")]
        public string? ListingCode { get; set; }

        [Display(Name = "İlan Başlığı")]
        [Required(ErrorMessage = "İlan Başlığı Giriniz!")]
        [StringLength(150, ErrorMessage = "Başlık en fazla 150 karakter olabilir!")]
        public string Title { get; set; }

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Açıklama Giriniz!")]
        public string Description { get; set; }

        [Display(Name = "Fiyat (TL)")]
        [Required(ErrorMessage = "Fiyat Giriniz!")]
        [Range(1, 1000000000, ErrorMessage = "Geçerli bir fiyat giriniz!")]
        public decimal Price { get; set; }

        [Display(Name = "İlan Tipi")]
        [Required(ErrorMessage = "İlan Tipi Seçiniz!")]
        public string ListingType { get; set; }

        [Display(Name = "Metrekare")]
        [Required(ErrorMessage = "Metrekare Giriniz!")]
        [Range(1, 100000, ErrorMessage = "Geçerli bir metrekare giriniz!")]
        public int SquareMeters { get; set; }

        [Display(Name = "Oda Sayısı")]
        [Required(ErrorMessage = "Oda Sayısı Seçiniz!")]
        public string RoomCount { get; set; }

        [Display(Name = "Bina Yaşı")]
        [Range(0, 200, ErrorMessage = "Geçerli bir bina yaşı giriniz!")]
        public int BuildingAge { get; set; }

        [Display(Name = "Bulunduğu Kat")]
        public string? FloorNumber { get; set; }

        [Display(Name = "Isıtma")]
        public string? HeatingType { get; set; }

        [Display(Name = "Adres")]
        [Required(ErrorMessage = "Adres Giriniz!")]
        public string Address { get; set; }

        [Display(Name = "Fotoğraf")]
        public string? PhotoUrl { get; set; }

        [Display(Name = "Kapak Fotoğrafı")]
        public IFormFile? PhotoFile { get; set; }

        [Display(Name = "Galeri Fotoğrafları")]
        public List<IFormFile>? PhotoFiles { get; set; }

        public List<PropertyPhotoModel> Photos { get; set; } = new List<PropertyPhotoModel>();

        [Display(Name = "Vitrinde Göster")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Kategori")]
        [Range(1, int.MaxValue, ErrorMessage = "Kategori Seçiniz!")]
        public int CategoryId { get; set; }

        [Display(Name = "İl")]
        [Range(1, int.MaxValue, ErrorMessage = "İl Seçiniz!")]
        public int CityId { get; set; }

        [Display(Name = "İlçe")]
        [Range(1, int.MaxValue, ErrorMessage = "İlçe Seçiniz!")]
        public int DistrictId { get; set; }

        [Display(Name = "Özellikler")]
        public List<int> FeatureIds { get; set; } = new List<int>();

        public string? CategoryName { get; set; }
        public string? CityName { get; set; }
        public string? DistrictName { get; set; }
        public string? UserId { get; set; }
        public string? UserFullName { get; set; }
        public string? UserPhoneNumber { get; set; }

        // fotograf ya internetten link ya da propertyPhotos klasorundeki dosya
        public string PhotoSrc
        {
            get
            {
                if (string.IsNullOrEmpty(PhotoUrl))
                    return "/propertyPhotos/no-photo.svg";
                if (PhotoUrl.StartsWith("http"))
                    return PhotoUrl;
                return "/propertyPhotos/" + PhotoUrl;
            }
        }
    }
}
