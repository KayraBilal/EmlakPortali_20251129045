using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Hubs;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin,Danisman")]
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly PropertyRepository _propertyRepository;
        private readonly INotyfService _notyf;
        private readonly IMapper _mapper;
        private readonly IHubContext<GeneralHub> _generalHub;

        public CategoryController(CategoryRepository categoryRepository, PropertyRepository propertyRepository, INotyfService notyf, IMapper mapper, IHubContext<GeneralHub> generalHub)
        {
            _categoryRepository = categoryRepository;
            _propertyRepository = propertyRepository;
            _notyf = notyf;
            _mapper = mapper;
            _generalHub = generalHub;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllAsync();
            var categoryModels = _mapper.Map<List<CategoryModel>>(categories);
            foreach (var item in categoryModels)
            {
                item.PropertyCount = _propertyRepository.Where(p => p.CategoryId == item.Id).Count();
            }
            return View(categoryModels);
        }

        public IActionResult Add()
        {
            return View(new CategoryModel { IsActive = true, Icon = "bi-house" });
        }

        [HttpPost]
        public async Task<IActionResult> Add(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var category = _mapper.Map<Category>(model);
            category.Created = DateTime.Now;
            category.Updated = DateTime.Now;
            await _categoryRepository.AddAsync(category);

            int catCount = _categoryRepository.Where(c => c.IsActive == true).Count();
            await _generalHub.Clients.All.SendAsync("onCategoryAdd", catCount);
            _notyf.Success("Kategori Eklendi...");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            var categoryModel = _mapper.Map<CategoryModel>(category);
            return View(categoryModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var category = await _categoryRepository.GetByIdAsync(model.Id);
            category.Name = model.Name;
            category.Description = model.Description;
            category.Icon = model.Icon;
            category.IsActive = model.IsActive;
            category.Updated = DateTime.Now;
            await _categoryRepository.UpdateAsync(category);

            int catCount = _categoryRepository.Where(c => c.IsActive == true).Count();
            await _generalHub.Clients.All.SendAsync("onCategoryUpdate", catCount);
            _notyf.Success("Kategori Güncellendi...");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            var categoryModel = _mapper.Map<CategoryModel>(category);
            return View(categoryModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(CategoryModel model)
        {
            if (_propertyRepository.Where(p => p.CategoryId == model.Id).Count() > 0)
            {
                _notyf.Error("Üzerinde İlan Kayıtlı Olan Kategori Silinemez!");
                return RedirectToAction("Index");
            }

            await _categoryRepository.DeleteAsync(model.Id);
            int catCount = _categoryRepository.Where(c => c.IsActive == true).Count();
            await _generalHub.Clients.All.SendAsync("onCategoryDelete", catCount);
            _notyf.Success("Kategori Silindi...");
            return RedirectToAction("Index");
        }
    }
}
