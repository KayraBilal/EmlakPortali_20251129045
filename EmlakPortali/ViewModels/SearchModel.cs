namespace EmlakPortali.ViewModels
{
    public class SearchModel
    {
        public string? Text { get; set; }
        public int? CategoryId { get; set; }
        public int? CityId { get; set; }
        public int? DistrictId { get; set; }
        public string? ListingType { get; set; }
        public string? RoomCount { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Sort { get; set; }
    }
}
