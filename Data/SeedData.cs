using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
        if (await userManager.FindByEmailAsync(email) == null)
        {
            var admin = new AppUser
            {
                FirstName = "John",
                LastName = "Admin",
                UserName = email,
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

        const string patronEmail = "patron@example.edu";
        var patron = await userManager.FindByEmailAsync(patronEmail);
        if (patron == null)
        {
            patron = new AppUser
            {
                FirstName = "John",
                LastName = "Reading",
                UserName = patronEmail,
                Email = patronEmail,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(patron, "Passw0rd!");
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(string.Join("; ",
                result.Errors.Select(e => e.Description)));
            }
        }

        if (!await db.Loans.AnyAsync())
        {
            var book = new Book
            {
                Isbn = "9780141439518",
                Title = "Pride and Prejudice",
                ReleaseDate = new DateTime(1813, 1, 28),
                Section = "Fiction",
                Shelf = "A3",
                Condition = BookCondition.Good
            };
            db.Books.Add(book);
            db.Loans.Add(new Loan
            {
                Book = book,
                UserId = patron.Id,
                CheckedOutAt = DateTime.UtcNow.AddDays(-30),
                DueDate = DateTime.UtcNow.AddDays(-16)

            });
            await db.SaveChangesAsync();
        }
    }
}