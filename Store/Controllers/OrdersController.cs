using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store;
using Store.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Store.Controllers
{
    [Authorize]
    public class OrdersController : BaseController
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var orders = _context.Orders
                .Include(o => o.Items)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        public IActionResult Details(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var order = _context.Orders
                .Include(o => o.User)
                .Include(o => o.Items)
                    .ThenInclude(oi => oi.Product)
                        .ThenInclude(p => p.Images)
                .Include(o => o.Items)
                    .ThenInclude(oi => oi.ProductVariant)
                        .ThenInclude(pv => pv.Size)
                .Include(o => o.Items)
                    .ThenInclude(oi => oi.ProductVariant)
                        .ThenInclude(pv => pv.Color)
                .FirstOrDefault(o => o.OrderId == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Get user's cart items
            var cartItems = _context.CartItems
                .Include(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .Where(ci => ci.UserId == userId)
                .ToList();

            if (!cartItems.Any())
            {
                return Json(new { success = false, message = "السلة فارغة. لا يمكن إنشاء طلب." });
            }

            // Check stock availability
            foreach (var item in cartItems)
            {
                if (item.Quantity > item.ProductVariant.StockQuantity)
                {
                    return Json(new { success = false, message = $"الكمية المطلوبة من {item.ProductVariant.Product.Name} غير متوفرة في المخزون." });
                }
            }

            // Calculate total price
            decimal totalPrice = cartItems.Sum(ci => ci.Quantity * ci.ProductVariant.Product.Price);

            // Create order
            var order = new Order
            {
                UserId = userId,
                TotalPrice = totalPrice,
                Status = "Pending",
                Items = cartItems.Select(ci => new OrderItem
                {
                    ProductId = ci.ProductVariant.ProductId,
                    VariantId = ci.ProductVariant.VariantId,
                    Quantity = ci.Quantity,
                    Price = ci.ProductVariant.Product.Price
                }).ToList()
            };

            _context.Orders.Add(order);

            // Update stock quantities
            foreach (var item in cartItems)
            {
                item.ProductVariant.StockQuantity -= item.Quantity;
            }

            // Clear cart
            _context.CartItems.RemoveRange(cartItems);

            _context.SaveChanges();

            return Json(new { success = true, message = "تم إنشاء الطلب بنجاح.", orderId = order.OrderId });
        }
    }
}
