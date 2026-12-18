using BookNest.Data;
using BookNest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Controllers;

/// <summary>
/// Category management (US-03). Librarian only. A category that still has books
/// cannot be deleted (BR8).
/// </summary>
[Authorize(Roles = Roles.Librarian)]
public class CategoriesController : Controller
{
    private readonly BookNestContext _db;

    public CategoriesController(BookNestContext db) => _db = db;

    // GET: /Categories
    public async Task<IActionResult> Index()
    {
        var categories = await _db.Categories
            .Include(c => c.Books)
            .OrderBy(c => c.Name)
            .ToListAsync();
        return View(categories);
    }

    // GET: /Categories/Create
    public IActionResult Create() => View(new Category());

    // POST: /Categories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (!ModelState.IsValid) return View(category);

        // Guard against duplicate names (also enforced by the unique index).
        bool exists = await _db.Categories
            .AnyAsync(c => c.Name.ToLower() == category.Name.ToLower());
        if (exists)
        {
            ModelState.AddModelError(nameof(category.Name), "That category already exists.");
            return View(category);
        }

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Category \"{category.Name}\" was added.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Categories/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null) return NotFound();
        return View(category);
    }

    // POST: /Categories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.CategoryId) return NotFound();
        if (!ModelState.IsValid) return View(category);

        _db.Categories.Update(category);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Category \"{category.Name}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Categories/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null) return NotFound();

        // BR8: do not delete a category that still classifies books.
        bool hasBooks = await _db.Books.AnyAsync(b => b.CategoryId == id);
        if (hasBooks)
        {
            TempData["Error"] = "This category still has books and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        TempData["Message"] = "Category deleted.";
        return RedirectToAction(nameof(Index));
    }
}
