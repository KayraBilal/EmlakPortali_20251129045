using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class UserModel
    {
        public string? Id { get; set; }

        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        public string UserName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Telefon")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Parola")]
        public string? Password { get; set; }

        [Display(Name = "Yetki")]
        public string? Role { get; set; }

        [Display(Name = "Fotoğraf")]
        public string? PhotoUrl { get; set; }
    }
}
