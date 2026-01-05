using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS.Data;
using SIMS.Models;

namespace SIMS.Controllers
{
    public class ClassController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ClassController(ApplicationDbContext context) => _context = context;

        public IActionResult Index() => View(_context.Classes.ToList());
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create(Class cls)
        {
            if (ModelState.IsValid)
            {
                _context.Classes.Add(cls);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(cls);
        }
        // EDIT (GET)
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var cls = _context.Classes.Find(id);
            if (cls == null) return NotFound();
            return View(cls);
        }

        // EDIT (POST)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Class cls)
        {
            if (id != cls.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(cls);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(cls);
        }

        // DELETE (GET)
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var cls = _context.Classes.Find(id);
            if (cls == null) return NotFound();
            return View(cls);
        }

        // DELETE (POST)
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var cls = _context.Classes.Find(id);
            _context.Classes.Remove(cls);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
