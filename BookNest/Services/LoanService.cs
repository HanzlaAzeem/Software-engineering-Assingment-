using BookNest.Data;
using BookNest.Models;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Services;

/// <summary>
/// Encapsulates the borrowing rules (BR3-BR7). Controllers call these methods so the
/// rules live in one place and can be unit-tested without a web request.
/// </summary>
public class LoanService
{
    private readonly BookNestContext _db;

    public const int MaxActiveLoans = 3;   // BR4
    public const int LoanDays = 14;        // BR5

    public LoanService(BookNestContext db) => _db = db;

    /// <summary>
    /// Borrows a book for a member. Enforces availability (BR3) and the borrowing
    /// limit (BR4), sets the 14-day due date (BR5) and decrements available copies.
    /// </summary>
    public async Task<(bool Success, string? Error)> BorrowBookAsync(int memberId, int bookId)
    {
        var book = await _db.Books.FindAsync(bookId);
        if (book is null)
            return (false, "That book could not be found.");

        // BR3: a copy must be available.
        if (book.AvailableCopies <= 0)
            return (false, "Sorry, there are no copies of this book available right now.");

        // BR4: at most 3 books on loan at once.
        int activeLoans = await _db.Loans
            .CountAsync(l => l.MemberId == memberId && l.ReturnDate == null);
        if (activeLoans >= MaxActiveLoans)
            return (false, $"You already have {MaxActiveLoans} books on loan. " +
                           "Please return one before borrowing another.");

        var today = DateTime.UtcNow.Date;
        var loan = new Loan
        {
            BookId = bookId,
            MemberId = memberId,
            BorrowDate = today,
            DueDate = today.AddDays(LoanDays),   // BR5
            ReturnDate = null
        };

        book.AvailableCopies--;                   // one fewer copy on the shelf
        _db.Loans.Add(loan);
        await _db.SaveChangesAsync();
        return (true, null);
    }

    /// <summary>
    /// Returns a borrowed book: stamps the return date and frees the copy (BR7).
    /// A loan that is already returned cannot be returned again.
    /// </summary>
    public async Task<(bool Success, string? Error)> ReturnBookAsync(int loanId, int? memberId = null)
    {
        var loan = await _db.Loans.Include(l => l.Book)
            .FirstOrDefaultAsync(l => l.LoanId == loanId);

        if (loan is null)
            return (false, "That loan could not be found.");

        // Members may only return their own loans; librarians pass memberId = null.
        if (memberId is not null && loan.MemberId != memberId)
            return (false, "You can only return your own loans.");

        if (loan.ReturnDate != null)
            return (false, "This book has already been returned.");

        loan.ReturnDate = DateTime.UtcNow.Date;

        if (loan.Book is not null && loan.Book.AvailableCopies < loan.Book.TotalCopies)
            loan.Book.AvailableCopies++;          // BR7: free the copy

        await _db.SaveChangesAsync();
        return (true, null);
    }
}
