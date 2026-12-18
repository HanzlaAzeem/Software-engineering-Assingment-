using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookNest.Models;

/// <summary>
/// Records one borrowing of one book by one member. A loan is "open" until the
/// book is returned (<see cref="ReturnDate"/> is null), and "overdue" if it is
/// still open after its <see cref="DueDate"/> (BR6).
/// </summary>
public class Loan
{
    public int LoanId { get; set; }

    // Foreign key + navigation to the borrowed book.
    public int BookId { get; set; }
    public Book? Book { get; set; }

    // Foreign key + navigation to the borrowing member.
    public int MemberId { get; set; }
    public Member? Member { get; set; }

    public DateTime BorrowDate { get; set; }

    public DateTime DueDate { get; set; }

    // Null while the book is still out; set to the date it is handed back.
    public DateTime? ReturnDate { get; set; }

    /// <summary>True once the book has been returned.</summary>
    [NotMapped]
    public bool IsReturned => ReturnDate != null;

    /// <summary>True when the loan is still open and past its due date (BR6).</summary>
    [NotMapped]
    public bool IsOverdue => !IsReturned && DateTime.UtcNow.Date > DueDate.Date;

    /// <summary>A human-readable status used by the views.</summary>
    [NotMapped]
    public string Status => IsReturned ? "Returned" : (IsOverdue ? "Overdue" : "On loan");
}
