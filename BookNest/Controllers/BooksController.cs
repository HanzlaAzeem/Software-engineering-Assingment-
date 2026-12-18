using BookNest.Data;
using BookNest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Controllers;

/// <summary>
/// Catalogue browsing/search for everyone (US-05) and book CRUD for librarians
/// (US-04). Management actions are protected with [Authorize(Roles = Librarian)].
/// </summary>
public class BooksController : Controller
{
    private readonly BookNestContext _db;

    public BooksController(BookNestContext db) => _db = db;

    // GET: /  or  /Books  -> catalogue with optional search + category filter.
    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var query = _db.Books.Include(b => b.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(b =>
                b.Title.ToLower().Contains(term) || b.Author.ToLower().Contains(term));
        }

        if (categoryId is not null)
            query = query.Where(b => b.CategoryId == categoryId);

        // Pass current filters back to the view so the form keeps its values.
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Categories = new SelectList(
            await _db.Categories.OrderBy(c => c.Name).ToListAsync(),
            "CategoryId", "Name", categoryId);

        var books = await query.OrderBy(b => b.Title).ToListAsync();
        return View(books);
    }

    // GET: /Books/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var book = await _db.Books.Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.BookId == id);

        if (book is null) return NotFound();
        return View(book);
    }

    // GET: /Books/Create  (librarian only)
    [Authorize(Roles = Roles.Librarian)]
    public async Task<IActionResult> Create()
    {
        await PopulateCategoriesAsync();
        return View(new Book());
    }

    // POST: /Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Librarian)]
    public async Task<IActionResult> Create(Book book)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync();
            return View(book);
        }

        // New book: all copies start available (AC2 of US-04).
        book.AvailableCopies = book.TotalCopies;
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"\"{book.Title}\" was added to the catalogue.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Books/Edit/5
    [Authorize(Roles = Roles.Librarian)]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null) return NotFound();
        await PopulateCategoriesAsync();
        return View(book);
    }

    // POST: /Books/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Librarian)]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (id != book.BookId) return NotFound();

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync();
            return View(book);
        }

        var existing = await _db.Books.FindAsync(id);
        if (existing is null) return NotFound();

        // Keep the number currently on loan constant while total copies change,
        // so AvailableCopies never drifts out of step with real loans.
        int onLoan = existing.TotalCopies - existing.AvailableCopies;

        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.ISBN = book.ISBN;
        existing.CategoryId = book.CategoryId;
        existing.TotalCopies = book.TotalCopies;
        existing.AvailableCopies = Math.Max(0, book.TotalCopies - onLoan);

        await _db.SaveChangesAsync();
        TempData["Message"] = $"\"{existing.Title}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Books/Delete/5  (confirmation page)
    [Authorize(Roles = Roles.Librarian)]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books.Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.BookId == id);
        if (book is null) return NotFound();
        return View(book);
    }

    // POST: /Books/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Librarian)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null) return NotFound();

        // BR8: cannot delete a book that still has active loans.
        bool hasActiveLoans = await _db.Loans
            .AnyAsync(l => l.BookId == id && l.ReturnDate == null);
        if (hasActiveLoans)
        {
            TempData["Error"] = "This book has copies currently on loan and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"\"{book.Title}\" was removed from the catalogue.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Fills ViewBag.Categories with a dropdown list for the book forms.</summary>
    private async Task PopulateCategoriesAsync()
    {
        ViewBag.Categories = new SelectList(
            await _db.Categories.OrderBy(c => c.Name).ToListAsync(),
            "CategoryId", "Name");
    }
}
