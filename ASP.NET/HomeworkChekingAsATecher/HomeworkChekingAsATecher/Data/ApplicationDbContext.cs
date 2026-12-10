using HomeworkChekingAsATecher.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HomeworkChekingAsATecher.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUsers>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Homework> Homeworks { get; set; }
        public virtual DbSet<Student> Students { get; set; }    
        public virtual DbSet<Teacher> Teachers { get; set; }
        public virtual DbSet<HomeworkStudent> HomeworkStudents { get; set; }
        public virtual DbSet<StudentTeacher> StudentTeacher { get; set; }
        public virtual DbSet<ApplicationUsers> ApplicationUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // HomeworkStudent Table Desription
            // ================================
            modelBuilder.Entity<HomeworkStudent>()
                .HasKey(hs => new {hs.HomeworkId, hs.StudentId});

            modelBuilder.Entity<HomeworkStudent>()
                .HasOne(hs => hs.Homework)
                .WithMany(h => h.HomeworkStudents)
                .HasForeignKey(hs => hs.HomeworkId);

            modelBuilder.Entity<HomeworkStudent>()
                .HasOne(hs => hs.Student)
                .WithMany(s => s.HomeworkStudents)
                .HasForeignKey(hs => hs.StudentId);

            // StudentTeacher Table Desription
            // ===============================
            modelBuilder.Entity<StudentTeacher>()
                .HasKey(st => new { st.StudentId, st.TeacherId });

            modelBuilder.Entity<StudentTeacher>()
                .HasOne(st => st.Student)
                .WithMany(s => s.StudentTeacher)
                .HasForeignKey(st => st.StudentId);

            modelBuilder.Entity<StudentTeacher>()
                .HasOne(st => st.Teacher)
                .WithMany(t => t.StudentTeacher)
                .HasForeignKey(st => st.TeacherId);

            // Category <-> Teacher (one-to-many)
            // ==============================
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Teachers)
                .WithOne(t => t.Category)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Category <-> Homework (one-to-many)
            // ==============================
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Homeworks)
                .WithOne(h => h.Category)
                .HasForeignKey(h => h.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Teacher <-> Homework (one-to-many)
            // ==============================
            modelBuilder.Entity<Teacher>()
               .HasMany(t => t.Homeworks)
               .WithOne(h => h.Teacher)
               .HasForeignKey(h => h.TeacherId)
               .OnDelete(DeleteBehavior.Restrict);

            //// Student <-> ApplicationUsers (UserId FK)
            //modelBuilder.Entity<Student>()
            //    .HasOne(s => s.User)
            //    .WithMany()
            //    .HasForeignKey(s => s.UserId)
            //    .OnDelete(DeleteBehavior.NoAction);

            //// Teacher <-> ApplicationUsers (UserId FK)
            //modelBuilder.Entity<Teacher>()
            //    .HasOne(t => t.User)
            //    .WithMany()
            //    .HasForeignKey(t => t.UserId)
            //    .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.User)
                .WithMany() // якщо в ApplicationUsers немає колекції студентів, інакше вкажи навпаки
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict); // щоб уникнути cascade delete
        }
    }
}
