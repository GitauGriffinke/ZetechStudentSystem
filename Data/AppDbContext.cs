using Microsoft.EntityFrameworkCore;
using ZetechStudentSystem.Models;

namespace ZetechStudentSystem.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<Student> Students { get; set; }
		public DbSet<Course> Courses { get; set; }
		public DbSet<Enrollment> Enrollments { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Course>().HasData(
				new Course { CourseId = 1, CourseCode = "CS101", CourseName = "Introduction to Programming", CreditHours = 3, Department = "Computer Science", Description = "Learn the basics of programming with C#" },
				new Course { CourseId = 2, CourseCode = "CS201", CourseName = "Data Structures & Algorithms", CreditHours = 3, Department = "Computer Science", Description = "Arrays, linked lists, trees and sorting algorithms" },
				new Course { CourseId = 3, CourseCode = "IT101", CourseName = "Database Systems", CreditHours = 3, Department = "Information Technology", Description = "SQL, database design and normalization" },
				new Course { CourseId = 4, CourseCode = "IT201", CourseName = "Computer Networks", CreditHours = 3, Department = "Information Technology", Description = "Networking protocols and infrastructure" },
				new Course { CourseId = 5, CourseCode = "CS301", CourseName = "Web Development", CreditHours = 4, Department = "Computer Science", Description = "HTML, CSS, JavaScript and ASP.NET Core" }
			);
		}
	}
}