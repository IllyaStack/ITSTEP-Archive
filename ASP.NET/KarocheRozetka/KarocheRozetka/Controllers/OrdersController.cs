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
using System.Reflection.Metadata;
using MimeKit;
using MailKit.Net.Smtp;

namespace KarocheRozetka.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Orders
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Orders.Include(o => o.ApplicationUser);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Orders/Details/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.ApplicationUser)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create(string data)
        {
            // 1 Зформуємо список товарів для включення до замовлення: 
            string[] parts = data.Split(',');
            int size = parts.Length;   
            var allProducts = _context.Products.ToList();
            var targetList = new List<Product>();
            // ->
            for (int i = 0; i<size -1; i++)
            {
                int id = int.Parse(parts[i]);
                var product = allProducts.Where(p => p.Id == id).FirstOrDefault();
                if (product != null)
                    targetList.Add(product);
            }

            // 2 Збережемо отримані дані у об'єкті транзиту даних ViewBag:
            ViewBag.Products = targetList;
            ViewBag.Amount = parts[size-1];
            ViewBag.Data = data;

            //////ViewData["ApplicationUserId"] = new SelectList(_context.ApplicationUsers, "Id", "Id");
            // 3 Завантаження представлення сторінки Create:
            return View();
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,OrderNo,PersonName,PhoneNo,Email,Address,OrderDate,ApplicationUserId")] Order order, 
            string data)
        {
            if (!ModelState.IsValid) 
            {
                //* Order number 
                var today = DateTime.Now;
                order.OrderNo = User.Identity?.Name?.Split("@")[0]+
                    "/" + today.ToShortDateString() + 
                    "/" + today.ToLongTimeString() +
                    "/" + today.Millisecond.ToString();

                //* OrderDate & UserId:
                order.OrderDate = DateTime.Now;
                order.ApplicationUserId = _context.ApplicationUsers
                    .Where(u => u.UserName == User.Identity!.Name).First().Id;
                   
                //* Save New Order:
                _context.Add(order);
                await _context.SaveChangesAsync();

                //* Add target products to Order and remove target products from CatrItems:
                string[] parts = data.Split(',');
                for(int i = 0; i < parts.Length-1; i++)
                {
                    int productId = int.Parse(parts[i]);
                    // -> 1:
                    _context.OrderItems.Add(new OrderItem()
                    {
                        Id = 0,
                        OrderId = order.Id,
                        ProductId = productId
                    });
                    // -> 2:
                    var cartItem = _context.CartItems
                        .Where(item => item.ProductId == productId && 
                            item.ApplicationUserId == order.ApplicationUserId)
                        .FirstOrDefault();
                    if(cartItem!=null)
                        _context.CartItems.Remove(cartItem);
                }
                await _context.SaveChangesAsync();

//!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
//!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
//!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                //* Відправка поштового повідомлення на ел. пошту користувача про зроблене замовлення

                // 1. Визначення параметрів повідомлення:
                string fromAddress = "KAROOOCHErozetka@huiswriting.cum";
                string? toAddress = User.Identity!.Name;
                string? caption = "Повідомлення про замовлення товару";
                // -> 
                string? serverAddress = "sandbox.smtp.mailtrap.io";
                string? serverLogin = "4e652f3f7b0f77";
                string? serverPassw = "ef70a6ee7e1352";
                // ->
                int serverPort = 2525;
                bool enableSSL = false;

                // 2. Визначення тексту повідомлення:
                string htmlMessage = $"<h2>{caption}</h2>";
                htmlMessage += $"<h3>Ви {DateTime.Now} зробили замовлення на сайті: КарочеРозетка</h3>";
                htmlMessage += $"<h3><ol>";
                // -> 
                for (int i = 0; i < parts.Length-1; i++)
                {
                    int productId = int.Parse(parts[i]);
                    var product = _context.Products
                        .Where(p => p.Id == productId).FirstOrDefault();
                    if (product != null)
                        htmlMessage += $"<li>{product.Name} - {product.Price:F} €</li>";
                }
                // ->
                htmlMessage += "</ol></h3>";
                htmlMessage += $"<h2>До сплати: {parts[parts.Length-1]:F} €</h2>";

                // 3. Налаштування властивостей повідомлення:
                using var emailMessage = new MimeMessage();
                emailMessage.From.Add(new MailboxAddress("Адміністрація сайту", fromAddress));
                emailMessage.To.Add(new MailboxAddress("Ел.пошта клієнта", toAddress));
                emailMessage.Subject = caption;
                emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Html)
                {
                    Text = htmlMessage
                };

                // 4. Відправка повідомлення:
                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(serverAddress, serverPort, enableSSL);
                    await client.AuthenticateAsync(serverLogin, serverPassw);
                    await client.SendAsync(emailMessage);
                    await client.DisconnectAsync(true);
                }

//!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
//!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
//!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                // ==================================================================================

                //* Перехід на сторінку списку замовлень:
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Data = data;
            return View(order);
        }

        // GET: Orders/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["ApplicationUserId"] = new SelectList(_context.ApplicationUsers, "Id", "Id", order.ApplicationUserId);
            return View(order);
        }

        // POST: Orders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,OrderNo,PersonName,PhoneNo,Email,Address,OrderDate,ApplicationUserId")] Order order)
        {
            if (id != order.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.Id))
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
            ViewData["ApplicationUserId"] = new SelectList(_context.ApplicationUsers, "Id", "Id", order.ApplicationUserId);
            return View(order);
        }

        // GET: Orders/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.ApplicationUser)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
    }
}
