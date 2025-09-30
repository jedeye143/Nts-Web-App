using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace RGPH.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SuperAdminController : Controller
    {
        public IActionResult Dashboard(string token)
        {
            // If token is provided in query string, set it in a cookie for future requests
            if (!string.IsNullOrEmpty(token))
            {
                Response.Cookies.Append("jwt_token", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                });
            }

            // Get user info from claims
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = User.FindFirst(ClaimTypes.Name)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var displayName = User.FindFirst("displayName")?.Value;

            ViewBag.UserId = userId;
            ViewBag.UserName = userName;
            ViewBag.Email = email;
            ViewBag.DisplayName = displayName;

            return View();
        }

        [HttpPost]
        public IActionResult Logout()
        {
            // Clear the JWT token cookie
            Response.Cookies.Delete("jwt_token");
            
            // Redirect to login page
            return RedirectToAction("Login", "Account");
        }
    }
}
