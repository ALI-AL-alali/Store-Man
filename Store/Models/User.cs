using System;
using System.Collections.Generic;
using System.Net;

namespace Store.Models.Auth
{
    public class User
    {
    public string UserId { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public string Role { get; set; } // "Customer" | "Admin"

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        // ==========================
        // علاقات الزبون
        // ==========================
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Address> Addresses { get; set; } = new List<Address>();

        // إذا أردنا إضافة سلة مؤقتة قبل الطلب
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
