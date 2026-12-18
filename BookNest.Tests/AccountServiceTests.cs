using BookNest.Models.ViewModels;
using BookNest.Services;

namespace BookNest.Tests;

/// <summary>
/// Unit tests for registration and password hashing (BR1, BR2).
/// </summary>
public class AccountServiceTests
{
    [Fact]
    public void HashPassword_Verifies_CorrectPassword()     // BR2
    {
        var service = new AccountService(TestDb.Create());

        var hash = service.HashPassword("Password123");

        Assert.NotEqual("Password123", hash);               // not stored in plain text
        Assert.True(service.VerifyPassword("Password123", hash));
    }

    [Fact]
    public void HashPassword_Rejects_WrongPassword()        // BR2
    {
        var service = new AccountService(TestDb.Create());

        var hash = service.HashPassword("Password123");

        Assert.False(service.VerifyPassword("wrongpassword", hash));
    }

    [Fact]
    public async Task Register_Succeeds_ForNewEmail()       // US-01
    {
        var service = new AccountService(TestDb.Create());

        var (success, error, member) = await service.RegisterAsync(new RegisterVm
        {
            FullName = "New User", Email = "new@user.com", Password = "Password123"
        });

        Assert.True(success);
        Assert.Null(error);
        Assert.NotNull(member);
    }

    [Fact]
    public async Task Register_Fails_OnDuplicateEmail()     // BR1
    {
        var service = new AccountService(TestDb.Create());
        var vm = new RegisterVm { FullName = "A", Email = "dup@user.com", Password = "Password123" };
        await service.RegisterAsync(vm);

        // Second registration with the same email must be refused.
        var (success, error, _) = await service.RegisterAsync(vm);

        Assert.False(success);
        Assert.Contains("already exists", error!);
    }
}
