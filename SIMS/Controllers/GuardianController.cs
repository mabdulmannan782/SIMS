using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS.Data;
using SIMS.Models;

namespace SIMS.Controllers
{
    public class GuardianController : Controller
    {
        private readonly ApplicationDbContext _context;
        public GuardianController(ApplicationDbContext context) => _context = context;

        public IActionResult Index() => View(_context.Guardians.ToList());
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create(Guardian guardian)
        {
            if (ModelState.IsValid)
            {
                _context.Guardians.Add(guardian);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(guardian);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var guardian = _context.Guardians.Find(id);
            if (guardian == null) return NotFound();
            return View(guardian);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Guardian guardian)
        {
            if (id != guardian.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(guardian);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(guardian);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var guardian = _context.Guardians.Find(id);
            if (guardian == null) return NotFound();
            return View(guardian);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var guardian = _context.Guardians.Find(id);
            _context.Guardians.Remove(guardian);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
