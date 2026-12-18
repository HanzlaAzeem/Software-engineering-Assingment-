using BookNest.Models;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Data;

/// <summary>
/// Entity Framework Core database context - the single gateway between the
/// application and the SQLite database. Each DbSet maps to one table.
/// </summary>
public class BookNestContext : DbContext
{
    public BookNestContext(DbContextOptions<BookNestContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // BR1: email is the login and must be unique.
        modelBuilder.Entity<Member>()
            .HasIndex(m => m.Email)
            .IsUnique();

        // Category names must be unique so the catalogue stays tidy.
        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();

        // Category 1 - * Book. Restrict delete so a category with books cannot be
        // removed by the database (BR8 is also enforced in the controller for a
        // friendly message).
        modelBuilder.Entity<Book>()
            .HasOne(b => b.Category)
            .WithMany(c => c.Books)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Book 1 - * Loan.
        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Book)
            .WithMany(b => b.Loans)
            .HasForeignKey(l => l.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        // Member 1 - * Loan.
        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Member)
            .WithMany(m => m.Loans)
            .HasForeignKey(l => l.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
