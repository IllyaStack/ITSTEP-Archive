using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Novyni365.Data;
using Novyni365.Models;
using Novyni365.VievModels;

namespace Novyni365.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        private readonly string[] permittedExt = [
            ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".ico"
        ];

        public ArticlesController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Articles
        public async Task<IActionResult> Index(int? categoryId, int? statusId, int pageNumber = 1)
        {
            // 1. Зчитуємо з бази колекції новин та їх категорій та статусів:
            var articles = _context.Articles.ToList();
            var categories = await _context.Category.ToListAsync();
            var statuses = await _context.Statuses.ToListAsync();
            categories.Insert(0, new Category() { Id = 0, Name = "Всі Категорії" });
            statuses.Insert(0, new Status() { Id = 0, Name = "Всі Статуси" });

            //var applicationDbContext = _context.Articles.Include(a => a.Category).Include(a => a.Status);
            //return View(await applicationDbContext.ToListAsync());

            // 2. Фільтруємо статті у відповідності до заданої категорії або статусу:
            if (categoryId != null && categoryId != 0)
                articles = articles.Where(a => a.CategoryId == categoryId).ToList(); // предикат (Лямда вирази)
            if (statusId != null && statusId != 0)
                articles = articles.Where(a => a.StatusId == statusId).ToList();

            // 3. Розділяємо колекцію новин на окремі сторінки пагінації ...
            int pageSize = 2;
            int count = articles.Count;
            var items = articles.Skip((pageNumber - 1)*pageSize).Take(pageSize).ToList();

            // 4. Створюємо екземляр моделі представлення даних:
            var viewModel = new ArticlesViewModel()
            {
                Articles = items,
                Categories = new SelectList(categories, "Id", "Name"),
                Statuses = new SelectList(statuses, "Id", "Name"),
                Paginator = new PageViewModel(count, pageNumber,pageSize)
            };

            // 5. Передача моделі представлення до сторінки News:
            return View(viewModel);
        }

        // GET: Articles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var article = await _context.Articles
                .Include(a => a.Category)
                .Include(a => a.Status)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (article == null)
            {
                return NotFound();
            }

            return View(article);
        }

        // GET: Articles/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Category, "Id", "Description");
            ViewData["StatusId"] = new SelectList(_context.Statuses, "Id", "Name");
            return View();
        }

        // POST: Articles/Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,Content,PublishDate,PublishTime,ImagePath,CategoryId, StatusId")] Article article,
            IFormFile uploadFileNews)
        {
            if (!ModelState.IsValid)
            {
                //* 
                if (uploadFileNews != null)
                {
                    string name = uploadFileNews.FileName;
                    string ext = Path.GetExtension(name);

                    //*
                    if (permittedExt.Contains(ext))
                    {
                        string path = $"/files/{name}";
                        string serverPath = _environment.WebRootPath + path;
                        using (FileStream fs = new FileStream(serverPath, FileMode.Create, FileAccess.Write))
                            await uploadFileNews.CopyToAsync(fs);

                        //*
                        article.ImagePath = path;
                        _context.Add(article);
                        await _context.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));
                    }
                    else
                        return RedirectToAction("ExtensionError", "Errors");
                }
                else
                    return RedirectToAction("UploadError", "Errors");

            }
            // -> 
            ViewData["CategoryId"] = new SelectList(_context.Category, "Id", "Description", article.CategoryId);
            ViewData["StatusId"] = new SelectList(_context.Statuses, "Id", "Name", article.StatusId);
            return View(article);
        }


        // GET: Articles/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var article = await _context.Articles.FindAsync(id);
            if (article == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.Category, "Id", "Description", article.CategoryId);
            ViewData["StatusId"] = new SelectList(_context.Statuses, "Id", "Name", article.StatusId);
            return View(article);
        }

        // POST: Articles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Content,PublishDate,PublishTime,ImagePath,CategoryId,StatusId")] Article article)
        {
            if (id != article.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(article);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ArticleExists(article.Id))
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
            ViewData["CategoryId"] = new SelectList(_context.Category, "Id", "Description", article.CategoryId);
            ViewData["StatusId"] = new SelectList(_context.Statuses, "Id", "Name", article.StatusId);
            return View(article);
        }

        // GET: Articles/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var article = await _context.Articles
                .Include(a => a.Category)
                .Include(a => a.Status)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (article == null)
            {
                return NotFound();
            }

            return View(article);
        }

        // POST: Articles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article != null)
            {
                _context.Articles.Remove(article);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ArticleExists(int id)
        {
            return _context.Articles.Any(e => e.Id == id);
        }
    }
}
