using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store;
using Store.Models;
using System.Security.Claims;

namespace Store.Controllers
{
    [Authorize]
    public class CartController : BaseController
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cartItems = _context.CartItems
                .Include(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                        .ThenInclude(p => p.Images)
                .Include(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.Size)
                .Include(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.Color)
                .Where(ci => ci.UserId == userId)
                .ToList();

            return View(cartItems);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToCart(int productId, int sizeId, int colorId, int quantity = 1)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Find the product variant based on productId, sizeId, colorId
            var productVariant = _context.ProductVariants
                .FirstOrDefault(pv => pv.ProductId == productId && pv.SizeId == sizeId && pv.ColorId == colorId);

            if (productVariant == null)
            {
                return Json(new { success = false, message = "المتغير المنتج غير موجود." });
            }

            // Check stock availability
            if (quantity > productVariant.StockQuantity)
            {
                return Json(new { success = false, message = "الكمية المطلوبة غير متوفرة في المخزون." });
            }

            var cartItem = _context.CartItems
                .FirstOrDefault(ci => ci.UserId == userId && ci.ProductVariantId == productVariant.VariantId);

            if (cartItem != null)
            {
                // Check if new total exceeds stock
                if (cartItem.Quantity + quantity > productVariant.StockQuantity)
                {
                    return Json(new { success = false, message = "الكمية الإجمالية تتجاوز المخزون المتاح." });
                }
                cartItem.Quantity += quantity;
            }
            else
            {
                cartItem = new CartItem
                {
                    UserId = userId,
                    ProductVariantId = productVariant.VariantId,
                    Quantity = quantity
                };
                _context.CartItems.Add(cartItem);
            }

            _context.SaveChanges();

            return Json(new { success = true, message = "تم إضافة المنتج إلى السلة بنجاح." });
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int cartItemId, int quantity)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cartItem = _context.CartItems
                .FirstOrDefault(ci => ci.CartItemId == cartItemId && ci.UserId == userId);

            if (cartItem == null)
            {
                return Json(new { success = false, message = "المنتج غير موجود في السلة." });
            }

            if (quantity <= 0)
            {
                _context.CartItems.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = quantity;
            }

            _context.SaveChanges();

            return Json(new { success = true, message = "تم تحديث الكمية بنجاح." });
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int cartItemId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cartItem = _context.CartItems
                .FirstOrDefault(ci => ci.CartItemId == cartItemId && ci.UserId == userId);

            if (cartItem == null)
            {
                return Json(new { success = false, message = "المنتج غير موجود في السلة." });
            }

            _context.CartItems.Remove(cartItem);
            _context.SaveChanges();

            return Json(new { success = true, message = "تم حذف المنتج من السلة بنجاح." });
        }

        [HttpGet]
        public IActionResult GetCartItemCount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var count = _context.CartItems.Where(ci => ci.UserId == userId).Sum(ci => ci.Quantity);
            return Json(count);
        }
    }
}
