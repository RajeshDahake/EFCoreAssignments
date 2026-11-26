using Microsoft.EntityFrameworkCore;
using UniversityEnrollment.Models;

namespace UniversityEnrollment.Data;

public class UniversityDbContext : DbContext
{
    public UniversityDbContext(DbContextOptions<UniversityDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();

    public DbSet<Course> Courses => Set<Course>();

    public DbSet<Department> Departments => Set<Department>();

    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureEnrollment(modelBuilder);

        ConfigureCourse(modelBuilder);

        SeedData(modelBuilder);
    }

    private static void ConfigureEnrollment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Enrollment>()
            .HasKey(e => new
            {
                e.StudentId,
                e.CourseId
            });

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Course)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureCourse(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>()
            .HasOne(c => c.Department)
            .WithMany(d => d.Courses)
            .HasForeignKey(c => c.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>().HasData(
            new Department
            {
                DepartmentId = 1,
                Name = "Computer Science"
            });

        modelBuilder.Entity<Course>().HasData(
            new Course
            {
                CourseId = 1,
                Title = "ASP.NET Core",
                DepartmentId = 1
            },
            new Course
            {
                CourseId = 2,
                Title = "Entity Framework Core",
                DepartmentId = 1
            });

        modelBuilder.Entity<Student>().HasData(
            new Student
            {
                StudentId = 1,
                Name = "Rajesh"
            });

        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment
            {
                StudentId = 1,
                CourseId = 1,
                EnrollmentDate = new DateTime(2026, 1, 10),
                Grade = "A"
            },
            new Enrollment
            {
                StudentId = 1,
                CourseId = 2,
                EnrollmentDate = new DateTime(2026, 1, 11),
                Grade = "A+"
            });
    }
}