using BLL;
using BLL.Email;
using Microsoft.Extensions.Options;
using NewsArchive.Seo;

namespace NewsArchive.Email
{
    public class MailComposer
    {
        private readonly SiteOptions site;

        public MailComposer(IOptions<SiteOptions> site)
        {
            this.site = site.Value;
        }

        public EmailMessage PasswordResetCode(string email, string code, string language, TimeSpan validFor)
        {
            string Text(string english, string bangla) => language == AppLanguages.Bangla ? bangla : english;

            var minutes = (int)validFor.TotalMinutes;
            var brand = Text(site.Name, "দ্য মেরিডিয়ান নিউজফোলিও");
            var subject = Text($"Your {site.Name} verification code", "আপনার যাচাইকরণ কোড");
            var line = Text($"Your verification code is {code}. It expires in {minutes} minutes.",
                $"আপনার যাচাইকরণ কোড {code}। কোডটি {minutes} মিনিট পর্যন্ত কাজ করবে।");
            var warning = Text("If you did not ask to reset your password, you can ignore this email. Never share this code.",
                "আপনি পাসওয়ার্ড বদলাতে না চাইলে ইমেইলটি উপেক্ষা করুন। কোডটি কাউকে জানাবেন না।");
            return new EmailMessage(email, subject, $"{brand}\n\n{line}\n\n{warning}", "password-reset");
        }
    }
}
