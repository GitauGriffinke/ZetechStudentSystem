using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZetechStudentSystem.Data;

namespace ZetechStudentSystem.Controllers
{
	public class HomeController : Controller
	{
		private readonly AppDbContext _context;

		public HomeController(AppDbContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index()
		{
			ViewBag.TotalStudents = await _context.Students.CountAsync();
			ViewBag.TotalCourses = await _context.Courses.CountAsync();
			ViewBag.TotalEnrollments = await _context.Enrollments.CountAsync();
			return View();
		}

		public IActionResult Privacy()
		{
			return View();
		}
	}
}