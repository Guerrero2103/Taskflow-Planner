using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Taskflow.Data;
using Taskflow.Models;

namespace Taskflow_Web;

/// <summary>
/// Database aanmaken (development) + uitgebreide seed: Identity-rollen, optioneel admin, domeindata.
/// </summary>
public static class DbInitializer
{
    public static async Task EnsureSeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.EnsureCreatedAsync();

        foreach (var roleName in new[] { TaskflowRoles.Administrator, TaskflowRoles.Medewerker, TaskflowRoles.Geregistreerd })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
                await roleManager.CreateAsync(new IdentityRole(roleName));
        }

        var adminEmail = configuration["Seed:AdminEmail"] ?? "admin@taskflow.local";
        var adminPassword = configuration["Seed:AdminPassword"];
        if (!string.IsNullOrWhiteSpace(adminPassword))
        {
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    DisplayName = "Administrator",
                    PreferredLanguage = "nl"
                };
                var create = await userManager.CreateAsync(admin, adminPassword);
                if (create.Succeeded)
                    await userManager.AddToRoleAsync(admin, TaskflowRoles.Administrator);
            }
        }

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Name = "Werk", Description = "Taken op het werk" },
                new Category { Name = "Privé", Description = "Persoonlijke taken" });
        }

        if (!await db.Priorities.AnyAsync())
        {
            db.Priorities.AddRange(
                new Priority { Name = "Laag", Level = 1 },
                new Priority { Name = "Normaal", Level = 2 },
                new Priority { Name = "Hoog", Level = 3 });
        }

        if (!await db.UserProfiles.AnyAsync())
        {
            db.UserProfiles.Add(new UserProfile
            {
                DisplayName = "Standaard profiel",
                Email = null
            });
        }

        await db.SaveChangesAsync();
    }
}
