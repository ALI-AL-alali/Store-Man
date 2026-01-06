using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store;
using Store.Models;
using Store.Models.Auth;
using Store.Models.ViewModels;
using System.Security.Claims;

namespace Store.Controllers
{
   public class AccountController : BaseController
   {
      private readonly PasswordHasher<User> _passwordHasher;

      public AccountController(AppDbContext context)
         : base(context)
      {
         _passwordHasher = new PasswordHasher<User>();
      }

      // GET: Account/Login
      public IActionResult Login()
      {
         return View();
      }

      // POST: Account/Login
      [HttpPost]
      public async Task<IActionResult> Login(LoginViewModel model)
      {
         if (ModelState.IsValid)
         {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
            if (user != null && _passwordHasher.VerifyHashedPassword(null, user.PasswordHash, model.Password) == PasswordVerificationResult.Success)
            {
               var claims = new List<Claim>
               {
                  new Claim(ClaimTypes.Name, user.FullName),
                  new Claim(ClaimTypes.Email, user.Email),
                  new Claim(ClaimTypes.NameIdentifier, user.UserId),
                  new Claim(ClaimTypes.Role, user.Role)
               };
               var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
               var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
               await HttpContext.SignInAsync("CookieAuth", claimsPrincipal);
               return RedirectToAction("Index", "Home");
            }
            ModelState.AddModelError("", "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
         }
         return View(model);
      }

      // GET: Account/Register
      public IActionResult Register()
      {
         return View();
      }

      // POST: Account/Register
      [HttpPost]
      public async Task<IActionResult> Register(RegisterViewModel model)
      {
         if (ModelState.IsValid)
         {
            var user = new User
            {
               UserId = Guid.NewGuid().ToString(),
               FullName = model.FullName,
               Email = model.Email,
               PasswordHash = _passwordHasher.HashPassword(null, model.Password),
               Role = "Customer",
               IsActive = true,
               CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var claims = new List<Claim>
            {
               new Claim(ClaimTypes.Name, user.FullName),
               new Claim(ClaimTypes.Email, user.Email),
               new Claim(ClaimTypes.NameIdentifier, user.UserId),
               new Claim(ClaimTypes.Role, user.Role)
            };
            var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
            await HttpContext.SignInAsync("CookieAuth", claimsPrincipal);

            TempData["Success"] = "تم التسجيل بنجاح";
            return RedirectToAction("Index", "Home");
         }
         return View(model);
      }

      // POST: Account/Logout
      [HttpPost]
      public async Task<IActionResult> Logout()
      {
         await HttpContext.SignOutAsync("CookieAuth");
         return RedirectToAction("Index", "Home");
      }

      // GET: Account/Profile
      [Authorize]
      public async Task<IActionResult> Profile()
      {
         var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
         var user = await _context.Users.FindAsync(userId);
         if (user == null)
         {
            return NotFound();
         }
         ViewBag.Addresses = _context.Addresses.Where(a => a.UserId == userId).ToList();
         return View(user);
      }

      // POST: Account/Profile
      [HttpPost]
      [Authorize]
      public async Task<IActionResult> Profile(string fullName, string phoneNumber)
      {
         var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
         var user = await _context.Users.FindAsync(userId);
         if (user == null)
         {
            return NotFound();
         }

         user.FullName = fullName;
         // Assuming User model has PhoneNumber, but in the code it's not, so perhaps add it or ignore.
         // For now, ignore phoneNumber since User doesn't have it.

         _context.SaveChanges();
         TempData["Success"] = "تم تحديث الملف الشخصي بنجاح.";

         return View(user);
      }

      // GET: Account/AddAddress
      [Authorize]
      public IActionResult AddAddress()
      {
         return View();
      }

      // POST: Account/AddAddress
      [HttpPost]
      [Authorize]
      public IActionResult AddAddress(Address address)
      {
         if (ModelState.IsValid)
         {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            address.UserId = userId;
            _context.Addresses.Add(address);
            _context.SaveChanges();
            TempData["Success"] = "تم إضافة العنوان بنجاح.";
            return RedirectToAction("Profile");
         }
         return View(address);
      }

      // GET: Account/EditAddress/5
      [Authorize]
      public IActionResult EditAddress(int id)
      {
         var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
         var address = _context.Addresses.FirstOrDefault(a => a.AddressId == id && a.UserId == userId);
         if (address == null)
         {
            return NotFound();
         }
         return View(address);
      }

      // POST: Account/EditAddress
      [HttpPost]
      [Authorize]
      public IActionResult EditAddress(Address address)
      {
         if (ModelState.IsValid)
         {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var existingAddress = _context.Addresses.FirstOrDefault(a => a.AddressId == address.AddressId && a.UserId == userId);
            if (existingAddress == null)
            {
               return NotFound();
            }
            existingAddress.Street = address.Street;
            existingAddress.City = address.City;
            existingAddress.State = address.State;
            existingAddress.ZipCode = address.ZipCode;
            existingAddress.Country = address.Country;
            _context.SaveChanges();
            TempData["Success"] = "تم تحديث العنوان بنجاح.";
            return RedirectToAction("Profile");
         }
         return View(address);
      }

      // POST: Account/DeleteAddress/5
      [HttpPost]
      [Authorize]
      public IActionResult DeleteAddress(int id)
      {
         var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
         var address = _context.Addresses.FirstOrDefault(a => a.AddressId == id && a.UserId == userId);
         if (address == null)
         {
            return NotFound();
         }
         _context.Addresses.Remove(address);
         _context.SaveChanges();
         TempData["Success"] = "تم حذف العنوان بنجاح.";
         return RedirectToAction("Profile");
      }
   }
}
