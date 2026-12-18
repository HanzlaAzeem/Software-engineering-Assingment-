using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookNest.Models;

/// <summary>
/// A title held by the library. The library may own several physical copies of
/// the same title; <see cref="AvailableCopies"/> tracks how many can be borrowed now.
/// </summary>
public class Book
{
    public int BookId { get; set; }

    [Required(ErrorMessage = "Please enter the title.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the author.")]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the ISBN.")]
    [StringLength(20)]
    public string ISBN { get; set; } = string.Empty;

    // Foreign key to Category + navigation property.
    [Display(Name = "Category")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Display(Name = "Total copies")]
    [Range(1, 1000, ErrorMessage = "A book must have at least 1 copy.")]
    public int TotalCopies { get; set; } = 1;

    // Copies currently on the shelf. Kept in step with loans by LoanService (BR3, BR7).
    [Display(Name = "Available copies")]
    [Range(0, 1000)]
    public int AvailableCopies { get; set; } = 1;

    // Navigation: every loan ever made for this book.
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();

    /// <summary>True when at least one copy can be borrowed right now (BR3).</summary>
    [NotMapped]
    public bool IsAvailable => AvailableCopies > 0;
}
