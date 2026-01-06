using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Models;

namespace Store.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin/[controller]/[action]")]
    public class AdminCategoriesController : BaseController
    {
        public AdminCategoriesController(AppDbContext context)
            : base(context)
        {
        }

        // GET: Admin/AdminCategories/Index
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories.ToListAsync();
            ViewData["Title"] = "إدارة الأقسام";
            return View(categories);
        }

        // GET: Admin/AdminCategories/Create
        public IActionResult Create()
        {
            ViewData["Title"] = "إضافة قسم جديد";
            return View();
        }

        // POST: Admin/AdminCategories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category model)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم إضافة القسم بنجاح";
                return RedirectToAction(nameof(Index));
            }
            ViewData["Title"] = "إضافة قسم جديد";
            return View(model);
        }

        // GET: Admin/AdminCategories/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            ViewData["Title"] = "تعديل القسم";
            return View(category);
        }

        // POST: Admin/AdminCategories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category model)
        {
            if (id != model.CategoryId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم تحديث القسم بنجاح";
                return RedirectToAction(nameof(Index));
            }
            ViewData["Title"] = "تعديل القسم";
            return View(model);
        }

        // POST: Admin/AdminCategories/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم حذف القسم بنجاح";
            return RedirectToAction(nameof(Index));
        }
    }
}
