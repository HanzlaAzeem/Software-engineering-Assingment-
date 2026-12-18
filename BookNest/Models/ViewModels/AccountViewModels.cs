using System.ComponentModel.DataAnnotations;

namespace BookNest.Models.ViewModels;

/// <summary>Data entered on the registration form (US-01).</summary>
public class RegisterVm
{
    [Required(ErrorMessage = "Please enter your name.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    // BR2: minimum 8 characters.
    [Required(ErrorMessage = "Please enter a password.")]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Password must be at least 8 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

/// <summary>Data entered on the login form (US-02).</summary>
public class LoginVm
{
    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your password.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
