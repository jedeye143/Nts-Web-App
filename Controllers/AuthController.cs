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
        //public IActionResult ExternalCallback(string? token, string? tokenType, string? nextStep)
        //{
        //    if (!string.IsNullOrWhiteSpace(token))
        //    {
        //        Response.Cookies.Append("AuthToken", token!, new CookieOptions
        //        {
        //            HttpOnly = true,
        //            Secure = true,
        //            SameSite = SameSiteMode.None,
        //            Expires = DateTimeOffset.UtcNow.AddHours(1)
        //        });
        //    }

        //    if (string.Equals(nextStep, "profileSetup", StringComparison.OrdinalIgnoreCase))
        //        return RedirectToAction("Profile", "Account");
        //    if (string.Equals(nextStep, "payment", StringComparison.OrdinalIgnoreCase))
        //        return RedirectToAction("Index", "PremiumJourney");

        //    return RedirectToAction("Dashboard", "Account");
        //}

        public IActionResult ExternalCallback(string? token, string? tokenType, string? nextStep)
        {
            // Check if this is a mobile app request by looking at User-Agent or a specific parameter
            var userAgent = Request.Headers["User-Agent"].ToString().ToLowerInvariant();
            var isMobileApp = userAgent.Contains("recovery_ph") ||
                             Request.Query.ContainsKey("mobile") ||
                             Request.Headers["Referer"].ToString().Contains("GoogleMobile") ||
                             Request.Headers["Referer"].ToString().Contains("FacebookMobile");

            // Log for debugging
            Console.WriteLine($"[AuthController] ExternalCallback - UserAgent: {userAgent}");
            Console.WriteLine($"[AuthController] ExternalCallback - IsMobileApp: {isMobileApp}");
            Console.WriteLine($"[AuthController] ExternalCallback - Token: {(string.IsNullOrEmpty(token) ? "Missing" : "Present")}");
            Console.WriteLine($"[AuthController] ExternalCallback - TokenType: {tokenType}");
            Console.WriteLine($"[AuthController] ExternalCallback - NextStep: {nextStep}");

            // Log token details for debugging
            if (!string.IsNullOrEmpty(token))
            {
                var tokenParts = token.Split('.');
                Console.WriteLine($"[AuthController] Token parts: {tokenParts.Length} (should be 3 for JWT)");
                if (tokenParts.Length >= 2)
                {
                    Console.WriteLine($"[AuthController] Token header: {tokenParts[0].Substring(0, Math.Min(20, tokenParts[0].Length))}...");
                    Console.WriteLine($"[AuthController] Token payload: {tokenParts[1].Substring(0, Math.Min(20, tokenParts[1].Length))}...");
                }
            }

            if (!string.IsNullOrWhiteSpace(token))
            {
                if (isMobileApp)
                {
                    // For mobile app, redirect to dedicated MobileRedirect action
                    Console.WriteLine($"[AuthController] Redirecting to MobileRedirect action");
                    return RedirectToAction("MobileRedirect", new
                    {
                        token = token,
                        tokenType = tokenType ?? "Bearer",
                        nextStep = nextStep ?? "dashboard"
                    });
                }
                else
                {
                    // For web app, store token in cookie
                    Response.Cookies.Append("AuthToken", token!, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = Request.IsHttps,
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTimeOffset.UtcNow.AddHours(1)
                    });
                }
            }
            else
            {
                Console.WriteLine("[AuthController] No token received in callback");
            }

            // Handle next step routing for web users
            if (string.Equals(nextStep, "profileSetup", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Profile", "Account");
            if (string.Equals(nextStep, "payment", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Index", "PremiumJourney");

            return RedirectToAction("Dashboard", "Account");
        }

        // GET: /Auth/GoogleMobile - Mobile app entry point
        public IActionResult GoogleMobile()
        {
            // Use HTTP for somee.com to avoid SSL issues
            var apiBase = _config["AuthApi:BaseUrl"] ?? "http://recoveryapi.somee.com";
            var returnUrl = Url.ActionLink(nameof(ExternalCallback), values: new { mobile = "true" }, protocol: Request.Scheme) ?? string.Empty;
            var redirect = $"{apiBase.TrimEnd('/')}/api/Auth/external-login/google?returnUrl={Uri.EscapeDataString(returnUrl)}";
            return Redirect(redirect);
        }

        // GET: /Auth/FacebookMobile - Mobile app entry point  
        public IActionResult FacebookMobile()
        {
            // Use HTTP for somee.com to avoid SSL issues
            var apiBase = _config["AuthApi:BaseUrl"] ?? "http://recoveryapi.somee.com";
            var returnUrl = Url.ActionLink(nameof(ExternalCallback), values: new { mobile = "true" }, protocol: Request.Scheme) ?? string.Empty;
            var redirect = $"{apiBase.TrimEnd('/')}/api/Auth/external-login/facebook?returnUrl={Uri.EscapeDataString(returnUrl)}";
            return Redirect(redirect);
        }

        // GET: /Auth/MobileRedirect?token=...&tokenType=Bearer&nextStep=profileSetup
        public IActionResult MobileRedirect(string? token, string? tokenType, string? nextStep)
        {
            Console.WriteLine($"[AuthController] MobileRedirect - Token: {(string.IsNullOrEmpty(token) ? "Missing" : "Present")}");
            Console.WriteLine($"[AuthController] MobileRedirect - TokenType: {tokenType}");
            Console.WriteLine($"[AuthController] MobileRedirect - NextStep: {nextStep}");

            // Log token details for debugging
            if (!string.IsNullOrEmpty(token))
            {
                Console.WriteLine($"[AuthController] MobileRedirect - Token length: {token.Length}");
                var tokenParts = token.Split('.');
                Console.WriteLine($"[AuthController] MobileRedirect - Token parts: {tokenParts.Length}");
                if (tokenParts.Length >= 2)
                {
                    Console.WriteLine($"[AuthController] MobileRedirect - Token header: {tokenParts[0].Substring(0, Math.Min(20, tokenParts[0].Length))}...");
                    Console.WriteLine($"[AuthController] MobileRedirect - Token payload: {tokenParts[1].Substring(0, Math.Min(20, tokenParts[1].Length))}...");
                }
            }

            if (string.IsNullOrWhiteSpace(token))
            {
                Console.WriteLine("[AuthController] MobileRedirect - No token provided, redirecting to GoogleMobile");
                return RedirectToAction("GoogleMobile");
            }

            // Create proper deep link URLs for mobile app
            var mobileRedirectUrl = $"com.companyname.recovery_ph://auth/externalcallback?token={Uri.EscapeDataString(token)}&tokenType={Uri.EscapeDataString(tokenType ?? "Bearer")}&nextStep={Uri.EscapeDataString(nextStep ?? "dashboard")}";

            // Alternative deep link format
            var webDeepLinkUrl = $"recoveryph://auth/callback?token={Uri.EscapeDataString(token)}&tokenType={Uri.EscapeDataString(tokenType ?? "Bearer")}&nextStep={Uri.EscapeDataString(nextStep ?? "dashboard")}";

            // Set ViewBag data for the mobile redirect page
            ViewBag.MobileRedirectUrl = mobileRedirectUrl;
            ViewBag.WebDeepLinkUrl = webDeepLinkUrl;
            ViewBag.Token = token;
            ViewBag.TokenType = tokenType ?? "Bearer";
            ViewBag.NextStep = nextStep ?? "dashboard";

            Console.WriteLine($"[AuthController] MobileRedirect - Deep Link: {mobileRedirectUrl}");
            Console.WriteLine($"[AuthController] MobileRedirect - Token being passed to mobile: {token?.Substring(0, Math.Min(50, token?.Length ?? 0))}...");

            return View("MobileRedirect");
        }
    }
}







