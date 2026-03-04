using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyApp.Domain.Entities;

namespace MyApp.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        await context.Database.MigrateAsync();

        // Seed roles
        string[] roles = ["Admin", "Manager", "User"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Seed admin user
        var adminEmail = "admin@myapp.com";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Seed categories
        if (!await context.Categories.IgnoreQueryFilters().AnyAsync())
        {
            var categories = new List<Category>
            {
                new() { Name = "Electronics", Description = "Electronic devices and accessories", CreatedAt = DateTime.UtcNow, CreatedBy = "system" },
                new() { Name = "Clothing", Description = "Apparel and fashion items", CreatedAt = DateTime.UtcNow, CreatedBy = "system" },
                new() { Name = "Books", Description = "Books and educational materials", CreatedAt = DateTime.UtcNow, CreatedBy = "system" },
                new() { Name = "Food & Beverage", Description = "Food and drink products", CreatedAt = DateTime.UtcNow, CreatedBy = "system" },
            };
            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }
    }
}
