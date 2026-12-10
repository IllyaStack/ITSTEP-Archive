using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using KarocheRozetka.Data;
using KarocheRozetka.Models;
using Microsoft.AspNetCore.Authorization;

namespace KarocheRozetka.Controllers
{

    public class StatInfo
    {
        public int Count { get; set; }
        public double Total { get; set; }
    }
    
    public class CartItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        //* AJAX-Method: Додавання товарів до кошику користувача:
        //  =====================================================
        [HttpPost]
        public StatInfo AddProductToCart(int _productId)
        {
            // 1
            var currentUser = _context.ApplicationUsers
                .Where(u => u.UserName == User.Identity!.Name)
                .First();

            // 2
            _context.CartItems.Add(new CartItem()
            {
                ApplicationUserId = currentUser.Id,
                ProductId = _productId
            });

            // 3
            _context.SaveChanges();
            return GetCartStatInfo();
        }

        //* AJAX-Method: Підрахунок статистики кошику користувача:
        //  ======================================================
        [HttpPost]
        [AllowAnonymous]
        public StatInfo GetCartStatInfo()
        {
            // 1
            var currentUser = _context.ApplicationUsers
                .Where(u => u.UserName == User.Identity!.Name)
                .FirstOrDefault();

            // 2 
            if (currentUser == null)
                return new StatInfo(){Count = 0,Total = 0.0};

            // 3
            int count = 0;
            double total = 0.0;

            // 4
            var currentUserCartItems = _context.CartItems
                .Include(item => item.ApplicationUser)
                .Include(item => item.Product)
                .Where(item => item.ApplicationUser!.UserName == User.Identity!.Name)
                .ToList();

            // 5 
            foreach (var cartItem in currentUserCartItems)
            {
                count++;
                total += cartItem.Product!.Price;
            }

            // 6
            return new StatInfo() { Count = count, Total = total };
        }


        // GET: CartItems
        public async Task<IActionResult> Index()
        {
            // 1
            var currentUserCartItems = _context.CartItems
                .Include(item => item.ApplicationUser)
                .Include(item => item.Product)
                .Include(item => item.Product!.Category)
                .Include(item => item.Product!.Producer)
                .Where(item => item.ApplicationUser!.UserName == User.Identity!.Name);

            // 2 
            StatInfo info = GetCartStatInfo();
            ViewBag.Count = info.Count;
            ViewBag.Total = info.Total; 

            // 3
            return View(await currentUserCartItems.ToListAsync());
        }

        // GET: CartItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cartItem = await _context.CartItems
                .Include(c => c.ApplicationUser)
                .Include(c => c.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cartItem == null)
            {
                return NotFound();
            }

            return View(cartItem);
        }

        // GET: CartItems/Create
        [Authorize]
        public IActionResult Create()
        {
            ViewData["ApplicationUserId"] = new SelectList(_context.ApplicationUsers, "Id", "Id");
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Discription");
            return View();
        }

        // POST: CartItems/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ProductId,ApplicationUserId")] CartItem cartItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cartItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ApplicationUserId"] = new SelectList(_context.ApplicationUsers, "Id", "Id", cartItem.ApplicationUserId);
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Discription", cartItem.ProductId);
            return View(cartItem);
        }

        // GET: CartItems/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cartItem = await _context.CartItems.FindAsync(id);
            if (cartItem == null)
            {
                return NotFound();
            }
            ViewData["ApplicationUserId"] = new SelectList(_context.ApplicationUsers, "Id", "Id", cartItem.ApplicationUserId);
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Discription", cartItem.ProductId);
            return View(cartItem);
        }

        // POST: CartItems/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ProductId,ApplicationUserId")] CartItem cartItem)
        {
            if (id != cartItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cartItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CartItemExists(cartItem.Id))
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
            ViewData["ApplicationUserId"] = new SelectList(_context.ApplicationUsers, "Id", "Id", cartItem.ApplicationUserId);
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Discription", cartItem.ProductId);
            return View(cartItem);
        }

        // GET: CartItems/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cartItem = await _context.CartItems
                .Include(c => c.ApplicationUser)
                .Include(c => c.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cartItem == null)
            {
                return NotFound();
            }

            return View(cartItem);
        }

        // POST: CartItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cartItem = await _context.CartItems.FindAsync(id);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CartItemExists(int id)
        {
            return _context.CartItems.Any(e => e.Id == id);
        }
    }
}
