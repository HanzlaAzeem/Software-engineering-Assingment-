using Microsoft.AspNetCore.Mvc;

namespace BookNest.Controllers;

/// <summary>Hosts the shared error page used by the global exception handler.</summary>
public class HomeController : Controller
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
