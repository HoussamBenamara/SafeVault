using Microsoft.AspNetCore.Mvc;
using SafeVault.Web.Data;
using SafeVault.Web.Models;

namespace SafeVault.Web.Controllers
{
    public class UserController : Controller
    {
        private readonly UserRepository _repo;

        public UserController(UserRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public IActionResult Login(User user)
        {
            var authenticatedUser = _repo.AuthenticateUser(user.Username, user.Password);

            if (authenticatedUser != null)
                return RedirectToAction("Dashboard");
            else
                return View("LoginFailed");
        }

    }
}
