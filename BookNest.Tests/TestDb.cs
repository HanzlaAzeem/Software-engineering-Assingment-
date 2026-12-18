using BookNest.Data;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Tests;

/// <summary>
/// Helper that builds a fresh in-memory database for each test, so tests are
/// isolated and need no SQLite file or migrations.
/// </summary>
public static class TestDb
{
    public static BookNestContext Create()
    {
        var options = new DbContextOptionsBuilder<BookNestContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new BookNestContext(options);
    }
}
