using System.Security.Claims;
using BookNest.Models;
using BookNest.Models.ViewModels;
using BookNest.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace BookNest.Controllers;

/// <summary>
/// Registration, login and logout (US-01, US-02). On successful login a cookie
/// is issued carrying the member's id, name and role as claims.
/// </summary>
public class AccountController : Controller
{
    private readonly AccountService _accounts;

    public AccountController(AccountService accounts) => _accounts = accounts;

    // GET: /Account/Register
    [HttpGet]
    public IActionResult Register() => View();

    // POST: /Account/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVm vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var (success, error, member) = await _accounts.RegisterAsync(vm);
        if (!success)
        {
            // Show the business-rule error (e.g. duplicate email, BR1) on the form.
            ModelState.AddModelError(nameof(vm.Email), error!);
            return View(vm);
        }

        await SignInAsync(member!);
        return RedirectToAction("Index", "Books");
    }

    // GET: /Account/Login
    [HttpGet]
    public IActionResult Login() => View();

    // POST: /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var member = await _accounts.ValidateLoginAsync(vm.Email, vm.Password);
        if (member is null)
        {
            // One generic message - do not reveal whether the email or password was wrong.
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(vm);
        }

        await SignInAsync(member);
        return RedirectToAction("Index", "Books");
    }

    // POST: /Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Books");
    }

    // GET: /Account/AccessDenied
    [HttpGet]
    public IActionResult AccessDenied() => View();

    /// <summary>Issues the authentication cookie with the member's claims.</summary>
    private async Task SignInAsync(Member member)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, member.MemberId.ToString()),
            new(ClaimTypes.Name, member.FullName),
            new(ClaimTypes.Role, member.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
    }
}
