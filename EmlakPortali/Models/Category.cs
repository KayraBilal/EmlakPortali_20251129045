/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: VERİTABANI KALIBI (SQL Server Tablo Şablonu)
  BU DOSYA NE İŞE YARAR? (Models/Category.cs — KATEGORİLER VERİTABANI TABLOSU)
  ----------------------------------------------------------------------------
  SQL Server'daki "Categories" tablosunun kalıbıdır (Konut, Villa, İş Yeri, Arsa, Yazlık).
  En alttaki Properties listesi sayesinde bir kategorinin içinde hangi ilanlar var bağlanır.
*/
using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Kategori Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [StringLength(50)]
        [Display(Name = "İkon Sınıfı")]
        public string IconClass { get; set; } = "bi-house-door";

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Property
        public ICollection<Property> Properties { get; set; } = new List<Property>();
    }
}
