using System.Net;
using BLL;
using BLL.Interfaces;
using DAL.EF;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using NewsArchive.Tests.Support;
using static NewsArchive.Tests.Integration.TestSite;

namespace NewsArchive.Tests.Integration
{
    [Collection("app")]
    public class ReadingListTests
    {
        private readonly AppFactory factory;

        public ReadingListTests(AppFactory factory)
        {
            this.factory = factory;
        }

        private static string NewTitle() => "Tide " + Guid.NewGuid().ToString("N");

        private static Task<HttpResponseMessage> Save(HttpClient client, int story, bool save = true, string? returnUrl = null) =>
            Post(client, "/bookmarks/toggle", new() { ["articleId"] = story.ToString(), ["save"] = save ? "true" : "false", ["returnUrl"] = returnUrl ?? "" });

        private static int Rows(string table, int userId) =>
            (int)AppFactory.Scalar($"SELECT COUNT(*) FROM {table} WHERE UserId = @u", ("@u", userId))!;

        private static List<string> Fill(string table, int userId, int count, bool sameMoment = false)
        {
            var author = UserIdOfNewAuthor();
            var titles = new List<string>();
            for (var i = 0; i < count; i++)
            {
                titles.Add(NewTitle());
                var story = Story(titles[i], authorId: author);
                var values = table == "Bookmarks" ? "(UserId, ArticleId, CreatedAt) VALUES (@u, @a, @t)" : "(UserId, ArticleId, LastReadAt, ReadCount) VALUES (@u, @a, @t, 1)";
                AppFactory.Execute($"INSERT INTO {table} {values}", ("@u", userId), ("@a", story), ("@t", new DateTime(2026, 1, 1).AddMinutes(sameMoment ? 0 : i)));
            }
            return titles;
        }

        private static int UserIdOfNewAuthor()
        {
            var email = NewEmail("author");
            AppFactory.Execute("INSERT INTO Users (Name, Email, PasswordHash, RoleId, CreatedAt) VALUES (N'List Author', @e, 'x', 3, GETDATE())", ("@e", email));
            return UserId(email);
        }

        [Theory]
        [InlineData("/bookmarks", "Bookmarks")]
        [InlineData("/history", "ReadingHistory")]
        public async Task A_page_after_the_end_shows_the_last_page(string path, string table)
        {
            var reader = await NewAccount(factory);
            var titles = Fill(table, reader.UserId, 13);

            Assert.DoesNotContain(titles[0], await reader.Client.GetStringAsync(path));
            Assert.Contains(titles[0], await reader.Client.GetStringAsync(path + "?page=2"));
            Assert.Contains(titles[0], await reader.Client.GetStringAsync(path + "?page=999"));
            Assert.Contains(titles[12], await reader.Client.GetStringAsync(path + "?page=-1"));

            AppFactory.Execute($"DELETE FROM {table} WHERE UserId = @u AND ArticleId = (SELECT ArticleId FROM Articles WHERE Title = @t)", ("@u", reader.UserId), ("@t", titles[0]));
            Assert.Contains(titles[1], await reader.Client.GetStringAsync(path + "?page=2"));
        }

        [Theory]
        [InlineData("/bookmarks", "Bookmarks")]
        [InlineData("/history", "ReadingHistory")]
        public async Task Entries_from_the_same_moment_keep_one_order(string path, string table)
        {
            var reader = await NewAccount(factory);
            var titles = Fill(table, reader.UserId, 13, sameMoment: true);

            Assert.DoesNotContain(titles[0], await reader.Client.GetStringAsync(path));
            Assert.Contains(titles[0], await reader.Client.GetStringAsync(path + "?page=2"));
        }

        [Fact]
        public async Task Removing_from_a_later_history_page_stays_on_that_page()
        {
            var reader = await NewAccount(factory);
            var titles = Fill("ReadingHistory", reader.UserId, 14);
            var story = (int)AppFactory.Scalar("SELECT ArticleId FROM Articles WHERE Title = @t", ("@t", titles[0]))!;
            Assert.Contains("name=\"page\" value=\"2\"", await reader.Client.GetStringAsync("/history?page=2"));

            var response = await Post(reader.Client, "/history/remove", new() { ["articleId"] = story.ToString(), ["page"] = "2" });

            Assert.Equal("/history?page=2", response.Headers.Location!.OriginalString);
        }

        [Theory]
        [InlineData("/bookmarks", "Bookmarks")]
        [InlineData("/history", "ReadingHistory")]
        public async Task One_story_is_not_called_stories(string path, string table)
        {
            var reader = await NewAccount(factory);
            Fill(table, reader.UserId, 1);

            Assert.DoesNotContain("1 stories", await reader.Client.GetStringAsync(path));
        }

        [Fact]
        public async Task Saving_in_two_tabs_keeps_the_story_saved()
        {
            var story = Story(NewTitle());
            var reader = await NewAccount(factory);

            await Save(reader.Client, story);
            await Save(reader.Client, story);
            Assert.Equal(1, Rows("Bookmarks", reader.UserId));

            await Save(reader.Client, story, save: false);
            await Save(reader.Client, story, save: false);
            Assert.Equal(0, Rows("Bookmarks", reader.UserId));

            var token = await Token(reader.Client, "/");
            var answers = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(() => reader.Client.PostAsync("/bookmarks/toggle", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["articleId"] = story.ToString(), ["save"] = "true", ["__RequestVerificationToken"] = token
            })))));
            Assert.All(answers, a => Assert.Equal(HttpStatusCode.Redirect, a.StatusCode));
            Assert.Equal(1, Rows("Bookmarks", reader.UserId));
        }

        [Fact]
        public async Task Saving_without_a_script_returns_to_a_story_with_a_bangla_address()
        {
            var story = Story(NewTitle(), "bn");
            AppFactory.Execute("UPDATE Articles SET Slug = N'নদীর-আলো' WHERE ArticleId = @a", ("@a", story));
            var reader = await NewAccount(factory);

            var response = await Save(reader.Client, story, returnUrl: $"/news/{story}/নদীর-আলো?lang=bn");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            var page = await reader.Client.GetAsync(response.Headers.Location);
            Assert.Equal(HttpStatusCode.OK, page.StatusCode);
            var back = System.Text.RegularExpressions.Regex.Match(await page.Content.ReadAsStringAsync(), "name=\"returnUrl\" value=\"([^\"]+)\"").Groups[1].Value;
            Assert.Equal($"/news/{story}/{Uri.EscapeDataString("নদীর-আলো")}?lang=bn", WebUtility.HtmlDecode(back));
        }

        [Fact]
        public async Task A_story_opens_even_when_history_cannot_be_written()
        {
            var title = NewTitle();
            var story = Story(title);
            var (history, control) = Fake<IReadingHistoryService>.Create();
            control.On(nameof(IReadingHistoryService.Record), _ => throw new TimeoutException("The database is busy."));
            using var app = factory.WithWebHostBuilder(b => b.ConfigureTestServices(s => s.AddScoped(_ => history)));
            var reader = await NewAccount(app);

            var response = await reader.Client.GetAsync($"/news/{story}/harbour-lights");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains(title, await response.Content.ReadAsStringAsync());
            Assert.Equal(1, control.CountOf(nameof(IReadingHistoryService.Record)));
        }

        [Fact]
        public async Task Opening_a_story_in_many_tabs_at_once_makes_one_entry()
        {
            var story = Story(NewTitle());
            var reader = await NewAccount(factory);

            var answers = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(() => reader.Client.GetAsync($"/news/{story}/harbour-lights"))));

            Assert.All(answers, a => Assert.Equal(HttpStatusCode.OK, a.StatusCode));
            Assert.Equal(1, Rows("ReadingHistory", reader.UserId));
            Assert.Equal(8, (int)AppFactory.Scalar("SELECT ReadCount FROM ReadingHistory WHERE UserId = @u", ("@u", reader.UserId))!);
        }

        [Fact]
        public async Task Lists_belong_to_one_person()
        {
            var story = Story(NewTitle());
            var first = await NewAccount(factory);
            var second = await NewAccount(factory, AppRoles.Author);
            foreach (var person in new[] { first, second })
            {
                await person.Client.GetAsync($"/news/{story}/harbour-lights");
                await Save(person.Client, story);
            }

            await Save(second.Client, story, save: false);
            await Post(second.Client, "/history/remove", new() { ["articleId"] = story.ToString(), ["userId"] = first.UserId.ToString() });
            await Post(second.Client, "/history/clear", new() { ["userId"] = first.UserId.ToString() });

            Assert.Equal((1, 1), (Rows("Bookmarks", first.UserId), Rows("ReadingHistory", first.UserId)));
            Assert.Equal((0, 0), (Rows("Bookmarks", second.UserId), Rows("ReadingHistory", second.UserId)));
        }

        [Fact]
        public async Task A_story_that_is_unpublished_later_leaves_both_lists()
        {
            var title = NewTitle();
            var story = Story(title);
            var reader = await NewAccount(factory);
            await reader.Client.GetAsync($"/news/{story}/harbour-lights");
            await Save(reader.Client, story);
            Assert.Contains(title, await reader.Client.GetStringAsync("/bookmarks"));

            AppFactory.Execute("UPDATE Articles SET StatusId = @s WHERE ArticleId = @a", ("@s", ArticleStatusIds.Draft), ("@a", story));

            Assert.DoesNotContain(title, await reader.Client.GetStringAsync("/bookmarks"));
            Assert.DoesNotContain(title, await reader.Client.GetStringAsync("/history"));
        }

        [Fact]
        public async Task Lists_are_private_and_change_only_by_a_checked_form()
        {
            var story = Story(NewTitle());
            var reader = await NewAccount(factory);
            await reader.Client.GetAsync($"/news/{story}/harbour-lights");
            await Save(reader.Client, story);

            foreach (var path in new[] { "/bookmarks", "/history" })
            {
                var response = await reader.Client.GetAsync(path);
                Assert.True(response.Headers.CacheControl!.NoStore);
                Assert.Contains("noindex", await response.Content.ReadAsStringAsync());
            }
            foreach (var path in new[] { "/bookmarks/toggle", "/history/remove", "/history/clear" })
            {
                Assert.False((await reader.Client.GetAsync($"{path}?articleId={story}")).IsSuccessStatusCode);
                Assert.Equal(HttpStatusCode.BadRequest, (await reader.Client.PostAsync(path, new FormUrlEncodedContent(new Dictionary<string, string> { ["articleId"] = story.ToString() }))).StatusCode);
            }
            Assert.Equal((1, 1), (Rows("Bookmarks", reader.UserId), Rows("ReadingHistory", reader.UserId)));
        }
    }
}
