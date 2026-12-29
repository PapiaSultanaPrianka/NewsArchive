using BLL;
using BLL.DTOs;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using NewsArchive.Auth;

namespace NewsArchive.Controllers
{
    public class AuthController : AppController
    {
        private readonly IAuthService authService;
        private readonly IUserService userService;
        private readonly LoginThrottle throttle;

        public AuthController(IAuthService authService, IUserService userService, LoginThrottle throttle)
        {
            this.authService = authService;
            this.userService = userService;
            this.throttle = throttle;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            if (User.IsSignedIn()) return RedirectToLocal(returnUrl);
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginDTO());
        }

        [HttpPost]
        [EnableRateLimiting(RateLimits.Account)]
        public async Task<IActionResult> Login(LoginDTO model, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(model);

            AuthUserDTO? user = null;
            var outcome = throttle.Attempt(model.Email, () => (user = authService.Authenticate(model.Email, model.Password)) != null);
            if (outcome == LoginThrottle.Outcome.Locked)
            {
                Flash("danger", "Too many failed attempts. Try again in 15 minutes.");
                return View(model);
            }
            if (user == null)
            {
                Flash("danger", "Invalid username/email or password");
                return View(model);
            }

            await SignInUserAsync(user);
            return RedirectToLocal(returnUrl);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (User.IsSignedIn()) return RedirectToLocal(null);
            return View(new UserDTO());
        }

        [HttpPost]
        [EnableRateLimiting(RateLimits.Account)]
        public IActionResult Create(UserDTO obj)
        {
            if (!ModelState.IsValid)
                return View(obj);

            obj.RoleId = AppRoles.Reader;
            if (userService.Create(obj))
            {
                Flash("success", "User created successfully");
                return RedirectToAction("Login", "Auth");
            }

            Flash("danger", "Failed to create user");
            return View(obj);
        }

        [HttpGet]
        public IActionResult Logout()
        {
            if (!User.IsSignedIn()) return RedirectToAction("Login");
            return View();
        }

        [HttpPost]
        [ActionName("Logout")]
        public async Task<IActionResult> LogoutConfirmed(string? next)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            Flash("success", "Logged out successfully");
            return next == "login" ? RedirectToAction("Login") : RedirectToAction("Index", "Article");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View();
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(UriHelper.Encode(new Uri(returnUrl, UriKind.Relative)));
            return RedirectToAction("Index", "Article");
        }
    }
}
