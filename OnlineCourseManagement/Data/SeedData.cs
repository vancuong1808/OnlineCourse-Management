using Microsoft.EntityFrameworkCore;
using OnlineCourseManagement.Models.Entities;
using OnlineCourseManagement.Enums;

namespace OnlineCourseManagement.Data;

public static class SeedData
{
    public static async Task InitializeAsync(this WebApplication app) 
    {
        using (var scoped = app.Services.CreateScope())
        {
            var serviceProvider = scoped.ServiceProvider;
            var dbContext = serviceProvider.GetRequiredService<MyDbContext>();

            await dbContext.Database.MigrateAsync();

            if (!dbContext.UserAccounts.Any(ua => ua.Role == RoleEnum.Admin))
            {
                var adminAccount = new UserAccount
                {
                    Username = "admin",
                    Email = "admin@gmail.com",
                    HashPassword = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Role = RoleEnum.Admin,
                    User = new User
                    {
                        FullName = "Admin",
                        PhoneNumber = "1234567890",
                        DateOfBirth = new DateTime(2005, 08, 18),
                    }
                };

                await dbContext.UserAccounts.AddAsync(adminAccount);
                await dbContext.SaveChangesAsync();
            }

        }
    }
}
