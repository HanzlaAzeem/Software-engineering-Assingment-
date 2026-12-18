using System.ComponentModel.DataAnnotations;

namespace BookNest.Models;

/// <summary>
/// Roles a member can have. Librarians get the management menus; members get
/// the borrowing menus. Stored as a string column for readability.
/// </summary>
public static class Roles
{
    public const string Member = "Member";
    public const string Librarian = "Librarian";
}

/// <summary>
/// A person registered with the library. The email is the login name and must be
/// unique (BR1). The password is stored only as a salted hash (BR2).
/// </summary>
public class Member
{
    public int MemberId { get; set; }

    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    // Never stores the raw password - only the PBKDF2 hash (see AccountService).
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Role { get; set; } = Roles.Member;

    [Display(Name = "Member since")]
    public DateTime JoinDate { get; set; } = DateTime.UtcNow;

    // Navigation: this member's loans.
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
