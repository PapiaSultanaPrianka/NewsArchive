using BLL;
using BLL.DTOs;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using NewsArchive.Auth;
using NewsArchive.Email;

namespace NewsArchive.Controllers
{
    public class AuthController : AppController
    {
        private static readonly TimeSpan ResetAnswerTime = TimeSpan.FromMilliseconds(500);

        private readonly IAuthService authService;
        private readonly IUserService userService;
        private readonly LoginThrottle throttle;
        private readonly PasswordResetStore resetStore;
        private readonly AccountNoticeSenderCreator notices;
        private readonly MailComposer mail;

        public AuthController(IAuthService authService, IUserService userService, LoginThrottle throttle, PasswordResetStore resetStore,
            AccountNoticeSenderCreator notices, MailComposer mail)
        {
            this.authService = authService;
            this.userService = userService;
            this.throttle = throttle;
            this.resetStore = resetStore;
            this.notices = notices;
            this.mail = mail;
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

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            ViewBag.CanSend = notices.CreateSender().IsEnabled;
            return View();
        }

        [HttpPost]
        [EnableRateLimiting(RateLimits.Account)]
        public async Task<IActionResult> ForgetPassword(string? email)
        {
            var canSend = notices.CreateSender().IsEnabled;
            ViewBag.CanSend = canSend;
            if (!canSend) return View();

            if (string.IsNullOrWhiteSpace(email) || email.Length > 150)
            {
                Flash("danger", "Email is required");
                return View();
            }

            email = email.Trim();
            var answerTime = Task.Delay(ResetAnswerTime);
            await SendResetCodeAsync(email);
            await answerTime;

            Flash("success", "If an account exists for that email, a code should arrive soon. If it does not, try again later. You can ask for up to 3 codes an hour.");
            return RedirectToAction("VerifyOtp", new { email });
        }

        private async Task SendResetCodeAsync(string email)
        {
            var user = userService.GetByEmail(email);
            var code = user == null ? null : resetStore.Issue(user.UserId);
            if (code != null)
                await notices.SendNoticeAsync(mail.PasswordResetCode(user!.Email, code, CurrentLanguage, PasswordResetStore.CodeLifetime));
        }

        [HttpGet]
        public IActionResult VerifyOtp(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return RedirectToAction("ForgetPassword");
            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        [EnableRateLimiting(RateLimits.Account)]
        public async Task<IActionResult> VerifyOtp(string? email, string? otp)
        {
            if (string.IsNullOrWhiteSpace(email)) return RedirectToAction("ForgetPassword");

            email = email.Trim();
            if (string.IsNullOrWhiteSpace(otp))
            {
                Flash("danger", "Email and OTP are required");
                return RedirectToAction("VerifyOtp", new { email });
            }

            var userId = userService.GetByEmail(email)?.UserId ?? 0;
            var user = resetStore.Verify(userId, otp) == PasswordResetStore.VerifyResult.Valid ? authService.GetUser(userId) : null;
            if (user == null)
            {
                Flash("danger", "This code does not work. It may be wrong or too old, or it was tried too many times. Check it or ask for a new one.");
                return RedirectToAction("VerifyOtp", new { email });
            }

            await SignInUserAsync(user);
            PasswordChanger.MarkResetVerified(HttpContext.Session, user.UserId);

            return user.RoleId == AppRoles.Admin
                ? RedirectToAction("ChangePassword", "Admin")
                : RedirectToAction("ChangePassword", "Member");
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(UriHelper.Encode(new Uri(returnUrl, UriKind.Relative)));
            return RedirectToAction("Index", "Article");
        }
    }
}
