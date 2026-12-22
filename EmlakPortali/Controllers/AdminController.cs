using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin,Danisman")]
    public class AdminController : Controller
    {
        private readonly PropertyRepository _propertyRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly InquiryRepository _inquiryRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public AdminController(PropertyRepository propertyRepository, CategoryRepository categoryRepository, InquiryRepository inquiryRepository, UserManager<AppUser> userManager, IMapper mapper)
        {
            _propertyRepository = propertyRepository;
            _categoryRepository = categoryRepository;
            _inquiryRepository = inquiryRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var properties = await _propertyRepository.GetAllAsync();
            var inquiries = await _inquiryRepository.GetAllWithPropertyAsync();
            var categories = await _categoryRepository.GetAllAsync();

            var categoryModels = _mapper.Map<List<CategoryModel>>(categories);
            foreach (var item in categoryModels)
            {
                item.PropertyCount = properties.Count(p => p.CategoryId == item.Id);
            }

            var model = new DashboardModel();
            model.PropertyCount = properties.Count;
            model.ActivePropertyCount = properties.Count(p => p.IsActive == true);
            model.CategoryCount = categories.Count(c => c.IsActive == true);
            model.UnreadInquiryCount = inquiries.Count(i => i.IsRead == false);
            model.UserCount = _userManager.Users.Count();
            model.SaleCount = properties.Count(p => p.ListingType == "Satılık");
            model.RentCount = properties.Count(p => p.ListingType == "Kiralık");
            model.LastInquiries = _mapper.Map<List<InquiryModel>>(inquiries.Take(5).ToList());
            model.Categories = categoryModels;

            return View(model);
        }
    }
}
