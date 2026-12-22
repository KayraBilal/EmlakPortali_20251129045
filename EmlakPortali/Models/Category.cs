namespace EmlakPortali.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string Icon { get; set; }

        public List<Property> Properties { get; set; }
    }
}
