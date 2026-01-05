using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SIMS.Data;
using SIMS.Models;
namespace SIMS.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;
        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }
        // Index
        public async Task<IActionResult> Index()
        {
            var students = _context.Students
                .Include(s => s.Class)
                .Include(s => s.Guardian);
            return View(await students.ToListAsync());
        }

        // Create GET
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.ClassId = new SelectList(_context.Classes, "Id", "Name");
            ViewBag.GuardianId = new SelectList(_context.Guardians, "Id", "Name");
            return View();
        }

        // Create POST
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ClassId = new SelectList(_context.Classes, "Id", "Name", student.ClassId);
            ViewBag.GuardianId = new SelectList(_context.Guardians, "Id", "Name", student.GuardianId);
            return View(student);
        }

        // Edit GET
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            ViewBag.ClassId = new SelectList(_context.Classes, "Id", "Name", student.ClassId);
            ViewBag.GuardianId = new SelectList(_context.Guardians, "Id", "Name", student.GuardianId);
            return View(student);
        }

        // Edit POST
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ClassId = new SelectList(_context.Classes, "Id", "Name", student.ClassId);
            ViewBag.GuardianId = new SelectList(_context.Guardians, "Id", "Name", student.GuardianId);
            return View(student);
        }

        // Delete GET
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students
                .Include(s => s.Class)
                .Include(s => s.Guardian)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();

            return View(student);
        }

        // Delete POST
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
