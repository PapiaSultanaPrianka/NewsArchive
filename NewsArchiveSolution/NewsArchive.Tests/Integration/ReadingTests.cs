using System.Net;
using System.Text.Json;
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
            var author = (await NewAccount(factory)).UserId;
            var oldest = NewTitle();
            Story(oldest, authorId: author);
            for (var i = 0; i < 9; i++) Story(NewTitle(), authorId: author);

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
            Assert.Contains(title, await client.GetStringAsync($"/news/{id}/saved"));
        }

        [Fact]
        public async Task An_unpublished_story_cannot_be_read_saved_or_bookmarked()
        {
            var id = Story(NewTitle(), status: ArticleStatusIds.Draft);
            var reader = await NewAccount(factory);

            Assert.Equal(HttpStatusCode.NotFound, (await reader.Client.GetAsync($"/news/{id}/harbour-lights")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await reader.Client.GetAsync($"/news/{id}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await reader.Client.GetAsync($"/news/{id}/saved")).StatusCode);
            await Post(reader.Client, "/bookmarks/toggle", new() { ["articleId"] = id.ToString() });
            Assert.Equal(0, (int)AppFactory.Scalar("SELECT COUNT(*) FROM Bookmarks WHERE ArticleId = @id", ("@id", id))!);
            Assert.Equal(0, (int)AppFactory.Scalar("SELECT COUNT(*) FROM ReadingHistory WHERE ArticleId = @id", ("@id", id))!);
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
        public async Task A_reader_saves_a_story_and_removes_it_again()
        {
            var title = NewTitle();
            var id = Story(title);
            var reader = await NewAccount(factory);
            Task<HttpResponseMessage> Toggle() => Post(reader.Client, "/bookmarks/toggle", new() { ["articleId"] = id.ToString(), ["returnUrl"] = "//evil.test" });

            var saved = await Toggle();
            Assert.Equal("/bookmarks", saved.Headers.Location!.OriginalString);
            Assert.Contains(title, await reader.Client.GetStringAsync("/bookmarks"));
            Assert.DoesNotContain(title, await (await NewAccount(factory)).Client.GetStringAsync("/bookmarks"));

            await Toggle();
            Assert.DoesNotContain(title, await reader.Client.GetStringAsync("/bookmarks"));
        }

        [Fact]
        public async Task The_bookmark_button_gets_a_json_answer()
        {
            var id = Story(NewTitle());
            var reader = await NewAccount(factory);
            var request = new HttpRequestMessage(HttpMethod.Post, "/bookmarks/toggle")
            {
                Content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["articleId"] = id.ToString(),
                    ["__RequestVerificationToken"] = await Token(reader.Client, "/")
                })
            };
            request.Headers.Accept.ParseAdd("application/json");

            using var json = JsonDocument.Parse(await (await reader.Client.SendAsync(request)).Content.ReadAsStringAsync());

            Assert.True(json.RootElement.GetProperty("saved").GetBoolean());
        }

        [Fact]
        public async Task Reading_history_counts_reads_and_can_be_removed_and_cleared()
        {
            var first = NewTitle();
            var second = NewTitle();
            var firstId = Story(first);
            var secondId = Story(second);
            var reader = await NewAccount(factory);

            await reader.Client.GetAsync($"/news/{firstId}/harbour-lights");
            await reader.Client.GetAsync($"/news/{firstId}/harbour-lights");
            await reader.Client.GetAsync($"/news/{secondId}/harbour-lights");
            var html = await reader.Client.GetStringAsync("/history");
            Assert.Contains(first, html);
            Assert.Contains(second, html);
            Assert.Contains("Read 2 times", html);

            await Post(reader.Client, "/history/remove", new() { ["articleId"] = firstId.ToString() });
            Assert.DoesNotContain(first, await reader.Client.GetStringAsync("/history"));

            await Post(reader.Client, "/history/clear", new());
            Assert.DoesNotContain(second, await reader.Client.GetStringAsync("/history"));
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
            var reader = await NewAccount(factory);
            AppFactory.Execute("UPDATE Users SET AvatarPath = '/uploads/avatars/gone.png' WHERE UserId = @id", ("@id", reader.UserId));
            await Post(reader.Client, "/bookmarks/toggle", new() { ["articleId"] = broken.ToString() });

            var goodStory = await reader.Client.GetStringAsync($"/news/{kept}/harbour-lights");
            var brokenStory = await reader.Client.GetStringAsync($"/news/{broken}/harbour-lights");
            var home = await reader.Client.GetStringAsync("/");

            Assert.Contains($"<img src=\"{real}\"", goodStory);
            Assert.Contains("placeholder-icon", brokenStory);
            Assert.Contains("og-default.png", brokenStory);
            Assert.Contains($"<img src=\"{real}\"", home);
            foreach (var html in new[] { brokenStory, home, await reader.Client.GetStringAsync("/bookmarks"), await reader.Client.GetStringAsync("/history"), await reader.Client.GetStringAsync("/Member/Profile") })
            {
                Assert.DoesNotContain(lost, html);
                Assert.DoesNotContain("gone.png", html);
                Assert.Contains("avatar-initial", html);
            }
        }

        [Fact]
        public async Task The_offline_page_and_its_worker_are_served()
        {
            var client = Client(factory);

            var page = await client.GetStringAsync("/offline.html");
            var worker = await client.GetAsync("/sw.js");
            var files = System.Text.RegularExpressions.Regex.Matches(await worker.Content.ReadAsStringAsync(), "^    \"(/[^\"]+)\"", System.Text.RegularExpressions.RegexOptions.Multiline).Select(m => m.Groups[1].Value).ToList();

            Assert.Contains("You're offline", page);
            Assert.Contains("আপনি অফলাইনে আছেন", page);
            Assert.True(worker.Headers.CacheControl!.NoCache);
            Assert.NotEmpty(files);
            foreach (var file in files)
                Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(file)).StatusCode);
        }

        [Theory]
        [InlineData("en", "bn")]
        [InlineData("bn", "en")]
        public async Task The_saved_copy_writes_the_date_in_the_language_of_the_story(string story, string reader)
        {
            var id = Story(NewTitle(), story);
            AppFactory.Execute("UPDATE Articles SET PublishDate = '2026-03-05' WHERE ArticleId = @id", ("@id", id));
            var client = Client(factory);
            await client.GetAsync("/?lang=" + reader);

            var html = WebUtility.HtmlDecode(await client.GetStringAsync($"/news/{id}/saved"));

            Assert.Contains(new DateTime(2026, 3, 5).ToString("d MMMM yyyy", System.Globalization.CultureInfo.GetCultureInfo(story)), html);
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
