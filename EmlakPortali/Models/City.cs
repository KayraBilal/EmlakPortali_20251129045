/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: VERİTABANI KALIBI (SQL Server Tablo Şablonu)
  BU DOSYA NE İŞE YARAR? (Models/City.cs — İL VE İLÇE VERİTABANI TABLOLARI)
  -------------------------------------------------------------------------
  SQL Server'daki "Cities" (İller) ve "Districts" (İlçeler) tablolarının kalıbıdır.
  Her ilçe CityId üzerinden bir ile bağlıdır (AJAX ile İl seçince İlçeleri getirmek için kullanılır).
*/
using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.Models
{
    public class City
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Şehir adı zorunludur.")]
        [StringLength(60)]
        [Display(Name = "İl Adı")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Plaka Kodu")]
        public int PlateCode { get; set; }

        public ICollection<District> Districts { get; set; } = new List<District>();
        public ICollection<Property> Properties { get; set; } = new List<Property>();
    }

    public class District
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "İlçe adı zorunludur.")]
        [StringLength(80)]
        [Display(Name = "İlçe Adı")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "İl")]
        public int CityId { get; set; }
        public City? City { get; set; }

        public ICollection<Property> Properties { get; set; } = new List<Property>();
    }
}
