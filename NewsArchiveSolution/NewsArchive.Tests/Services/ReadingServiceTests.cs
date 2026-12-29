using BLL.Services;
using DAL.EF.Tables;
using NewsArchive.Tests.Support;

namespace NewsArchive.Tests.Services
{
    public class ReadingServiceTests
    {
        private readonly FakeFactory data = new();

        [Fact]
        public void A_published_story_is_saved_and_a_saved_story_is_removed()
        {
            var service = new BookmarkService(data.Instance, TestServices.Mapper);
            data.Articles.On("IsPublished", _ => true);
            data.Bookmarks.On("Add", _ => true).On("Remove", _ => true);

            Assert.True(service.Toggle(4, 9, out var saved));
            Assert.True(saved);

            data.Bookmarks.On("Exists", _ => true);
            Assert.True(service.Toggle(4, 9, out saved));
            Assert.False(saved);
        }

        [Fact]
        public void Unpublished_stories_and_full_lists_are_refused()
        {
            var service = new BookmarkService(data.Instance, TestServices.Mapper);
            Assert.False(service.Toggle(4, 9, out _));

            data.Articles.On("IsPublished", _ => true);
            data.Bookmarks.On("Count", _ => BookmarkService.MaxBookmarks);
            Assert.False(service.Toggle(4, 9, out _));
            Assert.Equal(0, data.Bookmarks.CountOf("Add"));
        }

        [Fact]
        public void History_records_published_stories_and_trims_only_after_a_new_entry()
        {
            var service = new ReadingHistoryService(data.Instance, TestServices.Mapper);
            service.Record(4, 9);
            Assert.Equal(0, data.History.CountOf("Record"));

            data.Articles.On("IsPublished", _ => true);
            service.Record(4, 9);
            Assert.Equal(0, data.History.CountOf("Trim"));

            data.History.On("Record", _ => true);
            service.Record(4, 9);
            Assert.Contains(data.History.Calls, c => c.Method == "Trim" && (int)c.Args[1]! == ReadingHistoryService.MaxEntries);
        }

        [Fact]
        public void An_unknown_language_reads_the_english_list()
        {
            data.Articles.On("GetPublished", _ => new List<Article> { new() { ArticleId = 5, Title = "River" } });

            var stories = new ArticleService(data.Instance, TestServices.Mapper).GetPublished("fr", 0, 9, out _);

            Assert.Equal("River", Assert.Single(stories).Title);
            var call = Assert.Single(data.Articles.Calls);
            Assert.Equal("en", call.Args[0]);
            Assert.Equal(1, call.Args[1]);
        }
    }
}
