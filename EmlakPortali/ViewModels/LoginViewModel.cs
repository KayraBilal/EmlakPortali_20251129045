/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: EKRAN / FORM VERİ PAKETİ (Veritabanı tablosu değildir)
  BU DOSYA NE İŞE YARAR? (ViewModels/LoginViewModel.cs — GİRİŞ EKRANI FORM PAKETİ)
  --------------------------------------------------------------------------------
  Veritabanı tablosu DEĞİLDİR. Sadece giriş ekranındaki (Views/Account/Login.cshtml)
  3 kutucuğu (Kullanıcı Adı/E-posta, Şifre, Beni Hatırla) taşımak ve boş bırakıldığında
  Türkçe hata mesajı göstermek için kullanılır.
*/
using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Kullanıcı adı veya e-posta giriniz.")]
        [Display(Name = "Kullanıcı Adı veya E-posta")]
        public string UsernameOrEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre alanı zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Oturumu Açık Tut (Cookie)")]
        public bool RememberMe { get; set; } = true;

        public string? ReturnUrl { get; set; }
    }
}
