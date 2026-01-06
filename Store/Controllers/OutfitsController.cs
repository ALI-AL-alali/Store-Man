using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store;
using Store.Models;
using Store.Models.Outfits;

namespace Store.Controllers
{
    public class OutfitsController : BaseController
    {
        private readonly AppDbContext _context;

        public OutfitsController(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var outfits = _context.Outfits.Include(o => o.Items).ThenInclude(oi => oi.Product).ThenInclude(p => p.Images).ToList();
            return View(outfits);
        }
    }
}
