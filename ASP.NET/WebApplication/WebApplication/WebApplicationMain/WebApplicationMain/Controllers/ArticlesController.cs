using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationMain.Data;
using WebApplicationMain.Models;
using WebApplicationMain.ViewModels;



namespace WebApplicationMain.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string[] premittedExt = [
            ".jpg",
            ".jpeg",
            ".png",
            ".bmp",
            ".gif",
            ".ico"
            ];
        public ArticlesController(ApplicationDbContext context , IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Articles
        public async Task<IActionResult> Index(int? categoryId)
        {
            //1.зчитуємо з баzи коллекції новин їх категорії:
            var articles = _context.Articles.ToList();
            var categories = await _context.Categories.ToListAsync();
            categories.Insert(0, new Category() { Id = 0, Name = "Всі категорії" });
            
            //філтруємо статті у відповідності до категорії
            if (categoryId != null && categoryId != 0)
            {
                articles = articles.Where(a => a.CategoryId == categoryId).ToList();
            }

            //3.розділюємо колекцію новин на окремі сторінки пагінації
            

            //4.створюємо екземпляр моделі представлення даних:
            
            ArticlesViewModel viewModel = new ArticlesViewModel()
            {
                Articles = articles,
                Categories = new SelectList(categories,"Id","Name")
            };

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
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // POST: Articles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,Content,PublishDate,PublishTime,ImagePath,CategoryId,StatusId")] Article article,
            IFormFile uploadFile)
        {
            if (!ModelState.IsValid)
            {
                //*
                if(uploadFile != null)
                {
                    string name = uploadFile.FileName;
                    string ext = Path.GetExtension(name);

                    //*
                    if (premittedExt.Contains(ext))
                    {
                        string path = $"/files/{name}";
                        string serverPath = _environment.WebRootPath + path;
                        using (FileStream fs = new FileStream(serverPath, FileMode.Create, FileAccess.Write))
                            await uploadFile.CopyToAsync(fs);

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
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Description", article.CategoryId);
            return View(article);
        }

        // GET: Articles/Edit/5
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
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Description", article.CategoryId);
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
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Description", article.CategoryId);
            return View(article);
        }

        // GET: Articles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var article = await _context.Articles
                .Include(a => a.Category)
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
