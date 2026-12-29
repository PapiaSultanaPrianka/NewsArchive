using BLL.Email;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NewsArchive.Email;
using NewsArchive.Seo;

namespace NewsArchive.Tests.Patterns
{
    public sealed class EmailSenderTests : IDisposable
    {
        private static readonly EmailMessage Valid = new("reader@example.com", "Your code", "Text", "account");
        private readonly TestEnvironment environment = new();

        private sealed class TestEnvironment : IWebHostEnvironment
        {
            public string EnvironmentName { get; set; } = "Development";
            public string ApplicationName { get; set; } = "NewsArchive";
            public string ContentRootPath { get; set; } = Path.Combine(Path.GetTempPath(), "meridian-outbox-" + Guid.NewGuid().ToString("N"));
            public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
            public string WebRootPath { get; set; } = string.Empty;
            public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        }

        private string Folder => Path.Combine(environment.ContentRootPath, "outbox");

        private OutboxSenderCreator Outbox(string? folder = "outbox") =>
            new(Options.Create(new EmailOptions { OutboxFolder = folder! }), environment, NullLogger<OutboxEmailSender>.Instance);

        public void Dispose()
        {
            if (Directory.Exists(environment.ContentRootPath)) Directory.Delete(environment.ContentRootPath, true);
        }

        [Fact]
        public void Each_creator_makes_its_own_sender()
        {
            Assert.IsType<OutboxEmailSender>(Outbox().CreateSender());
            Assert.IsType<DisabledEmailSender>(new DisabledSenderCreator().CreateSender());
        }

        [Fact]
        public async Task The_outbox_creator_writes_the_notice_to_a_file()
        {
            Assert.True(await Outbox().SendNoticeAsync(Valid));

            var text = await File.ReadAllTextAsync(Assert.Single(Directory.GetFiles(Folder)));
            Assert.Contains("To: reader@example.com", text);
            Assert.Contains("Subject: Your code", text);
        }

        [Fact]
        public async Task The_disabled_creator_sends_nothing()
        {
            Assert.False(await new DisabledSenderCreator().SendNoticeAsync(Valid));
            Assert.False(await new DisabledEmailSender().SendAsync(Valid));
        }

        [Fact]
        public async Task An_invalid_address_or_an_unusable_folder_returns_false()
        {
            Assert.False(await Outbox().SendNoticeAsync(Valid with { To = "not-an-address" }));
            Assert.False(Directory.Exists(Folder));

            Directory.CreateDirectory(environment.ContentRootPath);
            await File.WriteAllTextAsync(Folder, "a file where the folder should be");
            Assert.False(await Outbox().SendNoticeAsync(Valid));
        }

        [Theory]
        [InlineData("reader@example.com\r\nBcc: other@example.com", "Your code")]
        [InlineData("reader\r\n @example.com", "Your code")]
        [InlineData("reader@example.com\r\n ", "Your code")]
        [InlineData("\"Reader\r\n Bcc: other@example.com\" <reader@example.com>", "Your code")]
        [InlineData("reader@example.com", "Your code\r\nBcc: other@example.com")]
        [InlineData("reader@example.com", "Your code\nBcc: other@example.com")]
        public async Task A_line_break_cannot_add_a_header(string to, string subject)
        {
            Assert.False(await Outbox().SendNoticeAsync(Valid with { To = to, Subject = subject }));
            Assert.False(Directory.Exists(Folder));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task A_missing_folder_setting_uses_the_default_folder(string? setting)
        {
            Assert.True(await Outbox(setting).SendNoticeAsync(Valid));

            Assert.Empty(Directory.GetFiles(environment.ContentRootPath));
            Assert.Single(Directory.GetFiles(Path.Combine(environment.ContentRootPath, "App_Data", "outbox")));
        }

        [Theory]
        [InlineData("out\0box")]
        [InlineData("out<box")]
        [InlineData("Z:/no/such/drive")]
        public async Task A_wrong_folder_setting_returns_false(string setting)
        {
            Assert.False(await Outbox(setting).SendNoticeAsync(Valid));
        }

        [Fact]
        public async Task Notices_sent_at_the_same_moment_get_their_own_files()
        {
            var sent = await Task.WhenAll(Enumerable.Range(0, 50).Select(i => Task.Run(() => Outbox().SendNoticeAsync(Valid with { TextBody = $"আপনার নোটিশ {i}।" }))));

            Assert.All(sent, Assert.True);
            var texts = Directory.GetFiles(Folder).Select(file => File.ReadAllText(file)).ToList();
            Assert.Equal(50, texts.Count);
            Assert.All(Enumerable.Range(0, 50), i => Assert.Single(texts, text => text.Contains($"আপনার নোটিশ {i}।", StringComparison.Ordinal)));
        }

        [Fact]
        public void The_reset_message_is_written_in_the_reader_language()
        {
            var mail = new MailComposer(Options.Create(new SiteOptions()));

            Assert.Contains("123456. It expires in 10 minutes.", mail.PasswordResetCode("r@site.test", "123456", "en", TimeSpan.FromMinutes(10)).TextBody);
            Assert.Contains("যাচাইকরণ কোড 123456", mail.PasswordResetCode("r@site.test", "123456", "bn", TimeSpan.FromMinutes(10)).TextBody);
        }
    }
}
