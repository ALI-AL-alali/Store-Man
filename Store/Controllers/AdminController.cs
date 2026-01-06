using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Models;
using Store.Models.Auth;
using Store.Models.ViewModels;

namespace Store.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin/[controller]/[action]")]
    public class AdminController : BaseController
    {
        private readonly PasswordHasher<User> _passwordHasher;

        public AdminController(AppDbContext context)
            : base(context)
        {
            _passwordHasher = new PasswordHasher<User>();
        }

        // GET: Admin/Index
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "لوحة الإدارة";

            // Get counts for dashboard
            ViewBag.UserCount = await _context.Users.CountAsync();
            ViewBag.ProductCount = await _context.Products.CountAsync();
            ViewBag.OrderCount = await _context.Orders.CountAsync();
            ViewBag.Revenue = await _context.Orders.SumAsync(o => o.TotalPrice);

            return View();
        }

        // GET: Admin/Users
        public async Task<IActionResult> Users()
        {
            var users = await _context.Users.ToListAsync();
            ViewData["Title"] = "عرض المستخدمين";
            return View(users);
        }

        // GET: Admin/CreateUser
        public IActionResult CreateUser()
        {
            ViewData["Title"] = "إضافة مستخدم جديد";
            return View();
        }

        // POST: Admin/CreateUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(User model)
        {
            if (ModelState.IsValid)
            {
                var user = new User
                {
                    UserId = Guid.NewGuid().ToString(),
                    FullName = model.FullName,
                    Email = model.Email,
                    PasswordHash = _passwordHasher.HashPassword(null, model.PasswordHash),
                    Role = model.Role ?? "Customer",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                TempData["Success"] = "تم إضافة المستخدم بنجاح";
                return RedirectToAction(nameof(Users));
            }

            ViewData["Title"] = "إضافة مستخدم جديد";
            return View(model);
        }

        // GET: Admin/EditUser/5
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new User
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive
            };

            ViewData["Title"] = "تعديل المستخدم";
            return View(model);
        }

        // POST: Admin/EditUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(string id, User model)
        {
            if (id != model.UserId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return NotFound();
                }

                user.FullName = model.FullName;
                user.Email = model.Email;
                user.Role = model.Role;
                user.IsActive = model.IsActive;

                _context.Update(user);
                await _context.SaveChangesAsync();

                TempData["Success"] = "تم تحديث المستخدم بنجاح";
                return RedirectToAction(nameof(Users));
            }

            ViewData["Title"] = "تعديل المستخدم";
            return View(model);
        }

        // POST: Admin/DeleteUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "تم حذف المستخدم بنجاح";
            return RedirectToAction(nameof(Users));
        }
    }
}
