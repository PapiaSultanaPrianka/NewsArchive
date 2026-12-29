using BLL;
using BLL.DTOs;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using NewsArchive.Auth;
using NewsArchive.Filters;

namespace NewsArchive.Controllers
{
    [CustomAuthorize(AppRoles.Admin)]
    public class AdminController : AppController
    {
        private readonly IStringLocalizer<SharedResource> L;
        private readonly IUserService userService;
        private readonly IRoleService roleService;
        private readonly IAuthService authService;
        private readonly PasswordChanger passwordChanger;
        private readonly IMediaService mediaService;

        public AdminController(IUserService userService, IRoleService roleService, IAuthService authService, PasswordChanger passwordChanger, IMediaService mediaService, IStringLocalizer<SharedResource> localizer)
        {
            L = localizer;
            this.userService = userService;
            this.roleService = roleService;
            this.authService = authService;
            this.passwordChanger = passwordChanger;
            this.mediaService = mediaService;
        }

        [HttpGet]
        public IActionResult AllUser()
        {
            ViewBag.CurrentAdminEmail = CurrentEmail;
            return View(userService.Search(null));
        }

        [HttpPost]
        public IActionResult AllUser(string? searchTerm)
        {
            ViewBag.CurrentAdminEmail = CurrentEmail;
            return View(userService.Search(searchTerm));
        }

        [HttpGet]
        public IActionResult Profile()
        {
            var user = userService.GetByEmail(CurrentEmail);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        public IActionResult Profile(UserDTO obj)
        {
            var existing = userService.Get(CurrentUserId ?? 0);
            if (existing == null) return NotFound();

            if (string.IsNullOrWhiteSpace(obj.Name) || obj.Name.Trim().Length is < 2 or > 100)
            {
                Flash("danger", "Name must be between 2 and 100 characters");
                return View(existing);
            }

            if (userService.UpdateName(existing.UserId, obj.Name))
            {
                Flash("success", "User updated");
                return RedirectToAction("Profile", "Admin");
            }

            Flash("danger", "Update failed");
            return View(existing);
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            var user = userService.GetByEmail(CurrentEmail);
            if (user == null) return NotFound();
            ViewBag.ResetVerified = PasswordChanger.IsResetVerified(HttpContext.Session, user.UserId);
            return View(new ChangePasswordDTO { UserId = user.UserId, Email = user.Email });
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordDTO obj)
        {
            var userId = CurrentUserId ?? 0;
            obj.UserId = userId;
            obj.Email = CurrentEmail;
            ViewBag.ResetVerified = PasswordChanger.IsResetVerified(HttpContext.Session, userId);
            if (!ModelState.IsValid) return View(obj);

            switch (passwordChanger.Change(HttpContext.Session, userId, CurrentEmail, obj))
            {
                case PasswordChanger.Outcome.Changed:
                    var refreshed = authService.GetUser(userId);
                    if (refreshed != null) await SignInUserAsync(refreshed);
                    Flash("success", "Password updated");
                    return RedirectToAction("Profile", "Admin");
                case PasswordChanger.Outcome.WrongCurrentPassword:
                    ModelState.AddModelError(nameof(obj.CurrentPassword), L["Your current password is not correct."]);
                    return View(obj);
                case PasswordChanger.Outcome.Locked:
                    Flash("danger", "Too many failed attempts. Try again in 15 minutes.");
                    return View(obj);
                default:
                    Flash("danger", "Update failed");
                    return View(obj);
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Roles = roleService.Get();
            return View(new UserDTO());
        }

        [HttpPost]
        public IActionResult Create(UserDTO obj)
        {
            ViewBag.Roles = roleService.Get();

            if (!ModelState.IsValid)
                return View(obj);

            if (roleService.Get(obj.RoleId) == null)
            {
                ModelState.AddModelError(nameof(obj.RoleId), L["Please choose a role"]);
                return View(obj);
            }

            if (userService.Create(obj))
            {
                Flash("success", "User created successfully");
                return RedirectToAction("AllUser", "Admin");
            }

            Flash("danger", "Failed to create user");
            return View(obj);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Roles = roleService.Get();
            var user = userService.Get(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        public IActionResult Edit(UserDTO obj, string? version)
        {
            ViewBag.Roles = roleService.Get();

            var existing = userService.Get(obj.UserId);
            if (existing == null) return NotFound();
            if (existing.UserId == CurrentUserId)
            {
                Flash("danger", "You cannot change your own role. Use your profile page instead.");
                return RedirectToAction("AllUser");
            }
            if (version != null && version != existing.Version)
            {
                ModelState.Clear();
                Flash("danger", "This user was changed after you opened the form. Check the details and save again.");
                return View(existing);
            }
            if (roleService.Get(obj.RoleId) == null)
            {
                ModelState.AddModelError(nameof(obj.RoleId), L["Please choose a role"]);
                return View(existing);
            }
            if (string.IsNullOrWhiteSpace(obj.Name) || obj.Name.Trim().Length is < 2 or > 100)
            {
                ModelState.AddModelError(nameof(obj.Name), L["Name must be between 2 and 100 characters"]);
                return View(existing);
            }

            if (userService.Update(existing.UserId, obj.Name, obj.RoleId))
            {
                Flash("success", "User updated");
                return RedirectToAction("AllUser");
            }

            Flash("danger", "Update failed");
            return View(existing);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var user = userService.Get(id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        public IActionResult Delete(int id, string Decision)
        {
            if (Decision != "Yes")
                return RedirectToAction("AllUser");

            var picture = userService.Get(id)?.AvatarPath;
            if (id == CurrentUserId)
                Flash("danger", "You cannot delete your own account.");
            else if (userService.Delete(id))
            {
                mediaService.DeleteAvatarIfUnused(picture);
                Flash("success", "User deleted.");
            }
            else if (userService.Get(id) == null)
                Flash("danger", "User not found");
            else
                Flash("danger", "This user has written stories and cannot be deleted.");

            return RedirectToAction("AllUser");
        }
    }
}
