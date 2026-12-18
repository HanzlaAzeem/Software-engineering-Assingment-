using BookNest.Data;
using BookNest.Models;
using BookNest.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Controllers;

/// <summary>
/// Librarian reports: a dashboard of totals (US-11) and a most-borrowed ranking
/// (US-10) to support stock-planning decisions.
/// </summary>
[Authorize(Roles = Roles.Librarian)]
public class ReportsController : Controller
{
    private readonly BookNestContext _db;

    public ReportsController(BookNestContext db) => _db = db;

    // GET: /Reports/Dashboard
    public async Task<IActionResult> Dashboard()
    {
        var today = DateTime.UtcNow.Date;
        var vm = new DashboardVm
        {
            TotalBooks = await _db.Books.CountAsync(),
            TotalMembers = await _db.Members.CountAsync(),
            ActiveLoans = await _db.Loans.CountAsync(l => l.ReturnDate == null),
            OverdueLoans = await _db.Loans
                .CountAsync(l => l.ReturnDate == null && l.DueDate < today)
        };
        return View(vm);
    }

    // GET: /Reports/MostBorrowed
    public async Task<IActionResult> MostBorrowed()
    {
        // Group loans by book and count them, highest first.
        var rows = await _db.Loans
            .Include(l => l.Book)
            .GroupBy(l => new { l.Book!.Title, l.Book.Author })
            .Select(g => new MostBorrowedRow
            {
                Title = g.Key.Title,
                Author = g.Key.Author,
                TimesBorrowed = g.Count()
            })
            .OrderByDescending(r => r.TimesBorrowed)
            .ToListAsync();

        return View(rows);
    }
}
