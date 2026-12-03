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

        foreach (var role in new[] { "Admin", "Employee" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await CreateUserAsync(userManager, "admin@example.edu", "John", "Admin", "Admin", "Employee");
        await CreateUserAsync(userManager, "employee@example.edu", "Jane", "Clerk", "Employee");
        await CreateUserAsync(userManager, "patron@example.edu", "John", "Reading");
        await CreateUserAsync(userManager, "alice@example.edu", "Alice", "Walker");
        await CreateUserAsync(userManager, "bob@example.edu", "Bob", "Turner");

        if (!await db.Books.AnyAsync())
        {
            var austen = new Author { FirstName = "Jane", LastName = "Austen" };
            var tolkien = new Author { FirstName = "J. R. R.", LastName = "Tolkien" };
            var herbert = new Author { FirstName = "Frank", LastName = "Herbert" };
            var pratchett = new Author { FirstName = "Terry", LastName = "Pratchett" };
            var gaiman = new Author { FirstName = "Neil", LastName = "Gaiman" };
            db.Authors.AddRange(austen, tolkien, herbert, pratchett, gaiman);

            var classic = new Genre { Name = "Classic" };
            var romance = new Genre { Name = "Romance" };
            var fantasy = new Genre { Name = "Fantasy" };
            var sciFi = new Genre { Name = "Science Fiction" };
            var humor = new Genre { Name = "Humor" };
            db.Genres.AddRange(classic, romance, fantasy, sciFi, humor);

            var pride = new Book { Isbn = "9780141439518", Title = "Pride and Prejudice", ReleaseDate = new DateTime(1813, 1, 28), Section = "Fiction", Shelf = "A3", Condition = BookCondition.Good };
            var emma = new Book { Isbn = "9780141439587", Title = "Emma", ReleaseDate = new DateTime(1815, 12, 23), Section = "Fiction", Shelf = "A3", Condition = BookCondition.Poor };
            var hobbit = new Book { Isbn = "9780547928227", Title = "The Hobbit", ReleaseDate = new DateTime(1937, 9, 21), Section = "Fiction", Shelf = "B1", Condition = BookCondition.Average };
            var fellowship = new Book { Isbn = "9780547928210", Title = "The Fellowship of the Ring", ReleaseDate = new DateTime(1954, 7, 29), Section = "Fiction", Shelf = "B1", Condition = BookCondition.Good };
            var dune = new Book { Isbn = "9780441172719", Title = "Dune", ReleaseDate = new DateTime(1965, 8, 1), Section = "Fiction", Shelf = "C2", Condition = BookCondition.Pristine };
            var goodOmens = new Book { Isbn = "9780060853983", Title = "Good Omens", ReleaseDate = new DateTime(1990, 5, 1), Section = "Fiction", Shelf = "B4", Condition = BookCondition.Good };
            db.Books.AddRange(pride, emma, hobbit, fellowship, dune, goodOmens);

            db.BookAuthors.AddRange(
                new BookAuthor { Book = pride, Author = austen },
                new BookAuthor { Book = emma, Author = austen },
                new BookAuthor { Book = hobbit, Author = tolkien },
                new BookAuthor { Book = fellowship, Author = tolkien },
                new BookAuthor { Book = dune, Author = herbert },
                new BookAuthor { Book = goodOmens, Author = pratchett },
                new BookAuthor { Book = goodOmens, Author = gaiman });

            db.BookGenres.AddRange(
                new BookGenre { Book = pride, Genre = classic },
                new BookGenre { Book = pride, Genre = romance },
                new BookGenre { Book = emma, Genre = classic },
                new BookGenre { Book = emma, Genre = romance },
                new BookGenre { Book = hobbit, Genre = fantasy },
                new BookGenre { Book = hobbit, Genre = classic },
                new BookGenre { Book = fellowship, Genre = fantasy },
                new BookGenre { Book = dune, Genre = sciFi },
                new BookGenre { Book = goodOmens, Genre = fantasy },
                new BookGenre { Book = goodOmens, Genre = humor });
            await db.SaveChangesAsync();
        }

        if (!await db.Loans.AnyAsync())
        {
            var patron = await userManager.FindByEmailAsync("patron@example.edu");
            var alice = await userManager.FindByEmailAsync("alice@example.edu");
            var bob = await userManager.FindByEmailAsync("bob@example.edu");
            var pride = await db.Books.FirstAsync(b => b.Isbn == "9780141439518");
            var hobbit = await db.Books.FirstAsync(b => b.Isbn == "9780547928227");
            var dune = await db.Books.FirstAsync(b => b.Isbn == "9780441172719");
            var goodOmens = await db.Books.FirstAsync(b => b.Isbn == "9780060853983");

            db.Loans.AddRange(
                // Overdue
                new Loan { Book = pride, UserId = patron!.Id, CheckedOutAt = DateTime.UtcNow.AddDays(-30), DueDate = DateTime.UtcNow.AddDays(-16) },
                // Checked out, not yet due
                new Loan { Book = hobbit, UserId = alice!.Id, CheckedOutAt = DateTime.UtcNow.AddDays(-3), DueDate = DateTime.UtcNow.AddDays(11) },
                // Returned
                new Loan { Book = dune, UserId = bob!.Id, CheckedOutAt = DateTime.UtcNow.AddDays(-20), DueDate = DateTime.UtcNow.AddDays(-6), ReturnedAt = DateTime.UtcNow.AddDays(-8) },
                new Loan { Book = goodOmens, UserId = alice.Id, CheckedOutAt = DateTime.UtcNow.AddDays(-45), DueDate = DateTime.UtcNow.AddDays(-31), ReturnedAt = DateTime.UtcNow.AddDays(-33) });
            await db.SaveChangesAsync();
        }
    }

    private static async Task CreateUserAsync(UserManager<AppUser> userManager,
        string email, string firstName, string lastName, params string[] roles)
    {
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            return;
        }

        var user = new AppUser
        {
            FirstName = firstName,
            LastName = lastName,
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(user, "Passw0rd!");
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        if (roles.Length > 0)
        {
            await userManager.AddToRolesAsync(user, roles);
        }
    }
}
