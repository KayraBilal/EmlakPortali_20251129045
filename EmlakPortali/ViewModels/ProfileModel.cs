using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class ProfileModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        public string? UserName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Telefon")]
        public string? PhoneNumber { get; set; }

        // bos birakilirsa parola degismez
        [Display(Name = "Yeni Parola")]
        public string? Password { get; set; }

        [Display(Name = "Yeni Parola Tekrar")]
        [Compare("Password", ErrorMessage = "Parola Tekrarı Tutarsız!")]
        public string? PasswordConfirm { get; set; }

        [Display(Name = "Fotoğraf")]
        public string? PhotoUrl { get; set; }

        [Display(Name = "Fotoğraf")]
        public IFormFile? PhotoFile { get; set; }
    }
}
