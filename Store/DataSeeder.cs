using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Store.Models;
using Store.Models.Auth;

namespace Store
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var passwordHasher = new PasswordHasher<User>();

            // Ensure database is created
            await context.Database.MigrateAsync();

            // Seed Admin User
            var adminEmail = "admin@store.com";
            var adminUser = await context.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);
            if (adminUser == null)
            {
                adminUser = new User
                {
                    UserId = Guid.NewGuid().ToString(),
                    Email = adminEmail,
                    FullName = "النظام مدير",
                    PasswordHash = passwordHasher.HashPassword(null, "Admin123!"),
                    Role = "Admin",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.Add(adminUser);
                await context.SaveChangesAsync();
            }
        }
    }
}
