using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIMS.Data;
using SIMS.Models;
using System.Diagnostics;

namespace SIMS.Controllers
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
        // Dashboard
        [Authorize]
        public async Task<IActionResult> Index()
        {
            // Check user role
            var username = User.Identity.Name;
            var user = await _context.Users.Include(u => u.Role)
                            .FirstOrDefaultAsync(u => u.Username == username);

            if (user.Role?.Name == "Admin")
            {
                // Admin Dashboard - counts
                ViewBag.TotalStudents = await _context.Students.CountAsync();
                ViewBag.TotalTeachers = await _context.Teachers.CountAsync();
                ViewBag.TotalClass = await _context.Classes.CountAsync();
                ViewBag.TotalSubject = await _context.Subjects.CountAsync();
                ViewBag.TotalGuardians = await _context.Guardians.CountAsync();
                ViewBag.TotalUsers = await _context.Users.CountAsync();
                ViewBag.TotalRoles = await _context.Roles.CountAsync();
                return View("AdminDashboard");
            }

            // Normal user Dashboard
            var teacher = await _context.Teachers
                .Include(t => t.Subjects)
                    .ThenInclude(s => s.Class)
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.User != null && t.User.Username == username); // or .Email if login email

            if (teacher == null)
                return Unauthorized();
            return View("UserDashboard", teacher);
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
