using KarocheRozetka.Models;
using KarocheRozetka.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KarocheRozetka.Controllers
{
    public class RolesController : Controller
    {
        private RoleManager<IdentityRole>? _roleManager;
        private UserManager<ApplicationUser>? _userManager;

        public RolesController(RoleManager<IdentityRole>? roleManager, 
            UserManager<ApplicationUser>? userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var roles = _roleManager?.Roles.ToList();
            return View(roles);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager!.FindByIdAsync(id);
            if (role!=null)
                await _roleManager.DeleteAsync(role);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string roleName)
        {
            if (!string.IsNullOrEmpty(roleName))
            {
                var result = await _roleManager!.CreateAsync(new IdentityRole(roleName));
                if (result.Succeeded)
                    return RedirectToAction("Index");
                else
                    foreach (var error in result.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(roleName);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string userId)
        {
            var appUser = await _userManager.FindByIdAsync(userId);
            if (appUser != null) {
                var userRoles = await _userManager.GetRolesAsync(appUser);
                var allRoles = _roleManager.Roles.ToList();
                // ->
                var viewModel = new ChangeRoleViewModel() {
                    UserId = appUser.Id,
                    UserEmail = appUser.Email,
                    UserRoles = userRoles,
                    AllRoles = allRoles
                };
                // ->
                return View(viewModel); 
            }
            return NotFound();
        }
        public IActionResult UsersList()
        {
            var users = _userManager?.Users.ToList();
            return View(users);
        }
    }
}