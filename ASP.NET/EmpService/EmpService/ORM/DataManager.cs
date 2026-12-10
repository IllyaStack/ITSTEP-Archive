using EmpService.Models;
using Microsoft.EntityFrameworkCore;

namespace EmpService.ORM
{
    public class DataManager(DbContextOptions<DataManager> options) : DbContext(options)
    {
        public virtual DbSet<EmployeeModel> Employees { get; set; }
    }
}
