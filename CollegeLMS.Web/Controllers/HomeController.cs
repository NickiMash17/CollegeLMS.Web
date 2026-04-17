using System.Diagnostics;
using CollegeLMS.Web.Data;
using CollegeLMS.Web.Models;
using CollegeLMS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeLMS.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new DashboardViewModel
            {
                StudentCount = await _context.Students.CountAsync(),
                CourseCount = await _context.Courses.CountAsync(),
                ModuleCount = await _context.Modules.CountAsync(),
                DepartmentCount = await _context.Departments.CountAsync(),
                LecturerCount = await _context.Lecturers.CountAsync(),
                RecentStudents = await _context.Students
                    .AsNoTracking()
                    .OrderByDescending(s => s.EnrollmentDate)
                    .Take(5)
                    .ToListAsync(),
                RecentModules = await _context.Modules
                    .Include(m => m.Course)
                    .AsNoTracking()
                    .OrderByDescending(m => m.Id)
                    .Take(5)
                    .ToListAsync()
            };

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
