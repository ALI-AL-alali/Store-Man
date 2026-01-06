using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace Store.Models
{
   public class ApplicationUser : IdentityUser
   {
      public string FullName { get; set; }
      public bool IsActive { get; set; } = true;
      public DateTime CreatedAt { get; set; } = DateTime.Now;

      // Relations
      public ICollection<Order> Orders { get; set; } = new List<Order>();
      public ICollection<Address> Addresses { get; set; } = new List<Address>();
      public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
   }
}
