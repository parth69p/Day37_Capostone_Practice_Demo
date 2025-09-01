/// this file will consist of application DbContext class which is responsible for interacting with the database
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Models;
namespace StudentManagementAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            // this constructor is used to pass the options to the base DbContext Class
        }
        // by defining db set 
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        // protected override void OnModelCreating(ModelBuilder modelBuilder)
        // {
        //     base.OnModelCreating(modelBuilder);

        //     // Configure relationships and constraints here if needed
        //     modelBuilder.Entity<Enrollment>()
        //         .HasKey(e => new { e.StudentId, e.CourseId });

        //     modelBuilder.Entity<Enrollment>()
        //         .HasOne(e => e.Student)
        //         .WithMany(s => s.Enrollments)
        //         .HasForeignKey(e => e.StudentId);

        //     modelBuilder.Entity<Enrollment>()
        //         .HasOne(e => e.Course)
        //         .WithMany(c => c.Enrollments)
        //         .HasForeignKey(e => e.CourseId);
        // }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Students
            modelBuilder.Entity<Student>().HasData(
                new Student { id = 1, name = "Alice Johnson", age = 20, email = "alice@example.com" },
                new Student { id = 2, name = "Bob Smith", age = 22, email = "bob@example.com" },
                new Student { id = 3, name = "Charlie Brown", age = 21, email = "charlie@example.com" }
            );

            // Seed Courses
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "Mathematics", Description = "Basic Math Concepts", Credits = 3 },
                new Course { Id = 2, Title = "Physics", Description = "Fundamentals of Physics", Credits = 4 },
                new Course { Id = 3, Title = "Computer Science", Description = "Intro to CS", Credits = 5 }
            );

            // Seed Enrollments
            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment { Id = 1, StudentId = 1, CourseId = 1, EnrollmentDate = new DateTime(2023, 09, 01) },
                new Enrollment { Id = 2, StudentId = 1, CourseId = 3, EnrollmentDate = new DateTime(2023, 09, 05) },
                new Enrollment { Id = 3, StudentId = 2, CourseId = 2, EnrollmentDate = new DateTime(2023, 09, 07) }
            );
        }

    }
}