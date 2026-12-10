using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class HospitalContext : DbContext
    {
        public DbSet<Doctors> Doctors { get; set; }
        public DbSet<Wards> Wards { get; set; }
        public DbSet<Examinations> Examinations { get; set; }
        public DbSet<DoctorsExaminations> DoctorsExaminations { get;set; }
        public DbSet<Departments> Departments { get; set; }


        private string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDb;Database=Hospital";
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }
    }
}
