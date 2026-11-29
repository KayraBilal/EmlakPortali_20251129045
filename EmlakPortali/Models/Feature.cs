/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: VERİTABANI KALIBI (SQL Server Tablo Şablonu)
  BU DOSYA NE İŞE YARAR? (Models/Feature.cs — İLAN ÖZELLİKLERİ TABLOLARI)
  -----------------------------------------------------------------------
  SQL Server'daki "Features" (Asansör, Otopark, Havuz vb.) ve hangi ilanda hangi özelliklerin
  olduğunu eşleştiren "PropertyFeatures" ara tablosunun kalıbıdır.
*/
using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.Models
{
    public class Feature
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Özellik adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Özellik Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "İkon Sınıfı")]
        public string IconClass { get; set; } = "bi-check2-circle";

        [Display(Name = "Grup (İç / Dış / Konum)")]
        [StringLength(50)]
        public string GroupName { get; set; } = "Genel Özellikler";

        public ICollection<PropertyFeature> PropertyFeatures { get; set; } = new List<PropertyFeature>();
    }

    public class PropertyFeature
    {
        public int Id { get; set; }

        public int PropertyId { get; set; }
        public Property? Property { get; set; }

        public int FeatureId { get; set; }
        public Feature? Feature { get; set; }
    }
}
