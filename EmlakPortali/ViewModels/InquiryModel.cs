using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class InquiryModel : BaseModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Telefon")]
        [Required(ErrorMessage = "Telefon Giriniz!")]
        public string Phone { get; set; }

        [Display(Name = "Konu")]
        public string? Subject { get; set; }

        [Display(Name = "Mesaj")]
        [Required(ErrorMessage = "Mesaj Giriniz!")]
        public string Message { get; set; }

        [Display(Name = "Okundu")]
        public bool IsRead { get; set; }

        public int? PropertyId { get; set; }
        public string? PropertyTitle { get; set; }
        public string? PropertyListingCode { get; set; }
    }
}
