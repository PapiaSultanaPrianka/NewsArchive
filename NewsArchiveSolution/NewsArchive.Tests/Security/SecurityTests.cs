using System.Net;
using System.Text.Json;
using BLL.DTOs;
using BLL.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using NewsArchive.Auth;
using NewsArchive.Content;
using NewsArchive.Tests.Support;
using static NewsArchive.Auth.PasswordResetStore;

namespace NewsArchive.Tests.Security
{
    public class SecurityTests
    {
        private static MemoryCache Cache() => new(new MemoryCacheOptions());

        private static HttpContextAccessor Http(string ip)
        {
            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = IPAddress.Parse(ip);
            return new HttpContextAccessor { HttpContext = context };
        }

        private static string WrongCode(string code) => code == "111111" ? "222222" : "111111";

        [Fact]
        public void Login_lock_applies_to_one_email_from_one_address()
        {
            var http = Http("10.0.0.1");
            var throttle = new LoginThrottle(Cache(), http);
            for (var i = 0; i < LoginThrottle.MaxFailures; i++)
                Assert.Equal(LoginThrottle.Outcome.Failed, throttle.Attempt(" Admin@Site.test", () => false));

            Assert.True(throttle.IsLocked("admin@site.test"));
            Assert.Equal(LoginThrottle.Outcome.Locked, throttle.Attempt("admin@site.test", () => true));
            http.HttpContext!.Connection.RemoteIpAddress = IPAddress.Parse("10.0.0.2");
            Assert.False(throttle.IsLocked("admin@site.test"));
        }

        [Fact]
        public async Task Twenty_simultaneous_wrong_passwords_get_at_most_five_checks()
        {
            var throttle = new LoginThrottle(Cache(), Http("10.0.0.9"));
            using var gate = new ManualResetEventSlim(false);
            var checks = 0;

            var attempts = Enumerable.Range(0, 20).Select(_ => Task.Run(() => throttle.Attempt("victim@site.test", () =>
            {
                Interlocked.Increment(ref checks);
                gate.Wait(TimeSpan.FromSeconds(10));
                return false;
            }))).ToArray();
            while (Volatile.Read(ref checks) < LoginThrottle.MaxFailures && attempts.Count(t => t.IsCompleted) < 20 - LoginThrottle.MaxFailures)
                await Task.Delay(10);
            await Task.Delay(100);
            gate.Set();
            var outcomes = await Task.WhenAll(attempts);

            Assert.Equal(LoginThrottle.MaxFailures, checks);
            Assert.Equal(LoginThrottle.MaxFailures, outcomes.Count(o => o == LoginThrottle.Outcome.Failed));
            Assert.Equal(20 - LoginThrottle.MaxFailures, outcomes.Count(o => o == LoginThrottle.Outcome.Locked));
            Assert.Equal(LoginThrottle.Outcome.Locked, throttle.Attempt("victim@site.test", () => true));
        }

        [Fact]
        public void A_correct_password_clears_earlier_failures_and_a_crash_does_not_count()
        {
            var throttle = new LoginThrottle(Cache(), Http("10.0.0.3"));
            for (var i = 0; i < LoginThrottle.MaxFailures - 1; i++)
                throttle.Attempt("reader@site.test", () => false);

            Assert.Equal(LoginThrottle.Outcome.Succeeded, throttle.Attempt("reader@site.test", () => true));
            Assert.Throws<InvalidOperationException>(() => throttle.Attempt("reader@site.test", () => throw new InvalidOperationException()));
            for (var i = 0; i < LoginThrottle.MaxFailures - 1; i++)
                Assert.Equal(LoginThrottle.Outcome.Failed, throttle.Attempt("reader@site.test", () => false));
            Assert.False(throttle.IsLocked("reader@site.test"));
        }

        [Fact]
        public void Reset_code_works_once_and_only_when_right()
        {
            var store = new PasswordResetStore(Cache());
            var code = store.Issue(7)!;

            Assert.Equal(VerifyResult.Invalid, store.Verify(7, WrongCode(code)));
            Assert.Equal(VerifyResult.NotRequested, store.Verify(8, code));
            Assert.Equal(VerifyResult.Valid, store.Verify(7, code));
            Assert.Equal(VerifyResult.NotRequested, store.Verify(7, code));
        }

        [Fact]
        public void Reset_code_is_burned_after_too_many_wrong_tries_and_requests_are_limited()
        {
            var store = new PasswordResetStore(Cache());
            var code = store.Issue(7)!;
            for (var i = 1; i < MaxAttempts; i++)
                Assert.Equal(VerifyResult.Invalid, store.Verify(7, WrongCode(code)));

            Assert.Equal(VerifyResult.TooManyAttempts, store.Verify(7, WrongCode(code)));
            Assert.Equal(VerifyResult.NotRequested, store.Verify(7, code));
            for (var i = 1; i < MaxCodesPerWindow; i++)
                Assert.NotNull(store.Issue(7));
            Assert.Null(store.Issue(7));
            Assert.NotNull(store.Issue(8));
        }

        private static (PasswordChanger Changer, Fake<IAuthService> Auth) Changer()
        {
            var (auth, control) = Fake<IAuthService>.Create();
            control.On("VerifyPassword", a => (string?)a[1] == "Old@Pass1")
                   .On("ChangePassword", _ => true);
            return (new PasswordChanger(auth, new LoginThrottle(Cache(), Http("10.0.0.1"))), control);
        }

        private static ChangePasswordDTO Form(string? current) =>
            new() { CurrentPassword = current, PasswordHash = "New@Pass1", ConfPassword = "New@Pass1" };

        [Fact]
        public void Password_change_needs_the_current_password()
        {
            var (changer, auth) = Changer();
            var session = new TestSession();

            Assert.Equal(PasswordChanger.Outcome.WrongCurrentPassword, changer.Change(session, 3, "u@b.test", Form("guess")));
            Assert.Equal(0, auth.CountOf("ChangePassword"));
            Assert.Equal(PasswordChanger.Outcome.Changed, changer.Change(session, 3, "u@b.test", Form("Old@Pass1")));
            Assert.Equal(1, auth.CountOf("ChangePassword"));
        }

        [Fact]
        public void Emailed_code_allows_one_change_without_the_current_password()
        {
            var (changer, auth) = Changer();
            var session = new TestSession();
            PasswordChanger.MarkResetVerified(session, 3);
            Assert.False(PasswordChanger.IsResetVerified(session, 4));

            Assert.Equal(PasswordChanger.Outcome.Changed, changer.Change(session, 3, "u@b.test", Form(null)));
            Assert.Equal(0, auth.CountOf("VerifyPassword"));
            Assert.False(PasswordChanger.IsResetVerified(session, 3));
        }

        [Theory]
        [InlineData("//evil.test/x")]
        [InlineData("/\\evil.test")]
        [InlineData("javascript:alert(1)")]
        [InlineData("data:text/html,x")]
        public void Unsafe_links_are_rejected(string url)
        {
            Assert.False(ArticleRenderer.IsSafeLink(url));
        }

        [Fact]
        public void Markdown_cannot_inject_html_or_scripts()
        {
            var html = ArticleRenderer.Render("<script>alert(1)</script>\n\n[x](javascript:alert(1)) [y](https://example.com)").ToString()!;

            Assert.DoesNotContain("<script", html);
            Assert.DoesNotContain("javascript:", html);
            Assert.Contains("rel=\"nofollow noopener noreferrer\"", html);
        }

        [Fact]
        public void Base_settings_never_publish_demo_logins()
        {
            Assert.True(SettingsAreClean());
        }

        private static string SolutionFolder([System.Runtime.CompilerServices.CallerFilePath] string thisFile = "")
        {
            var dir = new FileInfo(thisFile).Directory;
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "NewsArchive", "appsettings.json")))
                dir = dir.Parent;
            return dir!.FullName;
        }

        private static bool SettingsAreClean()
        {
            using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(SolutionFolder(), "NewsArchive", "appsettings.json")));
            var site = json.RootElement.GetProperty("Site");

            return !site.GetProperty("ShowDemoNotice").GetBoolean() && site.GetProperty("DemoAccounts").GetArrayLength() == 0;
        }

        [Fact]
        public void Sample_accounts_have_their_own_strong_password_hash()
        {
            var root = SolutionFolder();
            using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "NewsArchive", "appsettings.Development.json")));
            var password = json.RootElement.GetProperty("Site").GetProperty("DemoAccounts")[0].GetProperty("Password").GetString()!;
            var users = File.ReadAllLines(Path.Combine(root, "..", "database", "sample-data.sql")).Where(l => l.StartsWith("INSERT INTO [Users]", StringComparison.Ordinal)).ToList();

            var hashes = users.Select(l => System.Text.RegularExpressions.Regex.Match(l, @"'(PBKDF2\$[^']+)'").Groups[1].Value).ToList();

            Assert.Equal(6, users.Count);
            Assert.Equal(6, hashes.Select(h => h.Split('$')[2]).Distinct().Count());
            Assert.All(hashes, h => Assert.True(BLL.Security.PasswordHasher.Verify(password, h, out var weak) && !weak));
        }

        private sealed class TestSession : ISession
        {
            private readonly Dictionary<string, byte[]> store = new();
            public bool IsAvailable => true;
            public string Id => "test";
            public IEnumerable<string> Keys => store.Keys;
            public void Clear() => store.Clear();
            public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
            public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
            public void Remove(string key) => store.Remove(key);
            public void Set(string key, byte[] value) => store[key] = value;
            public bool TryGetValue(string key, out byte[] value) => store.TryGetValue(key, out value!);
        }
    }
}
