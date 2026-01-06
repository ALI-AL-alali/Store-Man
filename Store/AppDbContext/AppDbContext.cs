using Microsoft.EntityFrameworkCore;
using Store.Models;
using Store.Models.Auth;
using Store.Models.Outfits;

namespace Store
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Product> Products { get; set; }

        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Size> Sizes { get; set; }
        public DbSet<Color> Colors { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<Outfit> Outfits { get; set; }
        public DbSet<OutfitItem> OutfitItems { get; set; }

        public DbSet<Address> Addresses { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Category self reference
            modelBuilder.Entity<Category>()
                .HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product relationships
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Brand)
                .WithMany(b => b.Products)
                .HasForeignKey(p => p.BrandId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductVariant>()
                .HasOne(v => v.Product)
                .WithMany(p => p.Variants)
                .HasForeignKey(v => v.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductVariant>()
                .HasOne(v => v.Size)
                .WithMany(s => s.ProductVariants)
                .HasForeignKey(v => v.SizeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductVariant>()
                .HasOne(v => v.Color)
                .WithMany(c => c.ProductVariants)
                .HasForeignKey(v => v.ColorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductImage>()
                .HasOne(i => i.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.ProductVariant)
                .WithMany()
                .HasForeignKey(oi => oi.VariantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OutfitItem>()
                .HasOne(oi => oi.Outfit)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OutfitId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OutfitItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Address>()
                .HasOne(a => a.User)
                .WithMany(u => u.Addresses)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(c => c.User)
                .WithMany(u => u.CartItems)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(c => c.ProductVariant)
                .WithMany()
                .HasForeignKey(c => c.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed Data
            modelBuilder.Entity<Size>().HasData(
                new Size { SizeId = 1, Name = "S" },
                new Size { SizeId = 2, Name = "M" },
                new Size { SizeId = 3, Name = "L" },
                new Size { SizeId = 4, Name = "XL" },
                new Size { SizeId = 5, Name = "XXL" }
            );

            modelBuilder.Entity<Color>().HasData(
                new Color { ColorId = 1, Name = "أسود", HexCode = "#000000" },
                new Color { ColorId = 2, Name = "أبيض", HexCode = "#FFFFFF" },
                new Color { ColorId = 3, Name = "أزرق", HexCode = "#0000FF" },
                new Color { ColorId = 4, Name = "أحمر", HexCode = "#FF0000" },
                new Color { ColorId = 5, Name = "رمادي", HexCode = "#808080" }
            );

            modelBuilder.Entity<Brand>().HasData(
                new Brand { BrandId = 1, Name = "Zara", LogoImage = "", IsActive = true },
                new Brand { BrandId = 2, Name = "H&M", LogoImage = "", IsActive = true },
                new Brand { BrandId = 3, Name = "Nike", LogoImage = "", IsActive = true }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "قمصان" },
                new Category { CategoryId = 2, Name = "بناطيل" },
                new Category { CategoryId = 3, Name = "معاطف" },
                new Category { CategoryId = 4, Name = "أحذية" },
                new Category { CategoryId = 5, Name = "إكسسوارات" },
                new Category { CategoryId = 6, Name = "ملابس رياضية" },
                new Category { CategoryId = 7, Name = "بدلات" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Name = "قميص أبيض كلاسيكي", Description = "قميص أبيض من قطن عالي الجودة", Price = 150.00m, CategoryId = 1, BrandId = 1, Gender = "رجالي", Season = "كل الفصول", IsActive = true, CreatedAt = DateTime.Now },
                new Product { ProductId = 2, Name = "بنطال جينز أزرق", Description = "بنطال جينز مريح للاستخدام اليومي", Price = 200.00m, CategoryId = 2, BrandId = 2, Gender = "رجالي", Season = "كل الفصول", IsActive = true, CreatedAt = DateTime.Now },
                new Product { ProductId = 3, Name = "معطف شتوي أسود", Description = "معطف دافئ لفصل الشتاء", Price = 350.00m, CategoryId = 3, BrandId = 1, Gender = "رجالي", Season = "شتوي", IsActive = true, CreatedAt = DateTime.Now },
                new Product { ProductId = 4, Name = "حذاء رياضي Nike", Description = "حذاء رياضي مريح للجري", Price = 250.00m, CategoryId = 4, BrandId = 3, Gender = "رجالي", Season = "كل الفصول", IsActive = true, CreatedAt = DateTime.Now },
                new Product { ProductId = 5, Name = "ساعة يد ذكية", Description = "ساعة ذكية مع ميزات اللياقة البدنية", Price = 300.00m, CategoryId = 5, BrandId = 3, Gender = "رجالي", Season = "كل الفصول", IsActive = true, CreatedAt = DateTime.Now },
                new Product { ProductId = 6, Name = "بدلة رسمية رمادية", Description = "بدلة رسمية للمناسبات", Price = 500.00m, CategoryId = 7, BrandId = 1, Gender = "رجالي", Season = "كل الفصول", IsActive = true, CreatedAt = DateTime.Now },
                new Product { ProductId = 7, Name = "قميص أزرق عصري", Description = "قميص أزرق بتصميم عصري", Price = 180.00m, CategoryId = 1, BrandId = 2, Gender = "رجالي", Season = "كل الفصول", IsActive = true, CreatedAt = DateTime.Now },
                new Product { ProductId = 8, Name = "بنطال رسمي أسود", Description = "بنطال رسمي للمناسبات الرسمية", Price = 220.00m, CategoryId = 2, BrandId = 1, Gender = "رجالي", Season = "كل الفصول", IsActive = true, CreatedAt = DateTime.Now },
                new Product { ProductId = 9, Name = "جاكيت جلدي", Description = "جاكيت جلدي أنيق", Price = 400.00m, CategoryId = 3, BrandId = 3, Gender = "رجالي", Season = "خريفي", IsActive = true, CreatedAt = DateTime.Now },
                new Product { ProductId = 10, Name = "حذاء رسمي أسود", Description = "حذاء رسمي للرجال", Price = 280.00m, CategoryId = 4, BrandId = 1, Gender = "رجالي", Season = "كل الفصول", IsActive = true, CreatedAt = DateTime.Now }
            );

            modelBuilder.Entity<ProductVariant>().HasData(
                new ProductVariant { VariantId = 1, ProductId = 1, SizeId = 1, ColorId = 2, StockQuantity = 50 },
                new ProductVariant { VariantId = 2, ProductId = 1, SizeId = 2, ColorId = 2, StockQuantity = 45 },
                new ProductVariant { VariantId = 3, ProductId = 1, SizeId = 3, ColorId = 2, StockQuantity = 40 },
                new ProductVariant { VariantId = 4, ProductId = 2, SizeId = 2, ColorId = 3, StockQuantity = 30 },
                new ProductVariant { VariantId = 5, ProductId = 2, SizeId = 3, ColorId = 3, StockQuantity = 25 },
                new ProductVariant { VariantId = 6, ProductId = 2, SizeId = 4, ColorId = 3, StockQuantity = 20 },
                new ProductVariant { VariantId = 7, ProductId = 3, SizeId = 3, ColorId = 1, StockQuantity = 15 },
                new ProductVariant { VariantId = 8, ProductId = 3, SizeId = 4, ColorId = 1, StockQuantity = 10 },
                new ProductVariant { VariantId = 9, ProductId = 4, SizeId = 2, ColorId = 1, StockQuantity = 35 },
                new ProductVariant { VariantId = 10, ProductId = 4, SizeId = 3, ColorId = 1, StockQuantity = 30 },
                new ProductVariant { VariantId = 11, ProductId = 5, SizeId = 1, ColorId = 1, StockQuantity = 20 },
                new ProductVariant { VariantId = 12, ProductId = 6, SizeId = 3, ColorId = 5, StockQuantity = 5 },
                new ProductVariant { VariantId = 13, ProductId = 7, SizeId = 1, ColorId = 3, StockQuantity = 40 },
                new ProductVariant { VariantId = 14, ProductId = 7, SizeId = 2, ColorId = 3, StockQuantity = 35 },
                new ProductVariant { VariantId = 15, ProductId = 8, SizeId = 2, ColorId = 1, StockQuantity = 25 },
                new ProductVariant { VariantId = 16, ProductId = 8, SizeId = 3, ColorId = 1, StockQuantity = 20 },
                new ProductVariant { VariantId = 17, ProductId = 9, SizeId = 3, ColorId = 1, StockQuantity = 12 },
                new ProductVariant { VariantId = 18, ProductId = 10, SizeId = 2, ColorId = 1, StockQuantity = 18 }
            );

            modelBuilder.Entity<ProductImage>().HasData(
                new ProductImage { ImageId = 1, ProductId = 1, ImageUrl = "/images/products/product1.jpg", IsMain = true, ImageType = "jpg" },
                new ProductImage { ImageId = 2, ProductId = 2, ImageUrl = "/images/products/product2.jpg", IsMain = true, ImageType = "jpg" },
                new ProductImage { ImageId = 3, ProductId = 3, ImageUrl = "/images/products/product3.jpg", IsMain = true, ImageType = "jpg" },
                new ProductImage { ImageId = 4, ProductId = 4, ImageUrl = "/images/products/product1.jpg", IsMain = true, ImageType = "jpg" },
                new ProductImage { ImageId = 5, ProductId = 5, ImageUrl = "/images/products/product2.jpg", IsMain = true, ImageType = "jpg" },
                new ProductImage { ImageId = 6, ProductId = 6, ImageUrl = "/images/products/product3.jpg", IsMain = true, ImageType = "jpg" },
                new ProductImage { ImageId = 7, ProductId = 7, ImageUrl = "/images/products/product1.jpg", IsMain = true, ImageType = "jpg" },
                new ProductImage { ImageId = 8, ProductId = 8, ImageUrl = "/images/products/product2.jpg", IsMain = true, ImageType = "jpg" },
                new ProductImage { ImageId = 9, ProductId = 9, ImageUrl = "/images/products/product3.jpg", IsMain = true, ImageType = "jpg" },
                new ProductImage { ImageId = 10, ProductId = 10, ImageUrl = "/images/products/product1.jpg", IsMain = true, ImageType = "jpg" }
            );

            modelBuilder.Entity<Outfit>().HasData(
                new Outfit { OutfitId = 1, Name = "زي رسمي كامل", Description = "زي رسمي يتكون من قميص أبيض، بنطال أسود، وحذاء رسمي" },
                new Outfit { OutfitId = 2, Name = "زي رياضي", Description = "زي رياضي مريح للتمارين اليومية" },
                new Outfit { OutfitId = 3, Name = "زي شتوي دافئ", Description = "زي شتوي يتكون من معطف وجاكيت جلدي" }
            );

            modelBuilder.Entity<OutfitItem>().HasData(
                new OutfitItem { OutfitItemId = 1, OutfitId = 1, ProductId = 1 },
                new OutfitItem { OutfitItemId = 2, OutfitId = 1, ProductId = 8 },
                new OutfitItem { OutfitItemId = 3, OutfitId = 1, ProductId = 10 },
                new OutfitItem { OutfitItemId = 4, OutfitId = 2, ProductId = 4 },
                new OutfitItem { OutfitItemId = 5, OutfitId = 2, ProductId = 5 },
                new OutfitItem { OutfitItemId = 6, OutfitId = 3, ProductId = 3 },
                new OutfitItem { OutfitItemId = 7, OutfitId = 3, ProductId = 9 }
            );
        }
    }
}
