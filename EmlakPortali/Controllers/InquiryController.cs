using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Hubs;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin,Danisman")]
    public class InquiryController : Controller
    {
        private readonly InquiryRepository _inquiryRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IHubContext<GeneralHub> _generalHub;
        ResultModel resultModel = new ResultModel();

        public InquiryController(InquiryRepository inquiryRepository, IMapper mapper, INotyfService notyf, IHubContext<GeneralHub> generalHub)
        {
            _inquiryRepository = inquiryRepository;
            _mapper = mapper;
            _notyf = notyf;
            _generalHub = generalHub;
        }

        public async Task<IActionResult> Index()
        {
            var inquiries = await _inquiryRepository.GetAllWithPropertyAsync();
            var inquiryModels = _mapper.Map<List<InquiryModel>>(inquiries);
            return View(inquiryModels);
        }

        // okundu / okunmadi isaretleme
        [HttpPost]
        public async Task<IActionResult> ReadAjax(int id)
        {
            var inquiry = await _inquiryRepository.GetByIdAsync(id);
            if (inquiry == null)
            {
                resultModel.Status = false;
                resultModel.Message = "Kayıt Bulunamadı!";
                return Json(resultModel);
            }
            inquiry.IsRead = !inquiry.IsRead;
            inquiry.Updated = DateTime.Now;
            await _inquiryRepository.UpdateAsync(inquiry);

            int unreadCount = _inquiryRepository.Where(i => i.IsRead == false).Count();
            await _generalHub.Clients.All.SendAsync("onInquiryRead", unreadCount);

            resultModel.Status = true;
            resultModel.Message = inquiry.IsRead ? "Okundu Olarak İşaretlendi" : "Okunmadı Olarak İşaretlendi";
            return Json(resultModel);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var inquiry = await _inquiryRepository.GetByIdAsync(id);
            var inquiryModel = _mapper.Map<InquiryModel>(inquiry);
            return View(inquiryModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(InquiryModel model)
        {
            await _inquiryRepository.DeleteAsync(model.Id);
            int unreadCount = _inquiryRepository.Where(i => i.IsRead == false).Count();
            await _generalHub.Clients.All.SendAsync("onInquiryRead", unreadCount);
            _notyf.Success("Mesaj Silindi...");
            return RedirectToAction("Index");
        }
    }
}
