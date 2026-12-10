using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Novyni365.Models;

namespace Novyni365.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {}

        public virtual DbSet<Category> Category { get; set; }
        public virtual DbSet<Article> Articles { get; set; }
        public virtual DbSet<Status> Statuses { get; set; }
    }
}
