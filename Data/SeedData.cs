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

        // Demo accounts: one admin, two employees, and six patrons.
        await CreateUserAsync(userManager, "admin@example.edu", "John", "Admin", "Admin", "Employee");
        await CreateUserAsync(userManager, "employee@example.edu", "Jane", "Clerk", "Employee");
        await CreateUserAsync(userManager, "marcus@example.edu", "Marcus", "Hill", "Employee");
        await CreateUserAsync(userManager, "patron@example.edu", "John", "Reading");
        await CreateUserAsync(userManager, "alice@example.edu", "Alice", "Walker");
        await CreateUserAsync(userManager, "bob@example.edu", "Bob", "Turner");
        await CreateUserAsync(userManager, "carmen@example.edu", "Carmen", "Diaz");
        await CreateUserAsync(userManager, "devon@example.edu", "Devon", "Price");
        await CreateUserAsync(userManager, "priya@example.edu", "Priya", "Shah");

        if (!await db.Books.AnyAsync())
        {
            var austen = new Author { FirstName = "Jane", LastName = "Austen" };
            var tolkien = new Author { FirstName = "J. R. R.", LastName = "Tolkien" };
            var herbert = new Author { FirstName = "Frank", LastName = "Herbert" };
            var pratchett = new Author { FirstName = "Terry", LastName = "Pratchett" };
            var gaiman = new Author { FirstName = "Neil", LastName = "Gaiman" };
            var orwell = new Author { FirstName = "George", LastName = "Orwell" };
            var lee = new Author { FirstName = "Harper", LastName = "Lee" };
            var fitzgerald = new Author { FirstName = "F. Scott", LastName = "Fitzgerald" };
            var shelley = new Author { FirstName = "Mary", LastName = "Shelley" };
            var stoker = new Author { FirstName = "Bram", LastName = "Stoker" };
            var asimov = new Author { FirstName = "Isaac", LastName = "Asimov" };
            var leGuin = new Author { FirstName = "Ursula K.", LastName = "Le Guin" };
            var christie = new Author { FirstName = "Agatha", LastName = "Christie" };
            var doyle = new Author { FirstName = "Arthur Conan", LastName = "Doyle" };
            var king = new Author { FirstName = "Stephen", LastName = "King" };
            var weir = new Author { FirstName = "Andy", LastName = "Weir" };
            var hawking = new Author { FirstName = "Stephen", LastName = "Hawking" };
            var harari = new Author { FirstName = "Yuval Noah", LastName = "Harari" };
            var frank = new Author { FirstName = "Anne", LastName = "Frank" };
            db.Authors.AddRange(austen, tolkien, herbert, pratchett, gaiman, orwell, lee, fitzgerald, shelley,
                stoker, asimov, leGuin, christie, doyle, king, weir, hawking, harari, frank);

            var classic = new Genre { Name = "Classic" };
            var romance = new Genre { Name = "Romance" };
            var fantasy = new Genre { Name = "Fantasy" };
            var sciFi = new Genre { Name = "Science Fiction" };
            var humor = new Genre { Name = "Humor" };
            var mystery = new Genre { Name = "Mystery" };
            var horror = new Genre { Name = "Horror" };
            var dystopian = new Genre { Name = "Dystopian" };
            var history = new Genre { Name = "History" };
            var science = new Genre { Name = "Science" };
            var biography = new Genre { Name = "Biography" };
            db.Genres.AddRange(classic, romance, fantasy, sciFi, humor, mystery, horror, dystopian, history, science, biography);

            var pride = new Book { Isbn = "9780141439518", Title = "Pride and Prejudice", ReleaseDate = new DateTime(1813, 1, 28), Section = "Fiction", Shelf = "A3", Condition = BookCondition.Good };
            var emma = new Book { Isbn = "9780141439587", Title = "Emma", ReleaseDate = new DateTime(1815, 12, 23), Section = "Fiction", Shelf = "A3", Condition = BookCondition.Poor };
            var sense = new Book { Isbn = "9780141439662", Title = "Sense and Sensibility", ReleaseDate = new DateTime(1811, 10, 30), Section = "Fiction", Shelf = "A3", Condition = BookCondition.Average };
            var hobbit = new Book { Isbn = "9780547928227", Title = "The Hobbit", ReleaseDate = new DateTime(1937, 9, 21), Section = "Fiction", Shelf = "B1", Condition = BookCondition.Average };
            var fellowship = new Book { Isbn = "9780547928210", Title = "The Fellowship of the Ring", ReleaseDate = new DateTime(1954, 7, 29), Section = "Fiction", Shelf = "B1", Condition = BookCondition.Good };
            var twoTowers = new Book { Isbn = "9780547928203", Title = "The Two Towers", ReleaseDate = new DateTime(1954, 11, 11), Section = "Fiction", Shelf = "B1", Condition = BookCondition.Good };
            var returnKing = new Book { Isbn = "9780547928197", Title = "The Return of the King", ReleaseDate = new DateTime(1955, 10, 20), Section = "Fiction", Shelf = "B1", Condition = BookCondition.Bad };
            var earthsea = new Book { Isbn = "9780547773742", Title = "A Wizard of Earthsea", ReleaseDate = new DateTime(1968, 11, 1), Section = "Fiction", Shelf = "B2", Condition = BookCondition.Good };
            var goodOmens = new Book { Isbn = "9780060853983", Title = "Good Omens", ReleaseDate = new DateTime(1990, 5, 1), Section = "Fiction", Shelf = "B4", Condition = BookCondition.Good };
            var guards = new Book { Isbn = "9780062225757", Title = "Guards! Guards!", ReleaseDate = new DateTime(1989, 11, 1), Section = "Fiction", Shelf = "B4", Condition = BookCondition.Average };
            var americanGods = new Book { Isbn = "9780062572233", Title = "American Gods", ReleaseDate = new DateTime(2001, 6, 19), Section = "Fiction", Shelf = "B4", Condition = BookCondition.Pristine };
            var dune = new Book { Isbn = "9780441172719", Title = "Dune", ReleaseDate = new DateTime(1965, 8, 1), Section = "Fiction", Shelf = "C2", Condition = BookCondition.Pristine };
            var duneMessiah = new Book { Isbn = "9780593098233", Title = "Dune Messiah", ReleaseDate = new DateTime(1969, 10, 15), Section = "Fiction", Shelf = "C2", Condition = BookCondition.Good };
            var foundation = new Book { Isbn = "9780553293357", Title = "Foundation", ReleaseDate = new DateTime(1951, 6, 1), Section = "Fiction", Shelf = "C1", Condition = BookCondition.Average };
            var iRobot = new Book { Isbn = "9780553382563", Title = "I, Robot", ReleaseDate = new DateTime(1950, 12, 2), Section = "Fiction", Shelf = "C1", Condition = BookCondition.Poor };
            var leftHand = new Book { Isbn = "9780441478125", Title = "The Left Hand of Darkness", ReleaseDate = new DateTime(1969, 3, 1), Section = "Fiction", Shelf = "C3", Condition = BookCondition.Good };
            var martian = new Book { Isbn = "9780553418026", Title = "The Martian", ReleaseDate = new DateTime(2014, 2, 11), Section = "Fiction", Shelf = "C4", Condition = BookCondition.Good };
            var hailMary = new Book { Isbn = "9780593135204", Title = "Project Hail Mary", ReleaseDate = new DateTime(2021, 5, 4), Section = "Fiction", Shelf = "C4", Condition = BookCondition.Pristine };
            var nineteen84 = new Book { Isbn = "9780451524935", Title = "1984", ReleaseDate = new DateTime(1949, 6, 8), Section = "Fiction", Shelf = "A5", Condition = BookCondition.Average };
            var animalFarm = new Book { Isbn = "9780451526342", Title = "Animal Farm", ReleaseDate = new DateTime(1945, 8, 17), Section = "Fiction", Shelf = "A5", Condition = BookCondition.Good };
            var mockingbird = new Book { Isbn = "9780061120084", Title = "To Kill a Mockingbird", ReleaseDate = new DateTime(1960, 7, 11), Section = "Fiction", Shelf = "A4", Condition = BookCondition.Good };
            var gatsby = new Book { Isbn = "9780743273565", Title = "The Great Gatsby", ReleaseDate = new DateTime(1925, 4, 10), Section = "Fiction", Shelf = "A2", Condition = BookCondition.Average };
            var frankenstein = new Book { Isbn = "9780486282114", Title = "Frankenstein", ReleaseDate = new DateTime(1818, 1, 1), Section = "Fiction", Shelf = "D1", Condition = BookCondition.Poor };
            var dracula = new Book { Isbn = "9780486411095", Title = "Dracula", ReleaseDate = new DateTime(1897, 5, 26), Section = "Fiction", Shelf = "D1", Condition = BookCondition.Average };
            var shining = new Book { Isbn = "9780307743657", Title = "The Shining", ReleaseDate = new DateTime(1977, 1, 28), Section = "Fiction", Shelf = "D2", Condition = BookCondition.Good };
            var orientExpress = new Book { Isbn = "9780062693662", Title = "Murder on the Orient Express", ReleaseDate = new DateTime(1934, 1, 1), Section = "Fiction", Shelf = "E1", Condition = BookCondition.Good };
            var thenNone = new Book { Isbn = "9780062073488", Title = "And Then There Were None", ReleaseDate = new DateTime(1939, 11, 6), Section = "Fiction", Shelf = "E1", Condition = BookCondition.Average };
            var baskervilles = new Book { Isbn = "9780140437867", Title = "The Hound of the Baskervilles", ReleaseDate = new DateTime(1902, 4, 1), Section = "Fiction", Shelf = "E2", Condition = BookCondition.Poor };
            var coraline = new Book { Isbn = "9780380807345", Title = "Coraline", ReleaseDate = new DateTime(2002, 7, 2), Section = "Children", Shelf = "K1", Condition = BookCondition.Good };
            var briefHistory = new Book { Isbn = "9780553380163", Title = "A Brief History of Time", ReleaseDate = new DateTime(1988, 4, 1), Section = "Nonfiction", Shelf = "N2", Condition = BookCondition.Good };
            var sapiens = new Book { Isbn = "9780062316097", Title = "Sapiens: A Brief History of Humankind", ReleaseDate = new DateTime(2011, 1, 1), Section = "Nonfiction", Shelf = "N1", Condition = BookCondition.Pristine };
            var diary = new Book { Isbn = "9780553296983", Title = "The Diary of a Young Girl", ReleaseDate = new DateTime(1947, 6, 25), Section = "Nonfiction", Shelf = "N3", Condition = BookCondition.Average };
            db.Books.AddRange(pride, emma, sense, hobbit, fellowship, twoTowers, returnKing, earthsea, goodOmens, guards,
                americanGods, dune, duneMessiah, foundation, iRobot, leftHand, martian, hailMary, nineteen84, animalFarm,
                mockingbird, gatsby, frankenstein, dracula, shining, orientExpress, thenNone, baskervilles, coraline,
                briefHistory, sapiens, diary);

            db.BookAuthors.AddRange(
                new BookAuthor { Book = pride, Author = austen },
                new BookAuthor { Book = emma, Author = austen },
                new BookAuthor { Book = sense, Author = austen },
                new BookAuthor { Book = hobbit, Author = tolkien },
                new BookAuthor { Book = fellowship, Author = tolkien },
                new BookAuthor { Book = twoTowers, Author = tolkien },
                new BookAuthor { Book = returnKing, Author = tolkien },
                new BookAuthor { Book = earthsea, Author = leGuin },
                new BookAuthor { Book = goodOmens, Author = pratchett },
                new BookAuthor { Book = goodOmens, Author = gaiman },
                new BookAuthor { Book = guards, Author = pratchett },
                new BookAuthor { Book = americanGods, Author = gaiman },
                new BookAuthor { Book = dune, Author = herbert },
                new BookAuthor { Book = duneMessiah, Author = herbert },
                new BookAuthor { Book = foundation, Author = asimov },
                new BookAuthor { Book = iRobot, Author = asimov },
                new BookAuthor { Book = leftHand, Author = leGuin },
                new BookAuthor { Book = martian, Author = weir },
                new BookAuthor { Book = hailMary, Author = weir },
                new BookAuthor { Book = nineteen84, Author = orwell },
                new BookAuthor { Book = animalFarm, Author = orwell },
                new BookAuthor { Book = mockingbird, Author = lee },
                new BookAuthor { Book = gatsby, Author = fitzgerald },
                new BookAuthor { Book = frankenstein, Author = shelley },
                new BookAuthor { Book = dracula, Author = stoker },
                new BookAuthor { Book = shining, Author = king },
                new BookAuthor { Book = orientExpress, Author = christie },
                new BookAuthor { Book = thenNone, Author = christie },
                new BookAuthor { Book = baskervilles, Author = doyle },
                new BookAuthor { Book = coraline, Author = gaiman },
                new BookAuthor { Book = briefHistory, Author = hawking },
                new BookAuthor { Book = sapiens, Author = harari },
                new BookAuthor { Book = diary, Author = frank });

            db.BookGenres.AddRange(
                new BookGenre { Book = pride, Genre = classic },
                new BookGenre { Book = pride, Genre = romance },
                new BookGenre { Book = emma, Genre = classic },
                new BookGenre { Book = emma, Genre = romance },
                new BookGenre { Book = sense, Genre = classic },
                new BookGenre { Book = sense, Genre = romance },
                new BookGenre { Book = hobbit, Genre = fantasy },
                new BookGenre { Book = hobbit, Genre = classic },
                new BookGenre { Book = fellowship, Genre = fantasy },
                new BookGenre { Book = twoTowers, Genre = fantasy },
                new BookGenre { Book = returnKing, Genre = fantasy },
                new BookGenre { Book = earthsea, Genre = fantasy },
                new BookGenre { Book = goodOmens, Genre = fantasy },
                new BookGenre { Book = goodOmens, Genre = humor },
                new BookGenre { Book = guards, Genre = fantasy },
                new BookGenre { Book = guards, Genre = humor },
                new BookGenre { Book = americanGods, Genre = fantasy },
                new BookGenre { Book = dune, Genre = sciFi },
                new BookGenre { Book = dune, Genre = classic },
                new BookGenre { Book = duneMessiah, Genre = sciFi },
                new BookGenre { Book = foundation, Genre = sciFi },
                new BookGenre { Book = iRobot, Genre = sciFi },
                new BookGenre { Book = leftHand, Genre = sciFi },
                new BookGenre { Book = martian, Genre = sciFi },
                new BookGenre { Book = martian, Genre = humor },
                new BookGenre { Book = hailMary, Genre = sciFi },
                new BookGenre { Book = nineteen84, Genre = dystopian },
                new BookGenre { Book = nineteen84, Genre = classic },
                new BookGenre { Book = animalFarm, Genre = dystopian },
                new BookGenre { Book = animalFarm, Genre = classic },
                new BookGenre { Book = mockingbird, Genre = classic },
                new BookGenre { Book = gatsby, Genre = classic },
                new BookGenre { Book = frankenstein, Genre = horror },
                new BookGenre { Book = frankenstein, Genre = classic },
                new BookGenre { Book = dracula, Genre = horror },
                new BookGenre { Book = dracula, Genre = classic },
                new BookGenre { Book = shining, Genre = horror },
                new BookGenre { Book = orientExpress, Genre = mystery },
                new BookGenre { Book = thenNone, Genre = mystery },
                new BookGenre { Book = baskervilles, Genre = mystery },
                new BookGenre { Book = baskervilles, Genre = classic },
                new BookGenre { Book = coraline, Genre = fantasy },
                new BookGenre { Book = coraline, Genre = horror },
                new BookGenre { Book = briefHistory, Genre = science },
                new BookGenre { Book = sapiens, Genre = history },
                new BookGenre { Book = diary, Genre = history },
                new BookGenre { Book = diary, Genre = biography });
            await db.SaveChangesAsync();
        }

        if (!await db.Loans.AnyAsync())
        {
            var patron = await userManager.FindByEmailAsync("patron@example.edu");
            var alice = await userManager.FindByEmailAsync("alice@example.edu");
            var bob = await userManager.FindByEmailAsync("bob@example.edu");
            var carmen = await userManager.FindByEmailAsync("carmen@example.edu");
            var devon = await userManager.FindByEmailAsync("devon@example.edu");
            var priya = await userManager.FindByEmailAsync("priya@example.edu");
            var books = await db.Books.ToDictionaryAsync(b => b.Isbn);
            var now = DateTime.UtcNow;

            db.Loans.AddRange(
                // Overdue
                new Loan { Book = books["9780141439518"], UserId = patron!.Id, CheckedOutAt = now.AddDays(-30), DueDate = now.AddDays(-16) },
                new Loan { Book = books["9780062073488"], UserId = devon!.Id, CheckedOutAt = now.AddDays(-21), DueDate = now.AddDays(-7) },
                new Loan { Book = books["9780486282114"], UserId = carmen!.Id, CheckedOutAt = now.AddDays(-16), DueDate = now.AddDays(-2) },
                // Checked out, not yet due
                new Loan { Book = books["9780547928227"], UserId = alice!.Id, CheckedOutAt = now.AddDays(-3), DueDate = now.AddDays(11) },
                new Loan { Book = books["9780593135204"], UserId = bob!.Id, CheckedOutAt = now.AddDays(-5), DueDate = now.AddDays(9) },
                new Loan { Book = books["9780451524935"], UserId = priya!.Id, CheckedOutAt = now.AddDays(-1), DueDate = now.AddDays(13) },
                new Loan { Book = books["9780062316097"], UserId = priya.Id, CheckedOutAt = now.AddDays(-1), DueDate = now.AddDays(13) },
                new Loan { Book = books["9780380807345"], UserId = carmen.Id, CheckedOutAt = now.AddDays(-10), DueDate = now.AddDays(4) },
                new Loan { Book = books["9780547928210"], UserId = devon.Id, CheckedOutAt = now.AddDays(-12), DueDate = now.AddDays(2) },
                // Returned
                new Loan { Book = books["9780441172719"], UserId = bob.Id, CheckedOutAt = now.AddDays(-20), DueDate = now.AddDays(-6), ReturnedAt = now.AddDays(-8) },
                new Loan { Book = books["9780060853983"], UserId = alice.Id, CheckedOutAt = now.AddDays(-45), DueDate = now.AddDays(-31), ReturnedAt = now.AddDays(-33) },
                new Loan { Book = books["9780553418026"], UserId = bob.Id, CheckedOutAt = now.AddDays(-60), DueDate = now.AddDays(-46), ReturnedAt = now.AddDays(-50) },
                new Loan { Book = books["9780062693662"], UserId = patron.Id, CheckedOutAt = now.AddDays(-50), DueDate = now.AddDays(-36), ReturnedAt = now.AddDays(-30) },
                new Loan { Book = books["9780547928227"], UserId = devon.Id, CheckedOutAt = now.AddDays(-40), DueDate = now.AddDays(-26), ReturnedAt = now.AddDays(-27) },
                new Loan { Book = books["9780307743657"], UserId = carmen.Id, CheckedOutAt = now.AddDays(-35), DueDate = now.AddDays(-21), ReturnedAt = now.AddDays(-22) },
                new Loan { Book = books["9780451524935"], UserId = alice.Id, CheckedOutAt = now.AddDays(-28), DueDate = now.AddDays(-14), ReturnedAt = now.AddDays(-15) });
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
