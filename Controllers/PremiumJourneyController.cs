using Microsoft.AspNetCore.Mvc;

namespace RGPH.Controllers
{
    public class PremiumJourneyController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Step2()
        {
            return View();
        }

        public IActionResult Step3()
        {
            return View();
        }

        public IActionResult Step4()
        {
            return View();
        }

        public IActionResult FreeTrialSuccess()
        {
            return View();
        }

        public IActionResult SubscriptionSuccess()
        {
            return View();
        }

        public IActionResult SubscriptionFailed()
        {
            return View();
        }
    }
}
