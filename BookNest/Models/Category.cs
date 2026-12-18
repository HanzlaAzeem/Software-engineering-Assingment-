using System.ComponentModel.DataAnnotations;

namespace BookNest.Models;

/// <summary>
/// A grouping for books (e.g. Fiction, Science, Computing).
/// One category can classify many books (1 : many with Book).
/// </summary>
public class Category
{
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Please enter a category name.")]
    [StringLength(60, MinimumLength = 2,
        ErrorMessage = "Name must be between 2 and 60 characters.")]
    public string Name { get; set; } = string.Empty;

    // Navigation: the books that belong to this category.
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
