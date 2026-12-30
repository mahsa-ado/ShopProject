using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShopProject.Domain.Entities.Users;
using ShopProject.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopProject.Infrastructure.Persistence.Seeds
{
    public static class DataSeeder
    {
        public static async Task SeedAdminAsync(ProjectDbContext context,IPasswordHasher<User> passwordHasher)
        {
            var hasAdmin = await context.Users.AnyAsync(u => u.Role == Role.Admin);
            if (hasAdmin)
                return;

            var admin = new User
            {
                Name = "admin",
                Email = "admin@gmail.com",
                Role = Role.Admin
            };

            admin.Password = passwordHasher.HashPassword(admin, "admin123456");

            await context.Users.AddAsync(admin);
            await context.SaveChangesAsync();
        }

    }
}

