using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class Hospital9Context : DbContext
    {
        public DbSet<Doctors> Doctors { get; set; }
        public DbSet<Diseases> Diseases { get; set; }
        public DbSet<Departments> Departments { get; set; }
        public DbSet<Wards> Wards { get; set; }
        public DbSet<Examination> Examination { get; set; }

        private string ConnectionString = 
            @"Data Source=(localdb)\MSSQLLocalDb;Initial Catalog=Hospital9";

        protected override OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(ConnectionString);
        }
    }
}
