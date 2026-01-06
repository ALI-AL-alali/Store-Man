using Microsoft.AspNetCore.Mvc;

namespace Store.Controllers
{
    [Route("Admin/[controller]/[action]")]
    public class DashController : BaseController
    {
        public DashController(AppDbContext context) : base(context)
        {
        }
        public IActionResult Index()
        {
            ViewData["Title"] = "الصفحة الرئيسية للوحة الإدارة";
            return View();
        }
    }
}
