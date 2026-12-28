using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace NewsArchive.Tests.Integration
{
    [Collection("app")]
    public class LayoutTests
    {
        private readonly AppFactory factory;

        public LayoutTests(AppFactory factory)
        {
            this.factory = factory;
        }

        [Fact]
        public async Task The_chosen_language_is_remembered()
        {
            var client = factory.CreateClient();
            Assert.Contains("<html lang=\"en\"", await client.GetStringAsync("/"));

            var response = await client.GetAsync("/?lang=bn");

            Assert.Contains("httponly", response.Headers.GetValues("Set-Cookie").Single());
            var html = await client.GetStringAsync("/");
            Assert.Contains("<html lang=\"bn\"", html);
            Assert.Contains("প্রকল্পটি প্রস্তুত এবং চলছে।", html);
        }

        [Theory]
        [InlineData("en", "Page not found")]
        [InlineData("bn", "পাতাটি পাওয়া যায়নি")]
        public async Task A_missing_page_shows_the_error_page_in_the_chosen_language(string language, string title)
        {
            var client = factory.CreateClient();
            await client.GetAsync("/?lang=" + language);

            var response = await client.GetAsync("/no-such-page");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Contains(title, await response.Content.ReadAsStringAsync());
        }

        [Theory]
        [InlineData("en", "bn", "পাতাটি পাওয়া যায়নি")]
        [InlineData("bn", "en", "Page not found")]
        public async Task A_missing_page_uses_the_language_in_its_address(string remembered, string requested, string title)
        {
            var client = factory.CreateClient();
            await client.GetAsync("/?lang=" + remembered);

            var response = await client.GetAsync("/no-such-page?lang=" + requested);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            var html = await response.Content.ReadAsStringAsync();
            Assert.Contains($"<html lang=\"{requested}\"", html);
            Assert.Contains(title, html);
            Assert.Contains($"<html lang=\"{requested}\"", await client.GetStringAsync("/"));
        }

        [Fact]
        public async Task Every_address_in_the_layout_opens()
        {
            var client = factory.CreateClient();
            var html = WebUtility.HtmlDecode(await client.GetStringAsync("/"));
            var addresses = Regex.Matches(html, "(?:href|src)=\"(/[^\"]*)\"").Select(m => m.Groups[1].Value).Distinct().ToList();

            Assert.NotEmpty(addresses);
            foreach (var address in addresses)
                Assert.True((await client.GetAsync(address)).IsSuccessStatusCode, address);
        }

        [Fact]
        public async Task Pages_send_security_headers()
        {
            var response = await factory.CreateClient().GetAsync("/");

            Assert.Contains("script-src 'self'", response.Headers.GetValues("Content-Security-Policy").Single());
            Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
            Assert.Equal("SAMEORIGIN", response.Headers.GetValues("X-Frame-Options").Single());
        }

        [Fact]
        public async Task Outside_development_https_is_required()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseEnvironment("Production").UseSetting("https_port", "443"));
            HttpClient Client(string address) => app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri(address) });

            var secure = await Client("https://news.example.test").GetAsync("/");
            var plain = await Client("http://news.example.test").GetAsync("/?lang=bn");

            Assert.True(secure.Headers.Contains("Strict-Transport-Security"));
            Assert.Equal(HttpStatusCode.TemporaryRedirect, plain.StatusCode);
            Assert.Equal("https://news.example.test/?lang=bn", plain.Headers.Location!.OriginalString);
        }
    }
}
