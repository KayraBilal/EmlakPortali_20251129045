namespace EmlakPortali.Models
{
    public class PropertyPhoto : BaseEntity
    {
        public string PhotoUrl { get; set; }

        public int PropertyId { get; set; }
        public Property Property { get; set; }
    }
}
