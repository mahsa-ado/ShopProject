using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShopProject.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopProject.Infrastructure.Persistence.Seeds
{
    public class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ProjectDbContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
            await context.Database.MigrateAsync();
            if(!await context.Users.AnyAsync(o=>o.Role==Role.Admin))
            {
                var admin = new User()
                {
                    Name = "admin",
                    Email = "admin@gmail.com",
                    Role = Role.Admin,
                };
                admin.Password = passwordHasher.HashPassword(admin, "admin123456"); context.Users.Add(admin);
                await context.SaveChangesAsync();
            }
        }

    }
}
