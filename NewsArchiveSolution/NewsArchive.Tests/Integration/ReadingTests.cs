using System.Net;
using DAL.EF;
using static NewsArchive.Tests.Integration.TestSite;

namespace NewsArchive.Tests.Integration
{
    [Collection("app")]
    public class ReadingTests
    {
        private readonly AppFactory factory;

        public ReadingTests(AppFactory factory)
        {
            this.factory = factory;
        }

        private static string NewTitle() => "Harbour " + Guid.NewGuid().ToString("N");

        [Fact]
        public async Task The_home_page_lists_only_published_stories_of_the_chosen_language()
        {
            var english = NewTitle();
            var bangla = NewTitle();
            var draft = NewTitle();
            Story(english);
            Story(bangla, "bn");
            Story(draft, status: ArticleStatusIds.Draft);

            var englishPage = await Client(factory).GetStringAsync("/");
            var banglaPage = await Client(factory).GetStringAsync("/?lang=bn");

            Assert.Contains(english, englishPage);
            Assert.DoesNotContain(bangla, englishPage);
            Assert.DoesNotContain(draft, englishPage);
            Assert.Contains(bangla, banglaPage);
            Assert.Contains("নদীবন্দর", banglaPage);
            Assert.DoesNotContain(english, banglaPage);
        }

        [Fact]
        public async Task The_chosen_language_is_remembered()
        {
            var client = Client(factory);
            await client.GetAsync("/?lang=bn");

            Assert.Contains("<html lang=\"bn\"", await client.GetStringAsync("/"));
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
        public async Task Older_stories_move_to_the_next_page()
        {
            var oldest = NewTitle();
            Story(oldest);
            for (var i = 0; i < 9; i++) Story(NewTitle());

            var client = Client(factory);
            Assert.DoesNotContain(oldest, await client.GetStringAsync("/"));
            Assert.Contains(oldest, await client.GetStringAsync("/?page=2"));
        }

        [Theory]
        [InlineData("en", "Latest news – page {0}", "No stories published yet")]
        [InlineData("bn", "সর্বশেষ সংবাদ – পাতা {0}", "এখনো কোনো সংবাদ প্রকাশিত হয়নি")]
        public async Task A_page_number_past_the_end_shows_the_last_page(string language, string title, string emptyMessage)
        {
            for (var i = 0; i < 10; i++) Story(NewTitle(), language);
            var total = (int)AppFactory.Scalar("SELECT COUNT(*) FROM Articles WHERE StatusId = 3 AND LanguageCode = @language", ("@language", language))!;
            var last = (total + 8) / 9;
            var oldest = (string)AppFactory.Scalar("SELECT TOP 1 Title FROM Articles WHERE StatusId = 3 AND LanguageCode = @language ORDER BY PublishDate, ArticleId", ("@language", language))!;

            var html = WebUtility.HtmlDecode(await Client(factory).GetStringAsync($"/?page=999&lang={language}"));

            Assert.Contains(oldest, html);
            Assert.Contains(string.Format(title, last), html);
            Assert.Contains($"aria-current=\"page\">{last}</a>", html);
            Assert.Matches($"<link rel=\"canonical\" href=\"[^\"]*/\\?page={last}[\"&]", html);
            Assert.DoesNotContain(emptyMessage, html);
        }

        [Fact]
        public async Task A_story_opens_at_its_canonical_address()
        {
            var title = NewTitle();
            var id = Story(title);
            var client = Client(factory);

            var moved = await client.GetAsync($"/news/{id}");
            Assert.Equal(HttpStatusCode.MovedPermanently, moved.StatusCode);
            Assert.Equal($"/news/{id}/harbour-lights", moved.Headers.Location!.OriginalString);

            var html = await client.GetStringAsync($"/news/{id}/harbour-lights");
            Assert.Contains(title, html);
            Assert.Contains("Story Author", html);
            Assert.Contains("Section ", html);
        }

        [Fact]
        public async Task An_unpublished_story_cannot_be_read()
        {
            var id = Story(NewTitle(), status: ArticleStatusIds.Draft);
            var client = Client(factory);

            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/news/{id}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/news/{id}/harbour-lights")).StatusCode);
        }

        [Fact]
        public async Task Story_pages_never_render_scripts_from_markdown()
        {
            var id = Story(NewTitle(), content: "<script>alert(1)</script>\n\n[bad](javascript:alert(1)) and [odd](//evil.test/x) links.");

            var html = await Client(factory).GetStringAsync($"/news/{id}/harbour-lights");

            Assert.DoesNotContain("<script>alert", html);
            Assert.DoesNotContain("javascript:alert", html);
            Assert.DoesNotContain("href=\"//evil.test", html);
        }

        [Fact]
        public async Task A_missing_picture_file_shows_the_placeholder()
        {
            const string real = "/images/brand/icon-192.png";
            const string lost = "/images/articles/no-such-file.jpg";
            var withFile = NewTitle();
            var withoutFile = NewTitle();
            var kept = Story(withFile, imagePath: real);
            var broken = Story(withoutFile, imagePath: lost);
            var client = Client(factory);

            var goodStory = await client.GetStringAsync($"/news/{kept}/harbour-lights");
            var brokenStory = await client.GetStringAsync($"/news/{broken}/harbour-lights");
            var home = await client.GetStringAsync("/");

            Assert.Contains($"<img src=\"{real}\"", goodStory);
            Assert.Contains("avatar-initial", brokenStory);
            Assert.Contains("og-default.png", brokenStory);
            Assert.Contains($"<img src=\"{real}\"", home);
            foreach (var html in new[] { brokenStory, home })
            {
                Assert.DoesNotContain(lost, html);
                Assert.Contains("placeholder-icon", html);
            }
        }

        [Theory]
        [InlineData("/error/0")]
        [InlineData("/error/200")]
        [InlineData("/error/1000")]
        public async Task An_error_address_without_an_error_code_is_not_found(string address)
        {
            Assert.Equal(HttpStatusCode.NotFound, (await factory.CreateClient().GetAsync(address)).StatusCode);
        }

        [Fact]
        public async Task An_unreadable_form_keeps_the_status_code_of_the_error()
        {
            async Task<HttpStatusCode> Send(string form) =>
                (await factory.CreateClient().PostAsync("/no-such-page", new StringContent(form, System.Text.Encoding.UTF8, "application/x-www-form-urlencoded"))).StatusCode;

            var expected = await Send("Name=ab");

            Assert.InRange((int)expected, 400, 499);
            Assert.Equal(expected, await Send("Name=a%00b"));
        }

        [Fact]
        public async Task Health_reports_a_reachable_database()
        {
            Assert.Equal("Healthy", await Client(factory).GetStringAsync("/health"));
        }
    }
}
