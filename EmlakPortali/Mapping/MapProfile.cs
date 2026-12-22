using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Category, CategoryModel>().ReverseMap();
            CreateMap<Feature, FeatureModel>().ReverseMap();
            CreateMap<Property, PropertyModel>();
            CreateMap<PropertyPhoto, PropertyPhotoModel>();
            CreateMap<Inquiry, InquiryModel>();

            // model -> entity donusumunde iliskili tablolar bos gelmesin diye
            CreateMap<PropertyModel, Property>()
                .ForMember(d => d.Category, o => o.Ignore())
                .ForMember(d => d.City, o => o.Ignore())
                .ForMember(d => d.District, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.PropertyFeatures, o => o.Ignore())
                .ForMember(d => d.Photos, o => o.Ignore());
            CreateMap<InquiryModel, Inquiry>()
                .ForMember(d => d.Property, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore());
            CreateMap<AppUser, UserModel>().ReverseMap();
            CreateMap<AppUser, ProfileModel>().ReverseMap();
        }
    }
}
