using Dalil_Academy.core.Entities;
using DalilAcademy.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DalilAcademy.Infra.Data
{
    public class AppDbContext(
        DbContextOptions<AppDbContext> options)
        : DbContext(options)
    {
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Student> Students => Set<Student>();

        public DbSet<Instructor> Instructors => Set<Instructor>();

        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Payment> Payments => Set<Payment>();


        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly);

            modelBuilder.Entity<Student>()
             .HasIndex(s => s.UserId)
                 .IsUnique();
        }
        protected override void OnConfiguring(
     DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSeeding((context, _) =>
            {
                // 1. Add students only if none exist.
                if (!context.Set<Student>().Any())
                {
                    context.Set<Student>().AddRange(
                        new Student
                        {
                            FullName = "Ahmad Ali",
                            Email = "ahmad@example.com",
                            PhoneNumber = "0790000001"
                        },
                        new Student
                        {
                            FullName = "Taimaa Ahmad",
                            Email = "lina@example.com",
                            PhoneNumber = "0790000002"
                        },
                        new Student
                        {
                            FullName = "Sara Khaled",
                            Email = "sara@example.com",
                            PhoneNumber = "0790000003"
                        });

                    context.SaveChanges();
                }
                if (!context.Set<User>().Any())
                {
                    context.Set<User>().AddRange(
                        new User
                        {
                            Email = "admin@dalil.com",
                            Role = Roles.Admin,
                            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin@123")
                        },
                         new User
                         {
                             Email = "student@dalil.com",
                             Role = Roles.Student,
                             PasswordHash = BCrypt.Net.BCrypt.HashPassword("st@123")
                         });

                    context.SaveChanges();
                }

                // 2. Add instructors and courses if no instructors exist.
                if (!context.Set<Instructor>().Any())
                {
                    var safaa = new Instructor
                    {
                        FullName = "Safaa Ahmad",
                        Email = "safaa@example.com"
                    };

                    var reem = new Instructor
                    {
                        FullName = "Reem Hazim",
                        Email = "reem@example.com"
                    };
                    context.Set<Instructor>().AddRange(safaa, reem);
                    context.SaveChanges();

                    if (!context.Set<Course>().Any())
                    {
                        context.Set<Course>().AddRange(
                            new Course
                            {
                                Title = "C# Fundamentals",
                                Price = 50,
                                InstructorId = safaa.Id
                            },
                            new Course
                            {
                                Title = "ASP.NET Core Web API",
                                Price = 80,
                                InstructorId = safaa.Id
                            },
                            new Course
                            {
                                Title = "PostgreSQL Essentials",
                                Price = 60,
                                InstructorId = reem.Id
                            });

                        context.SaveChanges();
                    }
                }

                if (!context.Set<Enrollment>().Any())
                {
                    var firstStudent = context.Set<Student>().FirstOrDefault(s => s.Email == "ahmad@example.com");
                    var firstCourse = context.Set<Course>().FirstOrDefault(c => c.Title == "C# Fundamentals");
                    var secondCourse = context.Set<Course>().FirstOrDefault(c => c.Title == "ASP.NET Core Web API");

                    if (firstStudent != null && firstCourse != null && secondCourse != null)
                    {
                        context.Set<Enrollment>().AddRange(
                            new Enrollment
                            {
                                StudentId = firstStudent.Id,
                                CourseId = firstCourse.Id
                            },
                            new Enrollment
                            {
                                StudentId = firstStudent.Id,
                                CourseId = secondCourse.Id
                            }
                        );
                        context.SaveChanges();
                    }

                }
            });
        }
    }
}
   