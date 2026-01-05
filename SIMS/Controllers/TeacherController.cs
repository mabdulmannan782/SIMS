using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SIMS.Data;
using SIMS.Models;

namespace SIMS.Controllers
{
    public class TeacherController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TeacherController(ApplicationDbContext context) => _context = context;

        public IActionResult Index() => View(_context.Teachers.ToList());
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.UserId = new SelectList(_context.Users, "Id", "Username");
            return View();
        } 
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create(Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                _context.Teachers.Add(teacher);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(teacher);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var teacher = _context.Teachers.Find(id);
            if (teacher == null) return NotFound();
            return View(teacher);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Teacher teacher)
        {
            if (id != teacher.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(teacher);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(teacher);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var teacher = _context.Teachers.Find(id);
            if (teacher == null) return NotFound();
            return View(teacher);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var teacher = _context.Teachers.Find(id);
            _context.Teachers.Remove(teacher);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> MyStudents()
        {
            // Login user ka username
            var username = User.Identity.Name;

            // Teacher find karo using User.Username
            var teacher = await _context.Teachers
                .Include(t => t.Subjects)
                    .ThenInclude(s => s.Class)
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.User != null && t.User.Username == username);

            if (teacher == null)
                return Content("Teacher not found for logged-in user: " + username);
                //return Unauthorized();

            // Teacher ke subjects ki class IDs
            var classIds = teacher.Subjects
                .Select(s => s.ClassId)
                .ToList();

            // Un classes ke students
            var students = await _context.Students
                .Include(s => s.Class)
                .Where(s => classIds.Contains(s.ClassId))
                .ToListAsync();

            return View(students);
        }

    }

}
