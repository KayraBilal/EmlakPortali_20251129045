using AspNetCoreHero.ToastNotification.Abstractions;
using EmlakPortali.Models;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly INotyfService _notyf;

        // sistemin calismasi icin gerekli roller silinemez
        private readonly string[] _systemRoles = { "Admin", "Danisman", "Uye" };

        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager, INotyfService notyf)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
            var roleModels = new List<RoleModel>();
            foreach (var role in roles)
            {
                var roleModel = new RoleModel();
                roleModel.Id = role.Id;
                roleModel.Name = role.Name;
                roleModel.UserCount = (await _userManager.GetUsersInRoleAsync(role.Name)).Count;
                roleModels.Add(roleModel);
            }
            return View(roleModels);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(RoleModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var identityResult = await _roleManager.CreateAsync(new AppRole { Name = model.Name });
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                    _notyf.Error(item.Description);
                }
                return View(model);
            }
            _notyf.Success("Yetki Eklendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            var roleModel = new RoleModel { Id = role.Id, Name = role.Name };
            return View(roleModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(RoleModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id);
            if (_systemRoles.Contains(role.Name))
            {
                _notyf.Error(role.Name + " Yetkisi Sistem Yetkisidir, Silinemez!");
                return RedirectToAction("Index");
            }
            if ((await _userManager.GetUsersInRoleAsync(role.Name)).Count > 0)
            {
                _notyf.Error("Üye Atanmış Yetki Silinemez!");
                return RedirectToAction("Index");
            }
            await _roleManager.DeleteAsync(role);
            _notyf.Success("Yetki Silindi");
            return RedirectToAction("Index");
        }
    }
}
