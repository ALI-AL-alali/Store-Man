using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Models;

namespace Store.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin/[controller]/[action]")]
    public class AdminBrandsController : BaseController
    {
        public AdminBrandsController(AppDbContext context)
            : base(context)
        {
        }

        // GET: Admin/AdminBrands/Index
        public async Task<IActionResult> Index()
        {
            var brands = await _context.Brands.ToListAsync();
            ViewData["Title"] = "إدارة الماركات";
            return View(brands);
        }

        // GET: Admin/AdminBrands/Create
        public IActionResult Create()
        {
            ViewData["Title"] = "إضافة ماركة جديدة";
            return View();
        }

        // POST: Admin/AdminBrands/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Brand model)
        {
            if (ModelState.IsValid)
            {
                _context.Brands.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم إضافة الماركة بنجاح";
                return RedirectToAction(nameof(Index));
            }
            ViewData["Title"] = "إضافة ماركة جديدة";
            return View(model);
        }

        // GET: Admin/AdminBrands/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand == null)
            {
                return NotFound();
            }
            ViewData["Title"] = "تعديل الماركة";
            return View(brand);
        }

        // POST: Admin/AdminBrands/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Brand model)
        {
            if (id != model.BrandId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم تحديث الماركة بنجاح";
                return RedirectToAction(nameof(Index));
            }
            ViewData["Title"] = "تعديل الماركة";
            return View(model);
        }

        // POST: Admin/AdminBrands/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand == null)
            {
                return NotFound();
            }
            _context.Brands.Remove(brand);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم حذف الماركة بنجاح";
            return RedirectToAction(nameof(Index));
        }
    }
}
