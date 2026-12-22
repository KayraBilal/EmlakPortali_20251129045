using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin,Danisman")]
    public class FeatureController : Controller
    {
        private readonly FeatureRepository _featureRepository;
        private readonly IMapper _mapper;
        ResultModel resultModel = new ResultModel();

        public FeatureController(FeatureRepository featureRepository, IMapper mapper)
        {
            _featureRepository = featureRepository;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ListAjax()
        {
            var features = await _featureRepository.GetAllAsync();
            var featureModels = _mapper.Map<List<FeatureModel>>(features.OrderBy(f => f.GroupName).ThenBy(f => f.Name).ToList());
            return Json(featureModels);
        }

        public async Task<IActionResult> GetByIdAjax(int id)
        {
            var feature = await _featureRepository.GetByIdAsync(id);
            var featureModel = _mapper.Map<FeatureModel>(feature);
            return Json(featureModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddUpdateAjax(FeatureModel model)
        {
            if (string.IsNullOrEmpty(model.Name) || string.IsNullOrEmpty(model.GroupName))
            {
                resultModel.Status = false;
                resultModel.Message = "Özellik Adı ve Grup Giriniz!";
                return Json(resultModel);
            }

            if (model.Id == 0)
            {
                var feature = new Feature();
                feature.Name = model.Name;
                feature.GroupName = model.GroupName;
                feature.IsActive = model.IsActive;
                feature.Created = DateTime.Now;
                feature.Updated = DateTime.Now;
                await _featureRepository.AddAsync(feature);
                resultModel.Status = true;
                resultModel.Message = "Özellik Eklendi";
            }
            else
            {
                var feature = await _featureRepository.GetByIdAsync(model.Id);
                if (feature == null)
                {
                    resultModel.Status = false;
                    resultModel.Message = "Kayıt Bulunamadı!";
                    return Json(resultModel);
                }
                feature.Name = model.Name;
                feature.GroupName = model.GroupName;
                feature.IsActive = model.IsActive;
                feature.Updated = DateTime.Now;
                await _featureRepository.UpdateAsync(feature);
                resultModel.Status = true;
                resultModel.Message = "Özellik Düzenlendi";
            }
            return Json(resultModel);
        }

        public async Task<IActionResult> DeleteAjax(int id)
        {
            var feature = await _featureRepository.GetByIdAsync(id);
            if (feature == null)
            {
                resultModel.Status = false;
                resultModel.Message = "Kayıt Bulunamadı!";
                return Json(resultModel);
            }
            await _featureRepository.DeleteAsync(id);
            resultModel.Status = true;
            resultModel.Message = "Özellik Silindi";
            return Json(resultModel);
        }
    }
}
