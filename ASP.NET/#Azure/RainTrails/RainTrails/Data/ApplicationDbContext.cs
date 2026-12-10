using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using RainTrails.Models;
using Microsoft.EntityFrameworkCore;

namespace RainTrails.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }
        public virtual DbSet<Ticket> Tickets { get; set; }
        public virtual DbSet<Train> Trains { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }
        public virtual DbSet<CartItem> CartItems { get; set; }
        public virtual DbSet<ApplicationUser> ApplicationUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Train <-> Tickets (one-to-many)
            // ==============================
            modelBuilder.Entity<Train>()
                .HasMany(ti => ti.Tickets)
                .WithOne(t => t.Train)
                .HasForeignKey(t => t.TrainId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
