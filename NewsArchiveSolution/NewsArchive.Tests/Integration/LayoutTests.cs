using System.Net;
using System.Text.RegularExpressions;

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
        public async Task The_language_cookie_is_hidden_from_scripts()
        {
            var response = await factory.CreateClient().GetAsync("/?lang=bn");

            Assert.Contains("httponly", response.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith(".AspNetCore.Culture=", StringComparison.Ordinal)));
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
    }
}
