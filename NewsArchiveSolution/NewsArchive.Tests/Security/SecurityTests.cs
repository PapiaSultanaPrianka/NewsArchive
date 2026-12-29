using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using NewsArchive.Auth;
using NewsArchive.Content;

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
    }
}
