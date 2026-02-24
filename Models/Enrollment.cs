using System.ComponentModel.DataAnnotations;

namespace ZetechStudentSystem.Models
{
	public class Enrollment
	{
		public int EnrollmentId { get; set; }

		public int StudentId { get; set; }

		public int CourseId { get; set; }

		[Display(Name = "Date Enrolled")]
		public DateTime EnrollmentDate { get; set; } = DateTime.Now;

		[Range(0, 100, ErrorMessage = "Grade must be between 0 and 100")]
		public double? Grade { get; set; }

		public Student Student { get; set; }

		public Course Course { get; set; }
	}
}
