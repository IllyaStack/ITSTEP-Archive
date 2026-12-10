using HomeworkChekingAsATecher.Data;
using HomeworkChekingAsATecher.Models;
using HomeworkChekingAsATecher.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HomeworkChekingAsATecher.Controllers
{

    public class RolesController : Controller
    {
        private RoleManager<IdentityRole>? _roleManager; 
        private UserManager<ApplicationUsers>? _userManager;
            private readonly ApplicationDbContext _context;

        public RolesController(RoleManager<IdentityRole>? roleManager,
            UserManager<ApplicationUsers>? userManager,
            ApplicationDbContext context)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(CreateUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUsers{ 
                    UserName = model.Email,
                    Email = model.Email,
                    EmailConfirmed = true
                };
                var result = await _userManager!.CreateAsync(user, model.Password!);

                if (result.Succeeded)
                    return RedirectToAction("UsersList");

                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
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
            if (role != null)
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
            var appUser = await _userManager!.FindByIdAsync(userId);
            if (appUser != null)
            {
                var userRoles = await _userManager.GetRolesAsync(appUser);
                var allRoles = _roleManager!.Roles.ToList();
                // ->
                var viewModel = new ChangeRoleViewModel()
                {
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

        [HttpPost]
        public async Task<IActionResult> Edit(string userId, List<string> roles)
        {
            var user = await _userManager!.FindByIdAsync(userId);
            if (user != null)
            {
                var userRoles = await _userManager.GetRolesAsync(user);
                var allRoles = _roleManager!.Roles.Select(r => r.Name).ToList();

                var addedRoles = roles.Except(userRoles);
                var removedRoles = userRoles.Except(roles);

                await _userManager.AddToRolesAsync(user, addedRoles);
                await _userManager.RemoveFromRolesAsync(user, removedRoles);

                return RedirectToAction("UsersList"); 
            }

            return NotFound();
        }

        public IActionResult UsersList()
        {
            var users = _userManager?.Users.ToList();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(string userId)
        {
            var user = await _userManager!.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var categories = _context.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList();

            var model = new EditUserViewModel
            {
                Id = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName ?? "",
                LastName = user.LastName ?? "",
                CategoryId = user.CategoryId,
                AvailableCategories = categories
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(EditUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableCategories = _context.Categories
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    }).ToList();
                return View(model);
            }

            var user = await _userManager!.FindByIdAsync(model.Id!);
            if (user == null) return NotFound();

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.CategoryId = model.CategoryId;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
                return RedirectToAction("UsersList");

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            // якщо були помилки, знову завантаж список категорій
            model.AvailableCategories = _context.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList();

            return View(model);
        }

        // ============================================================
        // ============================================================
        // ============================================================
        // ============================================================
        // ============================================================
        // ============================================================

        // Призначення студентам вчителів

        [HttpGet("Roles/AssignStudents/{userId}")]
        public async Task<IActionResult> AssignStudents(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return NotFound();

            // Знайти вчителя за UserId (IdentityUser.Id)
            var teacher = await _context.Teachers
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.UserId == userId);

            if (teacher == null)
                return NotFound();

            // Отримати всіх користувачів з роллю "Student"
            var studentUsers = await _userManager.GetUsersInRoleAsync("Student");

            // Витягнути лише їхні Id
            var studentUserIds = studentUsers.Select(u => u.Id).ToList();

            // Зв'язати користувачів з таблицею Students
            var studentsWithUser = await _context.Students
                .Where(s => studentUserIds.Contains(s.UserId))
                .Include(s => s.User)
                .ToListAsync();

            // Отримати Id студентів, що вже призначені вчителю
            var assignedStudentIds = await _context.StudentTeacher
                .Where(st => st.TeacherId == teacher.Id)
                .Select(st => st.StudentId.ToString())
                .ToListAsync();

            var model = new AssignStudentsToTeacherViewModel
            {
                TeacherId = teacher.Id,
                TeacherName = teacher.User?.Email,
                AllStudents = studentsWithUser.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.User?.Email ?? ""
                }).ToList(),
                SelectedStudentIds = assignedStudentIds
            };

            return View(model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignStudents(AssignStudentsToTeacherViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Видалити всі старі призначення для цього вчителя
            var oldAssignments = _context.StudentTeacher.Where(st => st.TeacherId == model.TeacherId);
            _context.StudentTeacher.RemoveRange(oldAssignments);

            // Додати нові призначення студентів
            if (model.SelectedStudentIds != null)
            {
                foreach (var studentIdStr in model.SelectedStudentIds)
                {
                    if (int.TryParse(studentIdStr, out int studentId))
                    {
                        _context.StudentTeacher.Add(new StudentTeacher
                        {
                            TeacherId = model.TeacherId,
                            StudentId = studentId
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("UsersList");
        }

    }
}