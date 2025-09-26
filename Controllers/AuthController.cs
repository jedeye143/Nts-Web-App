using Microsoft.AspNetCore.Mvc;

namespace RGPH.Controllers
{
    public class AuthController : Controller
    {
        private readonly IConfiguration _config;

        public AuthController(IConfiguration config)
        {
            _config = config;
        }

        // GET: /Auth/Google
        public IActionResult Google()
        {
            var apiBase = _config["AuthApi:BaseUrl"] ?? "https://localhost:7164";
            var returnUrl = Url.ActionLink(nameof(ExternalCallback), values: null, protocol: Request.Scheme) ?? string.Empty;
            var redirect = $"{apiBase.TrimEnd('/')}/api/Auth/external-login/google?returnUrl={Uri.EscapeDataString(returnUrl)}";
            return Redirect(redirect);
        }

        // GET: /Auth/Facebook
        public IActionResult Facebook()
        {
            var apiBase = _config["AuthApi:BaseUrl"] ?? "https://localhost:7164";
            var returnUrl = Url.ActionLink(nameof(ExternalCallback), values: null, protocol: Request.Scheme) ?? string.Empty;
            var redirect = $"{apiBase.TrimEnd('/')}/api/Auth/external-login/facebook?returnUrl={Uri.EscapeDataString(returnUrl)}";
            return Redirect(redirect);
        }

        // GET: /Auth/ExternalCallback?token=...&tokenType=Bearer&nextStep=profileSetup
        public IActionResult ExternalCallback(string? token, string? tokenType, string? nextStep)
        {
            if (!string.IsNullOrWhiteSpace(token))
            {
                Response.Cookies.Append("AuthToken", token!, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = DateTimeOffset.UtcNow.AddHours(1)
                });
            }

            if (string.Equals(nextStep, "profileSetup", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Profile", "Account");
            if (string.Equals(nextStep, "payment", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Index", "PremiumJourney");

            return RedirectToAction("Dashboard", "Account");
        }
    }
}







