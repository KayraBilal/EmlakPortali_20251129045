/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: VERİTABANI KALIBI (SQL Server Tablo Şablonu)
  BU DOSYA NE İŞE YARAR? (Models/AppUser.cs — YÖNETİCİLER / KULLANICILAR TABLOSU)
  -------------------------------------------------------------------------------
  SQL Server'daki "AppUsers" tablosunun kalıbıdır.
  Yönetim paneline Cookie ile giriş yapan admin ve editor kullanıcılarının Ad Soyad,
  Kullanıcı Adı, E-posta, Şifre ve Rol (Admin / Editor) bilgileri bu tabloda tutulur.
*/
using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.Models
{
    public class AppUser
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [StringLength(60)]
        [Display(Name = "Kullanıcı Adı")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress]
        [StringLength(120)]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(200)]
        [Display(Name = "Şifre")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        [Display(Name = "Yetki Rolü")]
        public string Role { get; set; } = "Admin"; // Admin | Editor

        [StringLength(30)]
        [Display(Name = "Telefon")]
        public string? Phone { get; set; }

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Kayıt Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
