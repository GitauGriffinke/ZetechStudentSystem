using System.ComponentModel.DataAnnotations;

namespace ZetechStudentSystem.Models
{
	public class Course
	{
		public int CourseId { get; set; }

		[Required(ErrorMessage = "Course code is required")]
		[Display(Name = "Course Code")]
		public string CourseCode { get; set; }

		[Required(ErrorMessage = "Course name is required")]
		[Display(Name = "Course Name")]
		public string CourseName { get; set; }

		[Display(Name = "Description")]
		public string Description { get; set; }

		[Required(ErrorMessage = "Credit hours are required")]
		[Range(1, 10, ErrorMessage = "Credit hours must be between 1 and 10")]
		[Display(Name = "Credit Hours")]
		public int CreditHours { get; set; }

		[Required(ErrorMessage = "Department is required")]
		public string Department { get; set; }

		public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
	}
}