using BLL.DTOs;
using BLL.Interfaces;

namespace NewsArchive.Auth
{
    public class PasswordChanger
    {
        private readonly IAuthService authService;
        private readonly LoginThrottle throttle;

        public PasswordChanger(IAuthService authService, LoginThrottle throttle)
        {
            this.authService = authService;
            this.throttle = throttle;
        }

        public enum Outcome
        {
            Changed,
            WrongCurrentPassword,
            Locked,
            Failed
        }

        public Outcome Change(int userId, string? email, ChangePasswordDTO form)
        {
            var check = throttle.Attempt(email, () => authService.VerifyPassword(userId, form.CurrentPassword));
            if (check == LoginThrottle.Outcome.Locked) return Outcome.Locked;
            if (check == LoginThrottle.Outcome.Failed) return Outcome.WrongCurrentPassword;

            return authService.ChangePassword(userId, form.PasswordHash) ? Outcome.Changed : Outcome.Failed;
        }
    }
}
