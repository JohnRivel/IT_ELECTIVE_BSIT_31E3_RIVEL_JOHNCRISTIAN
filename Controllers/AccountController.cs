using Microsoft.AspNetCore.Mvc;
using Modelbinding.Models;

namespace Modelbinding.Controllers
{
    public class AccountController : Controller
    {
        private const string ValidUsername = "admin";
        private const string ValidPassword = "123456";

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Username == ValidUsername && model.Password == ValidPassword)
            {
                return RedirectToAction("Welcome");
            }

            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }

        public IActionResult Welcome()
        {
            return View();
        }
    }
}
