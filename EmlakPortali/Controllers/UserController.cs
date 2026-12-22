using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;

        public UserController(IMapper mapper, INotyfService notyf, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
        {
            _mapper = mapper;
            _notyf = notyf;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.OrderBy(u => u.FullName).ToListAsync();
            var userModels = _mapper.Map<List<UserModel>>(users);
            foreach (var item in userModels)
            {
                var user = users.First(u => u.Id == item.Id);
                item.Role = string.Join(", ", await _userManager.GetRolesAsync(user));
            }
            return View(userModels);
        }

        public IActionResult Add()
        {
            ViewBag.Roles = GetRoleList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(UserModel model)
        {
            if (!ModelState.IsValid || string.IsNullOrEmpty(model.Password))
            {
                if (string.IsNullOrEmpty(model.Password))
                {
                    ModelState.AddModelError("Password", "Parola Giriniz!");
                }
                ViewBag.Roles = GetRoleList();
                return View(model);
            }

            var user = new AppUser();
            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.PhotoUrl = "no-img.png";
            var identityResult = await _userManager.CreateAsync(user, model.Password);

            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                    _notyf.Error(item.Description);
                }
                ViewBag.Roles = GetRoleList();
                return View(model);
            }

            var roleName = string.IsNullOrEmpty(model.Role) ? "Uye" : model.Role;
            await _userManager.AddToRoleAsync(user, roleName);
            _notyf.Success("Üye Eklendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UserModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await _userManager.FindByIdAsync(model.Id);
            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;

            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    _notyf.Error(item.Description);
                }
                return View(model);
            }
            _notyf.Success("Üye Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                _notyf.Error("Yönetici Üye Silinemez!");
                return RedirectToAction("Index");
            }
            await _userManager.DeleteAsync(user);
            _notyf.Success("Üye Silindi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UserRole(string id)
        {
            var roles = await _roleManager.Roles.ToListAsync();
            var user = await _userManager.FindByIdAsync(id);
            var userRoleModels = new List<UserRoleModel>();
            foreach (var role in roles)
            {
                var userRoleModel = new UserRoleModel();
                userRoleModel.UserId = id;
                userRoleModel.RoleId = role.Id;
                userRoleModel.RoleName = role.Name;
                userRoleModel.IsInRole = await _userManager.IsInRoleAsync(user, role.Name);
                userRoleModels.Add(userRoleModel);
            }
            ViewBag.FullName = user.FullName;
            return View(userRoleModels);
        }

        public async Task<IActionResult> UserRoleAdd(string id, string userId)
        {
            var role = await _roleManager.FindByIdAsync(id);
            var user = await _userManager.FindByIdAsync(userId);
            await _userManager.AddToRoleAsync(user, role.Name);
            _notyf.Success(role.Name + " Yetkisi Eklendi");
            return RedirectToAction("UserRole", new { id = userId });
        }

        public async Task<IActionResult> UserRoleDelete(string id, string userId)
        {
            var role = await _roleManager.FindByIdAsync(id);
            var user = await _userManager.FindByIdAsync(userId);

            // admin kendi yetkisini kaldirirsa panele giremez
            if (role.Name == "Admin" && user.UserName == User.Identity.Name)
            {
                _notyf.Error("Kendi Yönetici Yetkinizi Kaldıramazsınız!");
                return RedirectToAction("UserRole", new { id = userId });
            }
            await _userManager.RemoveFromRoleAsync(user, role.Name);
            _notyf.Success(role.Name + " Yetkisi Kaldırıldı");
            return RedirectToAction("UserRole", new { id = userId });
        }

        private List<SelectListItem> GetRoleList()
        {
            return _roleManager.Roles.OrderBy(r => r.Name).Select(r => new SelectListItem() { Text = r.Name, Value = r.Name }).ToList();
        }
    }
}
