using System.Security.Cryptography;
using BookNest.Data;
using BookNest.Models;
using BookNest.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Services;

/// <summary>
/// Handles registration, login validation and password hashing.
/// Passwords are hashed with PBKDF2 (SHA-256) and a per-user random salt, so the
/// plain-text password is never stored (BR2). Keeping this logic in a service
/// (not the controller) makes it reusable and unit-testable.
/// </summary>
public class AccountService
{
    private readonly BookNestContext _db;

    // PBKDF2 parameters. Higher iterations = slower to brute-force.
    private const int SaltSize = 16;        // 128-bit salt
    private const int KeySize = 32;         // 256-bit derived key
    private const int Iterations = 100_000;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    public AccountService(BookNestContext db) => _db = db;

    /// <summary>
    /// Registers a new member. Returns (true, null) on success, or (false, message)
    /// if the email is already taken (BR1).
    /// </summary>
    public async Task<(bool Success, string? Error, Member? Member)> RegisterAsync(RegisterVm vm)
    {
        var email = vm.Email.Trim().ToLowerInvariant();

        bool exists = await _db.Members.AnyAsync(m => m.Email == email);
        if (exists)
            return (false, "An account with that email already exists.", null);

        var member = new Member
        {
            FullName = vm.FullName.Trim(),
            Email = email,
            PasswordHash = HashPassword(vm.Password),
            Role = Roles.Member,
            JoinDate = DateTime.UtcNow
        };

        _db.Members.Add(member);
        await _db.SaveChangesAsync();
        return (true, null, member);
    }

    /// <summary>
    /// Returns the member if the email exists and the password matches, otherwise null.
    /// Callers show a single generic message so they do not reveal which part was wrong.
    /// </summary>
    public async Task<Member?> ValidateLoginAsync(string email, string password)
    {
        email = email.Trim().ToLowerInvariant();
        var member = await _db.Members.FirstOrDefaultAsync(m => m.Email == email);
        if (member is null) return null;

        return VerifyPassword(password, member.PasswordHash) ? member : null;
    }

    /// <summary>Creates a salted PBKDF2 hash stored as "iterations.salt.key" (base64).</summary>
    public string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, KeySize);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
    }

    /// <summary>Verifies a password against a stored hash in constant time.</summary>
    public bool VerifyPassword(string password, string stored)
    {
        var parts = stored.Split('.', 3);
        if (parts.Length != 3) return false;

        int iterations = int.Parse(parts[0]);
        byte[] salt = Convert.FromBase64String(parts[1]);
        byte[] key = Convert.FromBase64String(parts[2]);

        byte[] attempt = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, Algorithm, key.Length);
        return CryptographicOperations.FixedTimeEquals(attempt, key);
    }
}
