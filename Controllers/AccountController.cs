using Microsoft.AspNetCore.Mvc;

namespace RGPH.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
        public IActionResult Profile()
        {
            return View();
        }

        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
