using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Apteka.EF_core;
using Apteka.Models;

namespace Apteka.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(ApplicatiobDbContext context) : ControllerBase
    {
        private readonly ApplicatiobDbContext _context = context;

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            return await _context.Orders
                .Include(o => o.Pharmacy)
                .Include(o => o.OrderItems)!
                .ThenInclude(oi=>oi.Medicine)
                .ToListAsync();
        }

        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Pharmacy)
                .Include(o => o.OrderItems)!
                .ThenInclude(oi => oi.Medicine)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return order;
        }

        // PUT: api/Orders/5
        [HttpPut("{id}/status")]
        public async Task<IActionResult> PutOrder(int id,[FromBody] OrderStatus newStatus)
        {

            var order = await _context.Orders.FindAsync(id);

            if (order == null) return NotFound();

            order.Status = newStatus;
            _context.Entry(order).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // POST: api/Orders
        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(Order order)
        {
            order.OrderDate = DateTime.Now;
            order.Status= OrderStatus.New;

            double totalAmount = 0;

            foreach (var item in order.OrderItems!)
            {
                var medicine = await _context.Medicines
                    .FindAsync(item.MedicineId);
                if (medicine == null) return BadRequest($"Medicine with ID {item.MedicineId} not found!");

                var pharmacyMedicine = await _context.PharmacyMedicines
                    .FirstOrDefaultAsync(pm => pm.MedicineId == item.MedicineId && pm.PharmacyId == order.PharmacyId);

                if (pharmacyMedicine == null) return BadRequest($"This medicine is not available in this pharmacy!");

                item.MedicineName = medicine.Name;
                item.PricePerUnit = medicine.Price;
                item.TotalItemAmout = item.Quantity * item.PricePerUnit;
                totalAmount += item.TotalItemAmout;

                pharmacyMedicine.Quantity -= item.Quantity;
            }

            order.TotalAmount = totalAmount;
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOrder", new { id = order.Id }, order);
        }

        // DELETE: api/Orders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o=>o.Id == id);
            if (order == null) return NotFound();

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
    }
}
