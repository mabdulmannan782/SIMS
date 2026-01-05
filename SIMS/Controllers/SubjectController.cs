using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SIMS.Data;
using SIMS.Models;

namespace SIMS.Controllers
{
    public class SubjectController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SubjectController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var subjects = _context.Subjects
                .Include(s => s.Class)
                .Include(s => s.Teacher);

            return View(await subjects.ToListAsync());
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.ClassId = new SelectList(_context.Classes, "Id", "Name");
            ViewBag.TeacherId = new SelectList(_context.Teachers, "Id", "Name");
            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create(Subject subject)
        {
            if (ModelState.IsValid)
            {
                _context.Subjects.Add(subject);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ClassId = new SelectList(_context.Classes, "Id", "Name");
            ViewBag.TeacherId = new SelectList(_context.Teachers, "Id", "Name");
            return View(subject);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var subject = _context.Subjects.Find(id);
            if (subject == null) return NotFound();

            ViewBag.ClassId = new SelectList(_context.Classes, "Id", "Name", subject.ClassId);
            ViewBag.TeacherId = new SelectList(_context.Teachers, "Id", "Name", subject.TeacherId);

            return View(subject);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Subject subject)
        {
            if (id != subject.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(subject);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ClassId = new SelectList(_context.Classes, "Id", "Name", subject.ClassId);
            ViewBag.TeacherId = new SelectList(_context.Teachers, "Id", "Name", subject.TeacherId);

            return View(subject);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var subject = _context
                .Subjects
                .Include(s => s.Class)
                .Include(s => s.Teacher)
                .FirstOrDefault(s => s.Id == id);

            if (subject == null) return NotFound();
            return View(subject);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var subject = _context.Subjects.Find(id);
            _context.Subjects.Remove(subject);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
