using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HomeworkChekingAsATecher.Data;
using HomeworkChekingAsATecher.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace HomeworkChekingAsATecher.Controllers
{
    public class HomeworkController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeworkController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Homework
        [Authorize]
        public async Task<IActionResult> Index(int page = 1, int pageSize = 12)
        {
            var user = User;
            var isStudent = user.IsInRole("Student");

            IQueryable<Homework> query;

            if (isStudent)
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);

                if (student == null)
                {
                    return Forbid();
                }

                query = _context.HomeworkStudents
                    .Where(hs => hs.StudentId == student.Id)
                    .Include(hs => hs.Homework)
                        .ThenInclude(h => h.Category)
                    .Include(hs => hs.Homework)
                        .ThenInclude(h => h.Teacher)
                    .Select(hs => hs.Homework);
            }
            else
            {
                query = _context.Homeworks
                    .Include(h => h.Category)
                    .Include(h => h.Teacher);
            }

            var totalHomeworks = await query.CountAsync();

            var homeworks = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalHomeworks / pageSize);

            return View(homeworks);
        }



        // GET: Homework/Details/5
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var homework = await _context.Homeworks
                .Include(h => h.Category)
                .Include(h => h.Teacher)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (homework == null)
            {
                return NotFound();
            }

            return View(homework);
        }

        // GET: Homework/Create

        [Authorize(Roles = "Admin, Teacher")]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            ViewData["TeacherId"] = new SelectList(_context.Teachers
                .Select(t => new {t.Id,FullName = t.Name + " " + t.Surname}), "Id", "FullName");

            return View();
        }

        // POST: Homework/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,TeacherId,CategoryId")] Homework homework)
        {
            if (ModelState.IsValid)
            {
                _context.Add(homework);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", homework.CategoryId);
            ViewData["TeacherId"] = new SelectList(_context.Teachers, "Id", "Description", homework.TeacherId);
            return View(homework);
        }

        // GET: Homework/Edit/5
        [Authorize(Roles = "Admin, Teacher")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var homework = await _context.Homeworks.FindAsync(id);
            if (homework == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", homework.CategoryId);
            ViewData["TeacherId"] = new SelectList(_context.Teachers, "Id", "Description", homework.TeacherId);
            return View(homework);
        }

        // POST: Homework/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,TeacherId,CategoryId")] Homework homework)
        {
            if (id != homework.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(homework);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HomeworkExists(homework.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", homework.CategoryId);
            ViewData["TeacherId"] = new SelectList(_context.Teachers, "Id", "Description", homework.TeacherId);
            return View(homework);
        }

        // GET: Homework/Delete/5
        [Authorize(Roles = "Admin, Teacher")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var homework = await _context.Homeworks
                .Include(h => h.Category)
                .Include(h => h.Teacher)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (homework == null)
            {
                return NotFound();
            }

            return View(homework);
        }

        // POST: Homework/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var homework = await _context.Homeworks.FindAsync(id);
            if (homework != null)
            {
                _context.Homeworks.Remove(homework);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HomeworkExists(int id)
        {
            return _context.Homeworks.Any(e => e.Id == id);
        }

        // ===============================================================
        // ===============================================================
        // ===============================================================
        // ===============================================================
        // ===============================================================
        // ===============================================================
        // ===============================================================
        // ===============================================================
        // ===============================================================
        //
        // ПРИЗНАЧЕННЯ ДОМАШКИ СТУДЕНТАМ:

        // GET: Homework/AssignStudents/5
        [Authorize(Roles = "Teacher, Admin")]
        public async Task<IActionResult> AssignStudents(int? id)
        {
            if (id == null)
                return NotFound();

            var homework = await _context.Homeworks
                .Include(h => h.Teacher)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (homework == null)
                return NotFound();

            // Отримуємо студентів, які належать до цього вчителя
            var students = await _context.StudentTeacher
                .Where(st => st.TeacherId == homework.TeacherId)
                .Select(st => new
                {
                    st.Student.Id,
                    FullName = st.Student.Name + " " + st.Student.Surname
                })
                .ToListAsync();

            // Отримуємо студентів, яким вже призначено це домашнє завдання
            var assignedStudentIds = await _context.HomeworkStudents
                .Where(a => a.HomeworkId == homework.Id)
                .Select(a => a.StudentId)
                .ToListAsync();

            ViewBag.HomeworkName = homework.Name;
            ViewBag.HomeworkId = homework.Id;
            ViewBag.Students = new MultiSelectList(students, "Id", "FullName", assignedStudentIds);

            return View();
        }

        // POST: Homework/AssignStudents/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Teacher, Admin")]
        public async Task<IActionResult> AssignStudents(int id, List<int> selectedStudentIds)
        {
            var homework = await _context.Homeworks
                .Include(h => h.Teacher)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (homework == null)
                return NotFound();

            // Видаляємо старі призначення
            var existingAssignments = _context.HomeworkStudents
                .Where(a => a.HomeworkId == id);
            _context.HomeworkStudents.RemoveRange(existingAssignments);
            await _context.SaveChangesAsync();

            // Додаємо нові призначення
            foreach (var studentId in selectedStudentIds)
            {
                _context.HomeworkStudents.Add(new HomeworkStudent
                {
                    HomeworkId = id,
                    StudentId = studentId
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> GetTeacherInfo(int teacherId)
        {
            var teacher = await _context.Teachers
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == teacherId);

            if (teacher == null)
            {
                return NotFound();
            }

            return Json(new
            {
                name = teacher.Name,
                surname = teacher.Surname,
                category = teacher.CategoryId
            });
        }

    }
}
