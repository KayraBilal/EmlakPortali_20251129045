namespace EmlakPortali.ViewModels
{
    public class PropertyPhotoModel : BaseModel
    {
        public string PhotoUrl { get; set; }
        public int PropertyId { get; set; }

        public string PhotoSrc
        {
            get
            {
                if (PhotoUrl.StartsWith("http"))
                    return PhotoUrl;
                return "/propertyPhotos/" + PhotoUrl;
            }
        }
    }
}
