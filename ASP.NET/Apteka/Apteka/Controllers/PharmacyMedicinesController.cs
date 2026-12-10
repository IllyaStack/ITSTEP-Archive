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
    public class PharmacyMedicinesController(ApplicatiobDbContext context) : ControllerBase
    {
        private readonly ApplicatiobDbContext _context = context;

        // GET: api/PharmacyMedicines
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PharmacyMedicine>>> GetPharmacyMedicines()
        {
            return await _context.PharmacyMedicines
                .Include(pm => pm.Medicine)
                .Include(pm => pm.Pharmacy)
                .ToListAsync(); 
        }

        //* GET: api/PharmacyMedicines/by-pharmacy/5
        [HttpGet("by-pharmacy/{pharmacyId}")]
        public async Task<ActionResult<IEnumerable<PharmacyMedicine>>> GetMedicinesByPharmacy(int pharmacyId)
        {
            return await _context.PharmacyMedicines
                .Where(pm => pm.PharmacyId == pharmacyId)
                .Include(pm => pm.Medicine)
                .ToListAsync();
        }

        //* GET: api/PharmacyMedicines/by-medicine/5
        [HttpGet("by-medicine/{medicineId}")]
        public async Task<ActionResult<IEnumerable<PharmacyMedicine>>> GetPharmaciesByMedicine(int medicineId)
        {
            return await _context.PharmacyMedicines
                .Where(pm => pm.MedicineId == medicineId)
                .Include(pm => pm.Pharmacy)
                .ToListAsync();
        }

        //* GET: api/PharmacyMedicines/5/10
        [HttpGet("{medicineId}/{pharmacyId}")]
        public async Task<ActionResult<PharmacyMedicine>> GetPharmacyMedicine(int medicineId, int pharmacyId)
        {
            var result = await _context.PharmacyMedicines
                .Where(pm => pm.MedicineId == medicineId && pm.PharmacyId == pharmacyId)
                .Include(pm => pm.Medicine)
                .Include(pm => pm.Pharmacy)
                .FirstOrDefaultAsync();

            if (result == null) return NotFound();
            else return result;
        }

        // PUT: api/PharmacyMedicines/5/10
        [HttpPut("{medicineId}/{pharmacyId}")]
        public async Task<IActionResult> PutPharmacyMedicine(int medicineId, int pharmacyId, PharmacyMedicine pharmacyMedicine)
        {
            if (medicineId != pharmacyMedicine.MedicineId || 
                pharmacyId != pharmacyMedicine.PharmacyId) return BadRequest();

            _context.Entry(pharmacyMedicine).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PharmacyMedicineExists(medicineId, pharmacyId)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // POST: api/PharmacyMedicines
        [HttpPost]
        public async Task<ActionResult<PharmacyMedicine>> PostPharmacyMedicine(PharmacyMedicine pharmacyMedicine)
        {
            var existingRecord = await _context.PharmacyMedicines
                .FirstOrDefaultAsync(pm=>pm.MedicineId==pharmacyMedicine.MedicineId &&
                                         pm.PharmacyId == pharmacyMedicine.PharmacyId);

            if (existingRecord != null) {
                existingRecord.Quantity = pharmacyMedicine.Quantity;
                _context.Entry(existingRecord).State = EntityState.Modified;
            }else _context.PharmacyMedicines.Add(pharmacyMedicine);

            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPharmacyMedicine", new { id = pharmacyMedicine.MedicineId }, pharmacyMedicine);
        }

        // DELETE: api/PharmacyMedicines/5/10
        [HttpDelete("{medicineId}/{pharmacyId}")]
        public async Task<IActionResult> DeletePharmacyMedicine(int medicineId, int pharmacyId)
        {
            var pharmacyMedicine = await _context.PharmacyMedicines
                .FirstOrDefaultAsync(pm => pm.MedicineId == medicineId && 
                                     pm.PharmacyId == pharmacyId);

            if (pharmacyMedicine == null) return NotFound();

            _context.PharmacyMedicines.Remove(pharmacyMedicine);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PharmacyMedicineExists(int pharmacyId, int medicineId)
        {
            return _context.PharmacyMedicines.Any(e => e.MedicineId == medicineId && e.PharmacyId == pharmacyId);
        }
    }
}
