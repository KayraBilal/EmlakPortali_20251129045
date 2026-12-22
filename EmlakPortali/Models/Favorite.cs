namespace EmlakPortali.Models
{
    public class Favorite : BaseEntity
    {
        public string UserId { get; set; }
        public AppUser User { get; set; }

        public int PropertyId { get; set; }
        public Property Property { get; set; }
    }
}
