using BLL.Interfaces;
using DAL.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace NewsArchive.Tests.Integration
{
    [Collection("app")]
    public sealed class ImageStorageTests : IDisposable
    {
        private readonly AppFactory factory;
        private readonly string folder = Directory.CreateTempSubdirectory("meridian-test-").FullName;
        private readonly string root;

        public ImageStorageTests(AppFactory factory)
        {
            this.factory = factory;
            root = Directory.CreateDirectory(Path.Combine(folder, "site")).FullName;
            File.WriteAllText(Path.Combine(folder, "secret.txt"), "x");
            File.WriteAllText(Path.Combine(root, "picture.png"), "x");
        }

        public void Dispose() => Directory.Delete(folder, true);

        private static MemoryStream Image() => new(new byte[] { 1, 2, 3 });

        [Fact]
        public void Files_are_only_read_inside_the_root_and_written_under_uploads()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseWebRoot(root));
            var storage = app.Services.GetRequiredService<IFileStorage>();

            storage.Save(Image(), "uploads/a.png");

            Assert.True(storage.Exists("uploads/a.png"));
            Assert.True(storage.Exists("picture.png"));
            Assert.All(new[] { "../secret.txt", Path.Combine(folder, "secret.txt"), "", "uploads", "a\0.png", "missing.png" }, path => Assert.False(storage.Exists(path)));
            Assert.All(new[] { "picture.png", "uploads/../picture.png", "../secret.txt", "uploads-other/a.png" }, path =>
            {
                Assert.Throws<InvalidOperationException>(() => storage.Save(Image(), path));
                Assert.Throws<InvalidOperationException>(() => storage.Delete(path));
            });
            Assert.True(storage.Delete("uploads/a.png"));
            Assert.False(storage.Delete("uploads/a.png"));
        }

        [Fact]
        public void Only_pictures_that_exist_or_are_external_are_available()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseWebRoot(root));
            using var scope = app.Services.CreateScope();
            var media = scope.ServiceProvider.GetRequiredService<IMediaService>();

            Assert.All(new[] { "/picture.png", "~/picture.png", "https://example.test/a.png" }, path => Assert.True(media.IsAvailable(path)));
            Assert.All(new[] { null, " ", "/missing.png", "/../secret.txt" }, path => Assert.False(media.IsAvailable(path)));
        }
    }
}
