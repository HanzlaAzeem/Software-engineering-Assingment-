using BookNest.Models;
using BookNest.Services;

namespace BookNest.Data;

/// <summary>
/// Creates the database (if needed) and inserts demo data on first run so the
/// application is usable immediately for marking and demonstration.
/// </summary>
public static class DbSeeder
{
    public static void Seed(BookNestContext db)
    {
        // Create the SQLite database and schema if it does not exist yet.
        db.Database.EnsureCreated();

        // If there is already data, do nothing (idempotent).
        if (db.Members.Any() || db.Books.Any())
            return;

        var hasher = new AccountService(db);

        // --- Members (one librarian, one ordinary member) ---
        var librarian = new Member
        {
            FullName = "Library Admin",
            Email = "librarian@booknest.local",
            PasswordHash = hasher.HashPassword("Password123"),
            Role = Roles.Librarian,
            JoinDate = DateTime.UtcNow
        };
        var member = new Member
        {
            FullName = "Sara Member",
            Email = "member@booknest.local",
            PasswordHash = hasher.HashPassword("Password123"),
            Role = Roles.Member,
            JoinDate = DateTime.UtcNow
        };
        db.Members.AddRange(librarian, member);

        // --- Categories ---
        var fiction = new Category { Name = "Fiction" };
        var science = new Category { Name = "Science" };
        var computing = new Category { Name = "Computing" };
        db.Categories.AddRange(fiction, science, computing);

        // --- Books ---
        db.Books.AddRange(
            new Book { Title = "Harry Potter and the Philosopher's Stone", Author = "J.K. Rowling",
                       ISBN = "978-0747532699", Category = fiction, TotalCopies = 4, AvailableCopies = 4 },
            new Book { Title = "The Hobbit", Author = "J.R.R. Tolkien",
                       ISBN = "978-0547928227", Category = fiction, TotalCopies = 3, AvailableCopies = 3 },
            new Book { Title = "A Brief History of Time", Author = "Stephen Hawking",
                       ISBN = "978-0553380163", Category = science, TotalCopies = 2, AvailableCopies = 2 },
            new Book { Title = "The Selfish Gene", Author = "Richard Dawkins",
                       ISBN = "978-0198788607", Category = science, TotalCopies = 2, AvailableCopies = 2 },
            new Book { Title = "Clean Code", Author = "Robert C. Martin",
                       ISBN = "978-0132350884", Category = computing, TotalCopies = 2, AvailableCopies = 2 },
            new Book { Title = "The Pragmatic Programmer", Author = "Hunt & Thomas",
                       ISBN = "978-0135957059", Category = computing, TotalCopies = 1, AvailableCopies = 1 }
        );

        db.SaveChanges();
    }
}
