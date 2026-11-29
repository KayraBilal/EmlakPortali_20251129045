/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: VERİTABANI KALIBI (SQL Server Tablo Şablonu)
  BU DOSYA NE İŞE YARAR? (Models/Inquiry.cs — MÜŞTERİ TALEPLERİ TABLOSU)
  ----------------------------------------------------------------------
  SQL Server'daki "Inquiries" tablosunun kalıbıdır.
  Vitrin sayfasından müşterilerin gönderdiği Ad Soyad, Telefon, Mesaj ve hangi ilana (PropertyId)
  yazdıkları bilgileri burada saklanır.
*/
using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.Models
{
    public class Inquiry
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [StringLength(120)]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [StringLength(30)]
        [Display(Name = "Telefon")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mesaj alanı zorunludur.")]
        [StringLength(1000)]
        [Display(Name = "Mesaj / Randevu Talebi")]
        public string Message { get; set; } = string.Empty;

        [Display(Name = "Okundu mu?")]
        public bool IsRead { get; set; } = false;

        [Display(Name = "Gönderim Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Hangi ilana talep geldi?
        public int PropertyId { get; set; }
        public Property? Property { get; set; }
    }
}
