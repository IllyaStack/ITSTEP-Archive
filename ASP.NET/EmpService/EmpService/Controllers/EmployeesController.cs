using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmpService.Models;
using EmpService.ORM;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace EmpService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController(DataManager context, IWebHostEnvironment environment) : ControllerBase
    {
        private readonly DataManager _context = context;
        private readonly IWebHostEnvironment _environment = environment;

        // GET: api/Employees
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeModel>>> GetEmployees()
        {
            if (_context.Employees == null)
                return NotFound();
            return await _context.Employees
                .Select(emp => new EmployeeModel() {
                    Id = emp.Id,  
                    EmployeeName = emp.EmployeeName,
                    EmployeeOccupation = emp.EmployeeOccupation,
                    ImageFile = emp.ImageFile,
                    ImageSrc = string.Format("{0}://{1}{2}/Images/{3}",
                        Request.Scheme, Request.Host, Request.PathBase, emp.ImageName)
                })
                .ToListAsync();
        }

        // GET: api/Employees/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeModel>> GetEmployeeModel([FromRoute]int id)
        {
            var employeeModel = await _context.Employees.FindAsync(id);

            if (employeeModel == null)
                return NotFound();

            return employeeModel;
        }

        // PUT: api/Employees/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmployeeModel([FromRoute]int id, [FromForm] EmployeeModel employeeModel)
        {
            if (id != employeeModel.Id)
                return BadRequest();

            //* 
            if (employeeModel.ImageFile != null)
            {
                DeleteImage(employeeModel.ImageName);
                employeeModel.ImageName = await SaveImage(employeeModel.ImageFile);

            }

            _context.Entry(employeeModel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeModelExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // POST: api/Employees
        [HttpPost]
        public async Task<ActionResult<EmployeeModel>> PostEmployeeModel([FromForm] EmployeeModel employeeModel)
        {
            //*
            employeeModel.ImageName = await SaveImage(employeeModel.ImageFile);

            _context.Employees.Add(employeeModel);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEmployeeModel", new { id = employeeModel.Id }, employeeModel);
        }

        // DELETE: api/Employees/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployeeModel([FromRoute] int id)
        {
            var employeeModel = await _context.Employees.FindAsync(id);
            if (employeeModel == null)
                return NotFound();

            //* 
            DeleteImage(employeeModel.ImageName);

            _context.Employees.Remove(employeeModel);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EmployeeModelExists(int id)
        {
            return _context.Employees.Any(e => e.Id == id);
        }

        //**
        [NonAction]
        public async Task<string> SaveImage(IFormFile imageFile)
        {
            string imageName = new string(Path.GetFileNameWithoutExtension(imageFile.Name)
                .Take(10).ToArray()).Replace(' ', '_');
            // ->
            imageName += DateTime.Now.ToString("yymmssfff") + Path.GetExtension(imageFile.FileName);
            string imagePath = Path.Combine(_environment.ContentRootPath, "Images", imageName);
            // ->
            using (FileStream fs = new(imagePath, FileMode.Create)) 
                await imageFile.CopyToAsync(fs);
            return imageName;
        }

        //** 
        [NonAction]
        public void DeleteImage(string imageName)
        {
            if (!string.IsNullOrEmpty(imageName))
            {
                string imagePath = Path.Combine(_environment.ContentRootPath, "Images", imageName);
                if (System.IO.File.Exists(imagePath))
                    System.IO.File.Delete(imagePath);
            }
        }

    }
}
