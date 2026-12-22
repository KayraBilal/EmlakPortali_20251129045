using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class CategoryModel : BaseModel
    {
        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori Adı Giriniz!")]
        public string Name { get; set; }

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "İkon")]
        [Required(ErrorMessage = "İkon Giriniz!")]
        public string Icon { get; set; }

        [Display(Name = "İlan Sayısı")]
        public int PropertyCount { get; set; }
    }
}
