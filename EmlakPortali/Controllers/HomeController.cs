using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Hubs;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using System.Diagnostics;

namespace EmlakPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly PropertyRepository _propertyRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly CityRepository _cityRepository;
        private readonly DistrictRepository _districtRepository;
        private readonly InquiryRepository _inquiryRepository;
        private readonly FavoriteRepository _favoriteRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IHubContext<GeneralHub> _generalHub;

        public HomeController(PropertyRepository propertyRepository, CategoryRepository categoryRepository, CityRepository cityRepository, DistrictRepository districtRepository, InquiryRepository inquiryRepository, FavoriteRepository favoriteRepository, UserManager<AppUser> userManager, IMapper mapper, INotyfService notyf, IHubContext<GeneralHub> generalHub)
        {
            _propertyRepository = propertyRepository;
            _categoryRepository = categoryRepository;
            _cityRepository = cityRepository;
            _districtRepository = districtRepository;
            _inquiryRepository = inquiryRepository;
            _favoriteRepository = favoriteRepository;
            _userManager = userManager;
            _mapper = mapper;
            _notyf = notyf;
            _generalHub = generalHub;
        }

        public async Task<IActionResult> Index()
        {
            var properties = await _propertyRepository.GetAllWithDetailsAsync();
            properties = properties.Where(p => p.IsActive == true).ToList();

            var categories = _categoryRepository.Where(c => c.IsActive == true).ToList();
            var categoryModels = _mapper.Map<List<CategoryModel>>(categories);
            foreach (var item in categoryModels)
            {
                item.PropertyCount = properties.Count(p => p.CategoryId == item.Id);
            }

            ViewBag.Featured = _mapper.Map<List<PropertyModel>>(properties.Where(p => p.IsFeatured == true).Take(6).ToList());
            ViewBag.Categories = categoryModels;
            ViewBag.Cities = await GetCityList();
            ViewBag.FavoriteIds = GetFavoriteIds();
            ViewBag.PropertyCount = properties.Count;

            var lastModels = _mapper.Map<List<PropertyModel>>(properties.Take(6).ToList());
            return View(lastModels);
        }

        public async Task<IActionResult> Listings(SearchModel model)
        {
            var properties = await _propertyRepository.SearchAsync(model);
            ViewBag.Properties = _mapper.Map<List<PropertyModel>>(properties);
            ViewBag.Categories = await GetCategoryList();
            ViewBag.Cities = await GetCityList();
            ViewBag.Districts = GetDistrictList(model.CityId ?? 0);
            ViewBag.FavoriteIds = GetFavoriteIds();
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var property = await _propertyRepository.GetByIdWithDetailsAsync(id);
            if (property == null || (property.IsActive == false && !User.IsInRole("Admin") && !User.IsInRole("Danisman")))
            {
                return NotFound();
            }
            var propertyModel = _mapper.Map<PropertyModel>(property);

            ViewBag.Features = property.PropertyFeatures.Select(pf => pf.Feature.Name).ToList();
            ViewBag.IsFavorite = GetFavoriteIds().Contains(id);

            var similar = await _propertyRepository.GetAllWithDetailsAsync();
            similar = similar.Where(p => p.IsActive == true && p.CategoryId == property.CategoryId && p.Id != property.Id).Take(3).ToList();
            ViewBag.Similar = _mapper.Map<List<PropertyModel>>(similar);

            var inquiryModel = new InquiryModel { PropertyId = id };
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                inquiryModel.FullName = user.FullName;
                inquiryModel.Email = user.Email;
                inquiryModel.Phone = user.PhoneNumber;
            }
            ViewBag.Inquiry = inquiryModel;

            return View(propertyModel);
        }

        [HttpPost]
        public async Task<IActionResult> SendInquiry(InquiryModel model)
        {
            if (!ModelState.IsValid || model.PropertyId == null)
            {
                _notyf.Error("Lütfen formdaki tüm alanları doldurunuz!");
                return RedirectToAction("Details", new { id = model.PropertyId });
            }
            await SaveInquiry(model, "İlan Talebi");
            _notyf.Success("Talebiniz emlak danışmanına iletildi.");
            return RedirectToAction("Details", new { id = model.PropertyId });
        }

        public IActionResult DistrictListAjax(int cityId)
        {
            var districts = _districtRepository.Where(d => d.CityId == cityId && d.IsActive == true)
                .OrderBy(d => d.Name)
                .Select(d => new { id = d.Id, name = d.Name })
                .ToList();
            return Json(districts);
        }

        public async Task<IActionResult> About()
        {
            ViewBag.PropertyCount = _propertyRepository.Where(p => p.IsActive == true).Count();
            ViewBag.CityCount = (await _cityRepository.GetAllAsync()).Count;
            ViewBag.UserCount = _userManager.Users.Count();
            return View();
        }

        public IActionResult Contact()
        {
            return View(new InquiryModel());
        }

        [HttpPost]
        public async Task<IActionResult> Contact(InquiryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            await SaveInquiry(model, string.IsNullOrEmpty(model.Subject) ? "Genel" : model.Subject);
            _notyf.Success("Mesajınız alındı, en kısa sürede dönüş yapılacaktır.");
            return RedirectToAction("Contact");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private async Task SaveInquiry(InquiryModel model, string subject)
        {
            var inquiry = _mapper.Map<Inquiry>(model);
            inquiry.Subject = subject;
            inquiry.IsRead = false;
            inquiry.IsActive = true;
            inquiry.Created = DateTime.Now;
            inquiry.Updated = DateTime.Now;
            if (User.Identity.IsAuthenticated)
            {
                inquiry.UserId = _userManager.GetUserId(User);
            }
            await _inquiryRepository.AddAsync(inquiry);

            int unreadCount = _inquiryRepository.Where(i => i.IsRead == false).Count();
            await _generalHub.Clients.All.SendAsync("onInquiryAdd", unreadCount, inquiry.FullName);
        }

        private List<int> GetFavoriteIds()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return new List<int>();
            }
            var userId = _userManager.GetUserId(User);
            return _favoriteRepository.Where(f => f.UserId == userId).Select(f => f.PropertyId).ToList();
        }

        private async Task<IEnumerable<SelectListItem>> GetCategoryList()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return categories.Where(c => c.IsActive == true).Select(x => new SelectListItem() { Text = x.Name, Value = x.Id.ToString() });
        }

        private async Task<IEnumerable<SelectListItem>> GetCityList()
        {
            var cities = await _cityRepository.GetAllAsync();
            return cities.OrderBy(c => c.PlateCode).Select(x => new SelectListItem() { Text = x.Name, Value = x.Id.ToString() });
        }

        private IEnumerable<SelectListItem> GetDistrictList(int cityId)
        {
            return _districtRepository.Where(d => d.CityId == cityId).OrderBy(d => d.Name).ToList()
                .Select(x => new SelectListItem() { Text = x.Name, Value = x.Id.ToString() });
        }
    }
}
