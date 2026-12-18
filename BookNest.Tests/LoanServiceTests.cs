using BookNest.Data;
using BookNest.Models;
using BookNest.Services;

namespace BookNest.Tests;

/// <summary>
/// Unit tests for the borrowing rules (BR3-BR7). Each test builds a small
/// in-memory database, exercises LoanService and asserts on the result.
/// </summary>
public class LoanServiceTests
{
    // Creates a member and a book with the given number of copies.
    private static (BookNestContext db, int memberId, int bookId) Seed(int copies)
    {
        var db = TestDb.Create();
        var member = new Member { FullName = "Test", Email = "t@t.com", PasswordHash = "x" };
        var category = new Category { Name = "Test" };
        var book = new Book
        {
            Title = "Test Book", Author = "A", ISBN = "1", Category = category,
            TotalCopies = copies, AvailableCopies = copies
        };
        db.AddRange(member, category, book);
        db.SaveChanges();
        return (db, member.MemberId, book.BookId);
    }

    [Fact]
    public async Task Borrow_DecrementsAvailableCopies()   // BR3
    {
        var (db, memberId, bookId) = Seed(copies: 2);
        var service = new LoanService(db);

        var (success, _) = await service.BorrowBookAsync(memberId, bookId);

        Assert.True(success);
        Assert.Equal(1, db.Books.Find(bookId)!.AvailableCopies);
        Assert.Single(db.Loans);
    }

    [Fact]
    public async Task Borrow_Fails_WhenNoCopiesAvailable()  // BR3
    {
        var (db, memberId, bookId) = Seed(copies: 0);
        var service = new LoanService(db);

        var (success, error) = await service.BorrowBookAsync(memberId, bookId);

        Assert.False(success);
        Assert.Contains("no copies", error!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Borrow_Fails_WhenLimitReached()       // BR4
    {
        var (db, memberId, _) = Seed(copies: 5);
        var service = new LoanService(db);
        // Add three more books and borrow all three to reach the limit.
        for (int i = 0; i < 3; i++)
        {
            var b = new Book { Title = $"B{i}", Author = "A", ISBN = $"{i}",
                CategoryId = db.Categories.First().CategoryId, TotalCopies = 1, AvailableCopies = 1 };
            db.Books.Add(b);
            db.SaveChanges();
            await service.BorrowBookAsync(memberId, b.BookId);
        }

        // The 4th active loan must be refused.
        var fourthBook = db.Books.First();
        var (success, error) = await service.BorrowBookAsync(memberId, fourthBook.BookId);

        Assert.False(success);
        Assert.Contains("3 books", error!);
    }

    [Fact]
    public async Task Borrow_SetsDueDate_14DaysAhead()      // BR5
    {
        var (db, memberId, bookId) = Seed(copies: 1);
        var service = new LoanService(db);

        await service.BorrowBookAsync(memberId, bookId);

        var loan = db.Loans.Single();
        Assert.Equal(loan.BorrowDate.AddDays(14), loan.DueDate);
    }

    [Fact]
    public async Task Return_IncrementsAvailableCopies()    // BR7
    {
        var (db, memberId, bookId) = Seed(copies: 1);
        var service = new LoanService(db);
        await service.BorrowBookAsync(memberId, bookId);
        var loanId = db.Loans.Single().LoanId;

        var (success, _) = await service.ReturnBookAsync(loanId, memberId);

        Assert.True(success);
        Assert.Equal(1, db.Books.Find(bookId)!.AvailableCopies);
        Assert.NotNull(db.Loans.Find(loanId)!.ReturnDate);
    }

    [Fact]
    public async Task Return_Fails_WhenAlreadyReturned()    // BR7
    {
        var (db, memberId, bookId) = Seed(copies: 1);
        var service = new LoanService(db);
        await service.BorrowBookAsync(memberId, bookId);
        var loanId = db.Loans.Single().LoanId;
        await service.ReturnBookAsync(loanId, memberId);

        var (success, error) = await service.ReturnBookAsync(loanId, memberId);

        Assert.False(success);
        Assert.Contains("already been returned", error!);
    }
}
