using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SIMS.Data;
using SIMS.Models;
using SIMS.Shared;

namespace SIMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // -----------------------------
        // Roles List
        // -----------------------------
        public IActionResult Roles()
        {
            var roles = _context.Roles.ToList();
            return View(roles);
        }

        // -----------------------------
        // Create Role
        // -----------------------------
        public IActionResult CreateRole() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateRole(Role role)
        {
            if (ModelState.IsValid)
            {
                _context.Roles.Add(role);
                _context.SaveChanges();
                return RedirectToAction(nameof(Roles));
            }
            return View(role);
        }
        // Edit Role
        public IActionResult EditRole(int id)
        {
            var role = _context.Roles.Find(id);
            if (role == null) return NotFound();
            return View(role);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditRole(Role role)
        {
            if (ModelState.IsValid)
            {
                _context.Update(role);
                _context.SaveChanges();
                return RedirectToAction(nameof(Roles));
            }
            return View(role);
        }

        // Delete Role
        public IActionResult DeleteRole(int id)
        {
            var role = _context.Roles.Find(id);
            if (role == null) return NotFound();
            return View(role);
        }

        [HttpPost, ActionName("DeleteRole")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteRoleConfirmed(int id)
        {
            var role = _context.Roles.Find(id);
            _context.Roles.Remove(role);
            _context.SaveChanges();
            return RedirectToAction(nameof(Roles));
        }


        // -----------------------------
        // Users List
        // -----------------------------
        public IActionResult Users()
        {
            var users = _context.Users.Include(u => u.Role).ToList();
            return View(users);
        }

        // -----------------------------
        // Create User
        // -----------------------------
        public IActionResult CreateUser()
        {
            ViewBag.RoleId = new SelectList(_context.Roles, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateUser(User user)
        {
            if (ModelState.IsValid)
            {
                var CreateUser = new User
                {
                    Id = user.Id,
                    Username = user.Username,
                    Password = PasswordHelper.HashPassword(user.Password),
                    RoleId = user.RoleId,
                };
                _context.Users.Add(CreateUser);
                _context.SaveChanges();
                return RedirectToAction(nameof(Users));
            }
            ViewBag.RoleId = new SelectList(_context.Roles, "Id", "Name", user.RoleId);
            return View(user);
        }
        // Edit User
        public IActionResult EditUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            ViewBag.RoleId = new SelectList(_context.Roles, "Id", "Name", user.RoleId);
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Update(user);
                _context.SaveChanges();
                return RedirectToAction(nameof(Users));
            }
            ViewBag.RoleId = new SelectList(_context.Roles, "Id", "Name", user.RoleId);
            return View(user);
        }

        // Delete User
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.Include(u => u.Role).FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost, ActionName("DeleteUser")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteUserConfirmed(int id)
        {
            var user = _context.Users.Find(id);
            _context.Users.Remove(user);
            _context.SaveChanges();
            return RedirectToAction(nameof(Users));
        }
    }
}
