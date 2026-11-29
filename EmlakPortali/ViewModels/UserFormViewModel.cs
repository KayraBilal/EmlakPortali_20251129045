/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: EKRAN / FORM VERİ PAKETİ (Veritabanı tablosu değildir)
  BU DOSYA NE İŞE YARAR? (ViewModels/UserFormViewModel.cs — YENİ YÖNETİCİ FORM PAKETİ)
  ------------------------------------------------------------------------------------
  Veritabanı tablosu DEĞİLDİR. Views/Admin/Users.cshtml sayfasındaki "Yeni Yönetici Ekle"
  formunun alanlarını (Ad Soyad, Kullanıcı Adı, E-posta, Şifre, Rol) doğrulamak için kullanılır.
*/
using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class UserFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [StringLength(60)]
        [Display(Name = "Kullanıcı Adı")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [MinLength(4, ErrorMessage = "Şifre en az 4 karakter olmalıdır.")]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Rol seçiniz.")]
        [Display(Name = "Yetki Rolü")]
        public string Role { get; set; } = "Admin";

        [Display(Name = "Telefon")]
        public string? Phone { get; set; }
    }
}
