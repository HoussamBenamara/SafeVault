using Microsoft.AspNetCore.Mvc;
using SafeVault.Web.Models;

namespace SafeVault.Web.Controllers
{
    public class AdminController : Controller
    {
        [HttpGet]
        public IActionResult Dashboard(User user)
        {
            if (user.Role != "admin")
                return Unauthorized();  // deny access

            return View();
        }
    }
}
