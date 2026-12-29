using BLL.Email;
using Microsoft.Extensions.Options;

namespace NewsArchive.Email
{
    public abstract class AccountNoticeSenderCreator
    {
        public abstract IEmailSender CreateSender();

        public async Task<bool> SendNoticeAsync(EmailMessage notice, CancellationToken cancellationToken = default)
        {
            var sender = CreateSender();
            return sender.IsEnabled && await sender.SendAsync(notice, cancellationToken);
        }
    }

    public sealed class OutboxSenderCreator : AccountNoticeSenderCreator
    {
        private readonly IOptions<EmailOptions> options;
        private readonly IWebHostEnvironment environment;
        private readonly ILogger<OutboxEmailSender> logger;

        public OutboxSenderCreator(IOptions<EmailOptions> options, IWebHostEnvironment environment, ILogger<OutboxEmailSender> logger)
        {
            this.options = options;
            this.environment = environment;
            this.logger = logger;
        }

        public override IEmailSender CreateSender() => new OutboxEmailSender(options, environment, logger);
    }

    public sealed class DisabledSenderCreator : AccountNoticeSenderCreator
    {
        public override IEmailSender CreateSender() => new DisabledEmailSender();
    }
}
