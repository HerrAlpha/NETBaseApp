using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using mindra.Models;

namespace mindra.Data
{
    public static class DatabaseSeeder
    {
        public static void SeedData(ApplicationDbContext context)
        {
            // Apply migrations automatically
            context.Database.Migrate();

            // Check if data already exists
            if (!context.Users.Any())
            {
                // context.Users.AddRange(new[]
                // {
                //     // new UserModel { IdUser = Guid.NewGuid(), Name = "Alice", Email = "alice@example.com" },
                //     // new UserModel { IdUser = Guid.NewGuid(), Name = "Bob", Email = "bob@example.com" },
                //     // new UserModel { IdUser = Guid.NewGuid(), Name = "Charlie", Email = "charlie@example.com" }
                // });
                context.Users.AddRange(
                    new User
                    {
                        IdUser = Guid.NewGuid(),
                        Name = "martin",
                        Email = "martindubreuil13@gmail.com",
                        Password = HashingPassword("123456"), // consider hashing in production
                        Address = "martinmartin",
                        PhoneNumber = "3721939128973",
                        Role = "mindra",
                        Status = "active",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        IdUser = Guid.NewGuid(),
                        Name = "satu",
                        Email = "satu@gmail.com",
                        Password = HashingPassword("123456"), // consider hashing in production
                        Address = "satusatu",
                        PhoneNumber = "12319273981",
                        Role = "user",
                        Status = "active",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                );

                context.SaveChanges();
            }
        }
        private static string HashingPassword(string inputPassword)
        {
            using var sha256 = SHA256.Create();
            var hashedInput = Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(inputPassword)));
            return hashedInput;
        }
    }
}