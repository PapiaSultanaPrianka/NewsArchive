using System.Globalization;
using System.Net.Mail;
using System.Text;
using BLL.Email;
using Microsoft.Extensions.Options;

namespace NewsArchive.Email
{
    public sealed partial class OutboxEmailSender : IEmailSender
    {
        private readonly EmailOptions options;
        private readonly string folder;
        private readonly ILogger<OutboxEmailSender> logger;

        public OutboxEmailSender(IOptions<EmailOptions> options, IWebHostEnvironment environment, ILogger<OutboxEmailSender> logger)
        {
            this.options = options.Value;
            this.logger = logger;
            folder = Path.Combine(environment.ContentRootPath,
                string.IsNullOrWhiteSpace(this.options.OutboxFolder) ? EmailOptions.DefaultOutboxFolder : this.options.OutboxFolder);
        }

        public bool IsEnabled => true;

        public async Task<bool> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            if (!MailAddress.TryCreate(message.To, out _) || message.Subject.AsSpan().ContainsAny('\r', '\n'))
            {
                LogRejected(message.Category);
                return false;
            }

            var name = $"{DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture)}-{message.Category}-{Guid.NewGuid():N}.txt";
            var content = new StringBuilder()
                .Append("From: ").Append(options.FromName).Append(" <").Append(options.FromAddress).AppendLine(">")
                .Append("To: ").AppendLine(message.To)
                .Append("Subject: ").AppendLine(message.Subject)
                .AppendLine()
                .AppendLine(message.TextBody)
                .ToString();

            try
            {
                Directory.CreateDirectory(folder);
                await File.WriteAllTextAsync(Path.Combine(folder, name), content, Encoding.UTF8, cancellationToken);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                LogFailed(ex, message.Category);
                return false;
            }

            if (logger.IsEnabled(LogLevel.Information))
                LogWritten(message.Category, Mask(message.To));
            return true;
        }

        private static string Mask(string email)
        {
            var at = email.IndexOf('@');
            return at <= 1 ? "***" : email[0] + "***" + email[at..];
        }

        [LoggerMessage(Level = LogLevel.Information, Message = "Email ({Category}) for {Recipient} written to the outbox")]
        private partial void LogWritten(string category, string recipient);

        [LoggerMessage(Level = LogLevel.Warning, Message = "Email ({Category}) not written: invalid recipient address or subject")]
        private partial void LogRejected(string category);

        [LoggerMessage(Level = LogLevel.Error, Message = "Email ({Category}) could not be written to the outbox")]
        private partial void LogFailed(Exception exception, string category);
    }
}
