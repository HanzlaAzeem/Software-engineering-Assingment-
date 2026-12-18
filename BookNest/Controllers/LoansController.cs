using BookNest.Data;
using BookNest.Helpers;
using BookNest.Models;
using BookNest.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Controllers;

/// <summary>
/// Borrowing and returning (US-06, US-07) and loan tracking (US-08, US-09).
/// All actions require a signed-in user; the all-loans views require a librarian.
/// </summary>
[Authorize]
public class LoansController : Controller
{
    private readonly BookNestContext _db;
    private readonly LoanService _loans;

    public LoansController(BookNestContext db, LoanService loans)
    {
        _db = db;
        _loans = loans;
    }

    // POST: /Loans/Borrow  (from the book details page)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Borrow(int bookId)
    {
        var memberId = User.GetMemberId();
        if (memberId is null) return Challenge();

        var (success, error) = await _loans.BorrowBookAsync(memberId.Value, bookId);
        if (success)
            TempData["Message"] = "Book borrowed. It is due back in 14 days.";
        else
            TempData["Error"] = error;

        return RedirectToAction("Details", "Books", new { id = bookId });
    }

    // POST: /Loans/Return
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int loanId)
    {
        var memberId = User.GetMemberId();
        if (memberId is null) return Challenge();

        // Librarians may return any loan; members only their own.
        bool isLibrarian = User.IsInRole(Roles.Librarian);
        var (success, error) = await _loans.ReturnBookAsync(
            loanId, isLibrarian ? null : memberId);

        TempData[success ? "Message" : "Error"] = success ? "Book returned. Thank you!" : error;

        // Return the librarian to the loans list, members to their own page.
        return isLibrarian
            ? RedirectToAction(nameof(All))
            : RedirectToAction(nameof(My));
    }

    // GET: /Loans/My  -> the signed-in member's loans, newest first (US-08).
    public async Task<IActionResult> My()
    {
        var memberId = User.GetMemberId();
        if (memberId is null) return Challenge();

        var loans = await _db.Loans
            .Include(l => l.Book)
            .Where(l => l.MemberId == memberId)
            .OrderByDescending(l => l.BorrowDate)
            .ToListAsync();

        return View(loans);
    }

    // GET: /Loans/All?overdueOnly=true  -> every loan, with an overdue filter (US-09).
    [Authorize(Roles = Roles.Librarian)]
    public async Task<IActionResult> All(bool overdueOnly = false)
    {
        var query = _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .AsQueryable();

        if (overdueOnly)
        {
            var today = DateTime.UtcNow.Date;
            query = query.Where(l => l.ReturnDate == null && l.DueDate < today);
        }

        ViewBag.OverdueOnly = overdueOnly;
        var loans = await query.OrderByDescending(l => l.BorrowDate).ToListAsync();
        return View(loans);
    }
}
