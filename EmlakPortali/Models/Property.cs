namespace EmlakPortali.Models
{
    public class Property : BaseEntity
    {
        public string ListingCode { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ListingType { get; set; }
        public int SquareMeters { get; set; }
        public string RoomCount { get; set; }
        public int BuildingAge { get; set; }
        public string? FloorNumber { get; set; }
        public string? HeatingType { get; set; }
        public string Address { get; set; }
        public string PhotoUrl { get; set; }
        public bool IsFeatured { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int CityId { get; set; }
        public City City { get; set; }

        public int DistrictId { get; set; }
        public District District { get; set; }

        public string? UserId { get; set; }
        public AppUser User { get; set; }

        public List<PropertyFeature> PropertyFeatures { get; set; }
        public List<PropertyPhoto> Photos { get; set; }
    }
}
