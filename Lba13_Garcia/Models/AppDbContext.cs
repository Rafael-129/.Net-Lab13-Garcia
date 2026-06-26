using Microsoft.EntityFrameworkCore;

namespace Lba13_Garcia.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Grade> Grades { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Grade
            modelBuilder.Entity<Grade>(entity =>
            {
                entity.HasKey(e => e.IdGrade);
                entity.Property(e => e.Name).HasMaxLength(45);
                entity.Property(e => e.Description).HasMaxLength(45);
            });

            // Course
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.IdCourse);
                entity.Property(e => e.Name).HasMaxLength(45);
            });

            // Student
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.IdStudent);
                entity.Property(e => e.FirstName).HasMaxLength(45);
                entity.Property(e => e.LastName).HasMaxLength(45);
                entity.Property(e => e.Phone).HasMaxLength(45);
                entity.Property(e => e.Email).HasMaxLength(45);

                entity.HasOne(e => e.Grade)
                      .WithMany(g => g.Students)
                      .HasForeignKey(e => e.Grade_IdGrade);
            });

            // Enrollment
            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => e.IdEnrollment);

                entity.HasOne(e => e.Student)
                      .WithMany(s => s.Enrollments)
                      .HasForeignKey(e => e.Student_IdStudent);

                entity.HasOne(e => e.Course)
                      .WithMany(c => c.Enrollments)
                      .HasForeignKey(e => e.Course_IdCourse);
            });
        }
    }
}