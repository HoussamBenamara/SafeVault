using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize] // requires any authenticated user
public class DashboardController : Controller
{
    [Authorize(Roles = "admin")] // only admins
    public IActionResult AdminPanel()
    {
        return View();
    }

    [Authorize(Roles = "user")] // only regular users
    public IActionResult UserPanel()
    {
        return View();
    }
}
