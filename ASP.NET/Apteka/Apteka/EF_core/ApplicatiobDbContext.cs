using Microsoft.EntityFrameworkCore;
using Apteka.Models;

namespace Apteka.EF_core
{
    public class ApplicatiobDbContext(DbContextOptions<ApplicatiobDbContext> option) : DbContext(option)
    {
        public virtual DbSet<Medicine> Medicines { get; set; }
        public virtual DbSet<Pharmacy> Pharmacies { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }
        public virtual DbSet<PharmacyMedicine> PharmacyMedicines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. PharmacyMedicine:
            // ========================
            modelBuilder.Entity<PharmacyMedicine>()
                .HasKey(pm => new { pm.MedicineId, pm.PharmacyId });

            modelBuilder.Entity<PharmacyMedicine>()
                .HasOne(pm => pm.Medicine)
                .WithMany(m => m.PharmacyMedicines)
                .HasForeignKey(pm => pm.MedicineId);

            modelBuilder.Entity<PharmacyMedicine>()
                .HasOne(pm => pm.Pharmacy)
                .WithMany(m => m.PharmacyMedicines)
                .HasForeignKey(pm => pm.PharmacyId);

            // 2. Order <-> OrderItem: 
            // =======================
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId);

            // 3. Order <-> Pharmacy: 
            // =======================
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Pharmacy)
                .WithMany(p => p.Orders)
                .HasForeignKey(o => o.PharmacyId);

            // 4. OrderItem <-> Medicine: 
            // =======================
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Medicine)
                .WithMany()
                .HasForeignKey(oi => oi.MedicineId);
        }
    }
}
