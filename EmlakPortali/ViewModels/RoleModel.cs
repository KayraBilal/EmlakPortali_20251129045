using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class RoleModel
    {
        public string? Id { get; set; }

        [Display(Name = "Yetki Adı")]
        [Required(ErrorMessage = "Yetki Adı Giriniz!")]
        public string Name { get; set; }

        [Display(Name = "Üye Sayısı")]
        public int UserCount { get; set; }
    }
}
