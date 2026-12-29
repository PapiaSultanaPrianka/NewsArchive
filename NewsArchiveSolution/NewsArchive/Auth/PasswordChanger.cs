using System.Globalization;
using BLL.DTOs;
using BLL.Interfaces;

namespace NewsArchive.Auth
{
    public class PasswordChanger
    {
        public const string ResetSessionKey = "PwdReset:VerifiedUntil";
        public static readonly TimeSpan ResetWindow = TimeSpan.FromMinutes(10);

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

        public static void MarkResetVerified(ISession session, int userId)
        {
            session.SetString(ResetSessionKey, $"{userId}|" + DateTime.UtcNow.Add(ResetWindow).ToString("o", CultureInfo.InvariantCulture));
        }

        public static bool IsResetVerified(ISession session, int userId)
        {
            var parts = session.GetString(ResetSessionKey)?.Split('|');
            return parts?.Length == 2
                && parts[0] == userId.ToString(CultureInfo.InvariantCulture)
                && DateTime.TryParse(parts[1], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var until)
                && DateTime.UtcNow <= until;
        }

        public Outcome Change(ISession session, int userId, string? email, ChangePasswordDTO form)
        {
            if (!IsResetVerified(session, userId))
            {
                var check = throttle.Attempt(email, () => authService.VerifyPassword(userId, form.CurrentPassword));
                if (check == LoginThrottle.Outcome.Locked) return Outcome.Locked;
                if (check == LoginThrottle.Outcome.Failed) return Outcome.WrongCurrentPassword;
            }

            if (!authService.ChangePassword(userId, form.PasswordHash)) return Outcome.Failed;

            session.Remove(ResetSessionKey);
            throttle.Reset(email);
            return Outcome.Changed;
        }
    }
}
