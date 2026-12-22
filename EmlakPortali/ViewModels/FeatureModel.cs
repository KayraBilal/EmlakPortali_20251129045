using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class FeatureModel : BaseModel
    {
        [Display(Name = "Özellik Adı")]
        public string Name { get; set; }

        [Display(Name = "Grup")]
        public string GroupName { get; set; }
    }
}
