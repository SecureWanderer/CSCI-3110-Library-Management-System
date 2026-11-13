using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace CSCI_3110_Library_Management_System.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }
        if (!await roleManager.RoleExistsAsync("Employee"))
        {
            await roleManager.CreateAsync(new IdentityRole("Employee"));
        }


        const string email = "admin@example.edu";
        if (await userManager.FindByEmailAsync(email) is null)
        {
            var admin = new AppUser
            {
                FirstName = "John",
                LastName = "Admin",
                UserName = "Admin",
                Email = email,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, "Passw0rd!");
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(string.Join("; ",
                result.Errors.Select(e => e.Description)));
            }
            await userManager.AddToRolesAsync(admin, ["Admin", "Employee"]);
        }
    }
}