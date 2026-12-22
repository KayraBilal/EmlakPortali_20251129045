namespace EmlakPortali.Models
{
    public class City : BaseEntity
    {
        public string Name { get; set; }
        public int PlateCode { get; set; }

        public List<District> Districts { get; set; }
    }
}
