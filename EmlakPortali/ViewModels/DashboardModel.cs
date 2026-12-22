namespace EmlakPortali.ViewModels
{
    public class DashboardModel
    {
        public int PropertyCount { get; set; }
        public int ActivePropertyCount { get; set; }
        public int CategoryCount { get; set; }
        public int UnreadInquiryCount { get; set; }
        public int UserCount { get; set; }
        public int SaleCount { get; set; }
        public int RentCount { get; set; }

        public List<InquiryModel> LastInquiries { get; set; }
        public List<CategoryModel> Categories { get; set; }
    }
}
