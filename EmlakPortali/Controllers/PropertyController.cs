using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Hubs;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.FileProviders;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin,Danisman")]
    public class PropertyController : Controller
    {
        private readonly PropertyRepository _propertyRepository;
        private readonly PropertyPhotoRepository _propertyPhotoRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly CityRepository _cityRepository;
        private readonly DistrictRepository _districtRepository;
        private readonly FeatureRepository _featureRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly IHubContext<GeneralHub> _generalHub;
        ResultModel resultModel = new ResultModel();

        public PropertyController(PropertyRepository propertyRepository, PropertyPhotoRepository propertyPhotoRepository, CategoryRepository categoryRepository, CityRepository cityRepository, DistrictRepository districtRepository, FeatureRepository featureRepository, UserManager<AppUser> userManager, IMapper mapper, INotyfService notyf, IFileProvider fileProvider, IHubContext<GeneralHub> generalHub)
        {
            _propertyRepository = propertyRepository;
            _propertyPhotoRepository = propertyPhotoRepository;
            _categoryRepository = categoryRepository;
            _cityRepository = cityRepository;
            _districtRepository = districtRepository;
            _featureRepository = featureRepository;
            _userManager = userManager;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _generalHub = generalHub;
        }

        public async Task<IActionResult> Index()
        {
            var properties = await _propertyRepository.GetAllWithDetailsAsync();
            var propertyModels = _mapper.Map<List<PropertyModel>>(properties);
            return View(propertyModels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var property = await _propertyRepository.GetByIdWithDetailsAsync(id);
            if (property == null)
            {
                return NotFound();
            }
            ViewBag.Features = property.PropertyFeatures.Select(pf => pf.Feature.Name).ToList();
            var propertyModel = _mapper.Map<PropertyModel>(property);
            return View(propertyModel);
        }

        public async Task<IActionResult> Add()
        {
            await FillLists(0);
            return View(new PropertyModel { IsActive = true, ListingType = "Satılık" });
        }

        [HttpPost]
        public async Task<IActionResult> Add(PropertyModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillLists(model.CityId);
                return View(model);
            }
            var property = _mapper.Map<Property>(model);
            property.ListingCode = "EML-" + new Random().Next(1000, 9999);
            property.PhotoUrl = SavePhoto(model.PhotoFile);
            property.UserId = _userManager.GetUserId(User);
            property.Created = DateTime.Now;
            property.Updated = DateTime.Now;
            await _propertyRepository.AddAsync(property);
            await _propertyRepository.UpdateFeaturesAsync(property.Id, model.FeatureIds);
            await SaveGallery(property.Id, model.PhotoFiles);

            int propCount = _propertyRepository.Where(p => p.IsActive == true).Count();
            await _generalHub.Clients.All.SendAsync("onPropertyAdd", propCount, property.Title);
            _notyf.Success("İlan Eklendi...");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var property = await _propertyRepository.GetByIdWithDetailsAsync(id);
            if (property == null)
            {
                return NotFound();
            }
            var propertyModel = _mapper.Map<PropertyModel>(property);
            propertyModel.FeatureIds = property.PropertyFeatures.Select(pf => pf.FeatureId).ToList();
            await FillLists(property.CityId);
            return View(propertyModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(PropertyModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillLists(model.CityId);
                model.Photos = _mapper.Map<List<PropertyPhotoModel>>(_propertyPhotoRepository.Where(p => p.PropertyId == model.Id).ToList());
                return View(model);
            }
            var property = await _propertyRepository.GetByIdAsync(model.Id);
            property.Title = model.Title;
            property.Description = model.Description;
            property.Price = model.Price;
            property.ListingType = model.ListingType;
            property.SquareMeters = model.SquareMeters;
            property.RoomCount = model.RoomCount;
            property.BuildingAge = model.BuildingAge;
            property.FloorNumber = model.FloorNumber;
            property.HeatingType = model.HeatingType;
            property.Address = model.Address;
            property.IsFeatured = model.IsFeatured;
            property.IsActive = model.IsActive;
            property.CategoryId = model.CategoryId;
            property.CityId = model.CityId;
            property.DistrictId = model.DistrictId;
            if (model.PhotoFile != null)
            {
                property.PhotoUrl = SavePhoto(model.PhotoFile);
            }
            property.Updated = DateTime.Now;
            await _propertyRepository.UpdateAsync(property);
            await _propertyRepository.UpdateFeaturesAsync(property.Id, model.FeatureIds);
            await SaveGallery(property.Id, model.PhotoFiles);

            _notyf.Success("İlan Güncellendi...");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var property = await _propertyRepository.GetByIdWithDetailsAsync(id);
            var propertyModel = _mapper.Map<PropertyModel>(property);
            return View(propertyModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(PropertyModel model)
        {
            await _propertyRepository.DeleteAsync(model.Id);

            int propCount = _propertyRepository.Where(p => p.IsActive == true).Count();
            await _generalHub.Clients.All.SendAsync("onPropertyDelete", propCount);
            _notyf.Success("İlan Silindi...");
            return RedirectToAction("Index");
        }

        // ilan listesindeki aktif/pasif butonu
        [HttpPost]
        public async Task<IActionResult> StatusAjax(int id)
        {
            var property = await _propertyRepository.GetByIdAsync(id);
            if (property == null)
            {
                resultModel.Status = false;
                resultModel.Message = "Kayıt Bulunamadı!";
                return Json(resultModel);
            }
            property.IsActive = !property.IsActive;
            property.Updated = DateTime.Now;
            await _propertyRepository.UpdateAsync(property);

            int propCount = _propertyRepository.Where(p => p.IsActive == true).Count();
            await _generalHub.Clients.All.SendAsync("onPropertyUpdate", propCount);

            resultModel.Status = true;
            resultModel.Message = property.IsActive ? "İlan Yayına Alındı" : "İlan Yayından Kaldırıldı";
            return Json(resultModel);
        }

        [HttpPost]
        public async Task<IActionResult> FeaturedAjax(int id)
        {
            var property = await _propertyRepository.GetByIdAsync(id);
            if (property == null)
            {
                resultModel.Status = false;
                resultModel.Message = "Kayıt Bulunamadı!";
                return Json(resultModel);
            }
            property.IsFeatured = !property.IsFeatured;
            property.Updated = DateTime.Now;
            await _propertyRepository.UpdateAsync(property);

            resultModel.Status = true;
            resultModel.Message = property.IsFeatured ? "İlan Vitrine Eklendi" : "İlan Vitrinden Çıkarıldı";
            return Json(resultModel);
        }

        // ilan duzenleme sayfasindaki galeri fotografini silme
        [HttpPost]
        public async Task<IActionResult> PhotoDeleteAjax(int id)
        {
            var photo = await _propertyPhotoRepository.GetByIdAsync(id);
            if (photo == null)
            {
                resultModel.Status = false;
                resultModel.Message = "Kayıt Bulunamadı!";
                return Json(resultModel);
            }
            await _propertyPhotoRepository.DeleteAsync(id);
            DeletePhotoFile(photo.PhotoUrl);

            resultModel.Status = true;
            resultModel.Message = "Fotoğraf Silindi";
            return Json(resultModel);
        }

        private async Task FillLists(int cityId)
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = categories.Select(x => new SelectListItem() { Text = x.Name, Value = x.Id.ToString() });

            var cities = await _cityRepository.GetAllAsync();
            ViewBag.Cities = cities.OrderBy(c => c.PlateCode).Select(x => new SelectListItem() { Text = x.Name, Value = x.Id.ToString() });

            var districts = _districtRepository.Where(d => d.CityId == cityId).OrderBy(d => d.Name).ToList();
            ViewBag.Districts = districts.Select(x => new SelectListItem() { Text = x.Name, Value = x.Id.ToString() });

            var features = await _featureRepository.GetAllAsync();
            ViewBag.Features = _mapper.Map<List<FeatureModel>>(features.Where(f => f.IsActive == true).ToList());
        }

        private string SavePhoto(IFormFile photoFile)
        {
            if (photoFile == null)
            {
                return "no-photo.svg";
            }
            var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
            var filename = Guid.NewGuid().ToString() + Path.GetExtension(photoFile.FileName);
            var photoPath = Path.Combine(rootFolder.First(x => x.Name == "propertyPhotos").PhysicalPath, filename);
            using var stream = new FileStream(photoPath, FileMode.Create);
            photoFile.CopyTo(stream);
            return filename;
        }

        // galeri fotograflari, bir ilana en fazla 10 adet
        private async Task SaveGallery(int propertyId, List<IFormFile>? photoFiles)
        {
            if (photoFiles == null)
            {
                return;
            }
            int photoCount = _propertyPhotoRepository.Where(p => p.PropertyId == propertyId).Count();
            foreach (var photoFile in photoFiles.Where(f => f.ContentType.StartsWith("image/")))
            {
                if (photoCount >= 10)
                {
                    _notyf.Warning("Bir ilana en fazla 10 galeri fotoğrafı eklenebilir!");
                    break;
                }
                var photo = new PropertyPhoto();
                photo.PropertyId = propertyId;
                photo.PhotoUrl = SavePhoto(photoFile);
                photo.IsActive = true;
                photo.Created = DateTime.Now;
                photo.Updated = DateTime.Now;
                await _propertyPhotoRepository.AddAsync(photo);
                photoCount++;
            }
        }

        private void DeletePhotoFile(string photoUrl)
        {
            if (string.IsNullOrEmpty(photoUrl) || photoUrl.StartsWith("http") || photoUrl == "no-photo.svg")
            {
                return;
            }
            var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
            var photoPath = Path.Combine(rootFolder.First(x => x.Name == "propertyPhotos").PhysicalPath, photoUrl);
            if (System.IO.File.Exists(photoPath))
            {
                System.IO.File.Delete(photoPath);
            }
        }
    }
}
