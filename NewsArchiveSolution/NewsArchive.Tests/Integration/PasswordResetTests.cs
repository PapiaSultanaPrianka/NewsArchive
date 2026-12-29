using System.Diagnostics;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using static NewsArchive.Tests.Integration.TestSite;

namespace NewsArchive.Tests.Integration
{
    [Collection("app")]
    public sealed class PasswordResetTests : IDisposable
    {
        private readonly string outbox = Directory.CreateTempSubdirectory("meridian-test-").FullName;
        private readonly WebApplicationFactory<Program> app;

        public PasswordResetTests(AppFactory factory)
        {
            app = factory.WithWebHostBuilder(b => b.UseSetting("Email:OutboxFolder", outbox));
        }

        public void Dispose()
        {
            app.Dispose();
            Directory.Delete(outbox, true);
        }

        private static Task<HttpResponseMessage> Ask(HttpClient client, string email) =>
            Post(client, "/Auth/ForgetPassword", new() { ["email"] = email }, "/Auth/ForgetPassword");

        private static Task<HttpResponseMessage> Verify(HttpClient client, string email, string code) =>
            Post(client, "/Auth/VerifyOtp", new() { ["email"] = email, ["otp"] = code }, "/Auth/ForgetPassword");

        private static Task<HttpResponseMessage> SetPassword(HttpClient client) =>
            Post(client, "/Member/ChangePassword", new() { ["PasswordHash"] = "Brand@New99", ["ConfPassword"] = "Brand@New99" });

        private string LastCode() =>
            Regex.Match(File.ReadAllText(Directory.GetFiles(outbox).Order().Last()), @"\b\d{6}\b").Value;

        private static string Wrong(string code) => code == "111111" ? "222222" : "111111";

        private static async Task<string> Message(HttpClient client, HttpResponseMessage response)
        {
            if (response.StatusCode == HttpStatusCode.Redirect) response = await client.GetAsync(response.Headers.Location);
            var html = await response.Content.ReadAsStringAsync();
            return Regex.Match(html, "class=\"alert[^>]*>(.*?)</div>", RegexOptions.Singleline).Groups[1].Value.Trim();
        }

        [Fact]
        public async Task A_new_code_replaces_the_old_one()
        {
            var reader = await NewAccount(app);
            var client = Client(app);
            await Ask(client, reader.Email);
            var old = LastCode();
            await Ask(client, reader.Email);
            var current = LastCode();

            if (old != current)
                Assert.DoesNotContain("ChangePassword", (await Verify(client, reader.Email, old)).Headers.Location?.OriginalString ?? "");
            Assert.Contains("/Member/ChangePassword", (await Verify(client, reader.Email, current)).Headers.Location!.OriginalString);
        }

        [Fact]
        public async Task A_code_works_only_for_its_own_account()
        {
            var first = await NewAccount(app);
            var second = await NewAccount(app);
            var client = Client(app);
            await Ask(client, second.Email);
            var other = LastCode();
            await Ask(client, first.Email);
            if (LastCode() == other) return;

            Assert.DoesNotContain("ChangePassword", (await Verify(client, first.Email, other)).Headers.Location?.OriginalString ?? "");
        }

        [Fact]
        public async Task Another_spelling_of_the_email_does_not_give_more_codes()
        {
            var reader = await NewAccount(app);
            var wide = (char)(reader.Email[0] + 0xFEE0) + reader.Email[1..];

            for (var i = 0; i < 3; i++) await Ask(Client(app), reader.Email);
            await Ask(Client(app), wide);

            Assert.Equal(3, Directory.GetFiles(outbox).Length);
        }

        [Fact]
        public async Task A_wrong_code_gives_the_same_answer_with_and_without_an_account()
        {
            var reader = await NewAccount(app);
            var client = Client(app);
            await Ask(client, reader.Email);
            var wrong = Wrong(LastCode());

            var unknown = await Message(client, await Verify(client, NewEmail("nobody"), wrong));
            Assert.NotEmpty(unknown);
            for (var i = 0; i < 6; i++)
                Assert.Equal(unknown, await Message(client, await Verify(client, reader.Email, wrong)));
        }

        [Fact]
        public async Task Asking_for_a_code_takes_as_long_without_an_account()
        {
            var client = Client(app);
            var token = await Token(client, "/Auth/ForgetPassword");
            var clock = Stopwatch.StartNew();

            await client.PostAsync("/Auth/ForgetPassword", new FormUrlEncodedContent(new Dictionary<string, string> { ["email"] = NewEmail("nobody"), ["__RequestVerificationToken"] = token }));

            Assert.True(clock.ElapsedMilliseconds >= 450, $"answered after {clock.ElapsedMilliseconds} ms");
        }

        [Fact]
        public async Task The_page_does_not_promise_a_code_when_sending_is_off()
        {
            var reader = await NewAccount(app);
            using var production = app.WithWebHostBuilder(b => b.UseEnvironment("Production"));
            var client = production.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://news.example.test") });
            var token = await Token(client, "/Auth/Login");

            foreach (var email in new[] { reader.Email, NewEmail("nobody") })
            {
                var response = await client.PostAsync("/Auth/ForgetPassword", new FormUrlEncodedContent(new Dictionary<string, string> { ["email"] = email, ["__RequestVerificationToken"] = token }));

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.Contains("this site cannot send email", await response.Content.ReadAsStringAsync());
            }
            Assert.Contains("this site cannot send email", await client.GetStringAsync("/Auth/ForgetPassword"));
        }

        [Fact]
        public async Task A_locked_out_reader_can_still_set_a_new_password_with_the_code()
        {
            var reader = await NewAccount(app);
            var client = Client(app);
            for (var i = 0; i < 5; i++) await SignIn(client, reader.Email, "Wrong@Pass1");
            await Ask(client, reader.Email);
            await Verify(client, reader.Email, LastCode());

            Assert.Contains("/Member/Profile", (await SetPassword(client)).Headers.Location?.OriginalString ?? "refused");
            Assert.Equal(HttpStatusCode.Redirect, (await SignIn(Client(app), reader.Email, "Brand@New99")).StatusCode);
        }

        [Fact]
        public async Task A_confirmed_code_counts_only_for_the_account_it_was_sent_to()
        {
            var first = await NewAccount(app);
            var second = await NewAccount(app);
            var client = Client(app);
            await Ask(client, first.Email);
            await Verify(client, first.Email, LastCode());
            await Post(client, "/Auth/Login", new() { ["Email"] = second.Email, ["Password"] = Password });

            var response = await SetPassword(client);

            Assert.Contains("Your current password is not correct.", await response.Content.ReadAsStringAsync());
            Assert.Equal(HttpStatusCode.Redirect, (await SignIn(Client(app), second.Email)).StatusCode);
        }

        [Fact]
        public async Task The_code_page_without_an_email_goes_back_to_the_first_step()
        {
            var client = Client(app);

            Assert.Equal("/Auth/ForgetPassword", (await client.GetAsync("/Auth/VerifyOtp")).Headers.Location?.OriginalString);
            Assert.Equal("/Auth/ForgetPassword", (await Verify(client, "", "123456")).Headers.Location?.OriginalString);
        }

        [Fact]
        public async Task A_code_for_a_deleted_account_does_nothing()
        {
            var reader = await NewAccount(app);
            var client = Client(app);
            await Ask(client, reader.Email);
            AppFactory.Execute("DELETE FROM Users WHERE UserId = @id", ("@id", reader.UserId));

            Assert.DoesNotContain("ChangePassword", (await Verify(client, reader.Email, LastCode())).Headers.Location?.OriginalString ?? "");
        }
    }
}
