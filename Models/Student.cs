using System.ComponentModel.DataAnnotations;

namespace ZetechStudentSystem.Models
{
	public class Student
	{
		public int StudentId { get; set; }

		[Required(ErrorMessage = "First name is required")]
		[Display(Name = "First Name")]
		public string FirstName { get; set; }

		[Required(ErrorMessage = "Last name is required")]
		[Display(Name = "Last Name")]
		public string LastName { get; set; }

		[Required(ErrorMessage = "Email is required")]
		[EmailAddress(ErrorMessage = "Enter a valid email")]
		public string Email { get; set; }

		[Required(ErrorMessage = "Phone number is required")]
		[Display(Name = "Phone Number")]
		public string PhoneNumber { get; set; }

		[Required(ErrorMessage = "Date of birth is required")]
		[Display(Name = "Date of Birth")]
		[DataType(DataType.Date)]
		public DateTime DateOfBirth { get; set; }

		[Display(Name = "Registration No.")]
		public string? RegistrationNumber { get; set; }

		[Display(Name = "Date Registered")]
		public DateTime EnrollmentDate { get; set; } = DateTime.Now;

		// Links to enrollments
		public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

		// Helper to get full name
		[Display(Name = "Full Name")]
		public string FullName => $"{FirstName} {LastName}";
	}
}

