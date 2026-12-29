using System.Net;
using BLL;
using BLL.DTOs;
using BLL.Interfaces;
using DAL.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NewsArchive.Tests.Support;
using static NewsArchive.Tests.Integration.TestSite;

namespace NewsArchive.Tests.Integration
{
    [Collection("app")]
    public sealed class ProfilePictureTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("meridian-test-").FullName;
        private readonly WebApplicationFactory<Program> app;

        public ProfilePictureTests(AppFactory factory)
        {
            app = factory.WithWebHostBuilder(b => b.UseWebRoot(root));
        }

        public void Dispose()
        {
            app.Dispose();
            Directory.Delete(root, true);
        }

        private string[] Files() =>
            Directory.Exists(Path.Combine(root, "uploads")) ? Directory.GetFiles(Path.Combine(root, "uploads"), "*", SearchOption.AllDirectories) : [];

        private static string? Stored(int userId) => AppFactory.Scalar("SELECT AvatarPath FROM Users WHERE UserId = @id", ("@id", userId)) as string;

        private static async Task<HttpResponseMessage> Upload(HttpClient client, byte[] bytes, string? token = null) =>
            await client.PostAsync("/Avatar/Upload", new MultipartFormDataContent
            {
                { new ByteArrayContent(bytes), "photo", "../../photo.svg" },
                { new StringContent(token ?? await Token(client, "/")), "__RequestVerificationToken" }
            });

        [Fact]
        public async Task Two_uploads_at_once_leave_one_file()
        {
            var reader = await NewAccount(app);
            var token = await Token(reader.Client, "/");

            for (var round = 0; round < 5; round++)
                await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => Task.Run(() => Upload(reader.Client, TestImages.Png(), token))));

            Assert.EndsWith(Path.GetFileName(Assert.Single(Files())), Stored(reader.UserId));
        }

        [Fact]
        public async Task Deleting_a_user_deletes_the_picture_file()
        {
            var admin = await NewAccount(app, AppRoles.Admin);
            var reader = await NewAccount(app);
            await Upload(reader.Client, TestImages.Png());
            Assert.Single(Files());

            await Post(admin.Client, "/Admin/Delete", new() { ["id"] = reader.UserId.ToString(), ["Decision"] = "Yes" });

            Assert.Empty(Files());
        }

        [Fact]
        public async Task A_picture_that_is_being_read_can_still_be_replaced()
        {
            var reader = await NewAccount(app);
            await Upload(reader.Client, TestImages.Png());
            var first = Stored(reader.UserId);
            using var reading = new FileStream(Assert.Single(Files()), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

            var response = await Upload(reader.Client, TestImages.Png());

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.NotEqual(first, Stored(reader.UserId));
        }

        private sealed class BrokenStream : MemoryStream
        {
            private bool started;

            public override int Read(Span<byte> buffer)
            {
                if (started) throw new IOException("The disk is full.");
                started = true;
                buffer[..10].Fill(1);
                return 10;
            }

            public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));

            public override void CopyTo(Stream destination, int bufferSize)
            {
                destination.Write(new byte[10]);
                destination.Flush();
                throw new IOException("The disk is full.");
            }
        }

        [Fact]
        public void A_failed_save_leaves_no_half_file()
        {
            var storage = app.Services.GetRequiredService<IFileStorage>();

            Assert.Throws<IOException>(() => storage.Save(new BrokenStream(), "uploads/avatars/a.png"));

            Assert.Empty(Files());
        }

        [Fact]
        public async Task A_name_that_starts_with_an_emoji_gets_a_whole_first_letter()
        {
            var reader = await NewAccount(app);
            await Post(reader.Client, "/Member/Profile", new() { ["Name"] = "😀 Reader" });

            Assert.Contains("&#x1F600;</span>", await reader.Client.GetStringAsync("/Member/Profile"));
        }

        [Theory]
        [InlineData("http://localhost/Member/Profile?culture=bn", "/Auth/Login?returnUrl=%2FMember%2FProfile%3Fculture%3Dbn")]
        [InlineData("http://elsewhere.test/Member/Profile", "/Auth/Login")]
        [InlineData(null, "/Auth/Login")]
        public async Task After_the_session_ends_a_button_leads_back_to_its_page(string? page, string expected)
        {
            var client = Client(app);
            var request = new HttpRequestMessage(HttpMethod.Post, "/Avatar/Remove");
            if (page != null) request.Headers.Referrer = new Uri(page);

            Assert.Equal(expected, (await client.SendAsync(request)).Headers.Location!.OriginalString);
        }

        [Fact]
        public async Task An_upload_without_an_antiforgery_token_is_refused()
        {
            var reader = await NewAccount(app);

            Assert.Equal(HttpStatusCode.BadRequest, (await Upload(reader.Client, TestImages.Png(), "none")).StatusCode);
            Assert.Empty(Files());
        }
    }
}
