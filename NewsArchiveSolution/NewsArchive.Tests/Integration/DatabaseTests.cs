using DAL.EF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace NewsArchive.Tests.Integration
{
    [Collection("app")]
    public class DatabaseTests
    {
        private readonly AppFactory factory;

        public DatabaseTests(AppFactory factory)
        {
            this.factory = factory;
        }

        [Fact]
        public void The_first_start_creates_the_tables_and_the_roles()
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<NewsArchiveDbContext>();

            var tables = db.Database.SqlQueryRaw<string>("SELECT name AS Value FROM sys.tables WHERE name <> '__EFMigrationsHistory'").ToList();

            Assert.Equal(new[] { "Articles", "Bookmarks", "Categories", "ReadingHistory", "Roles", "Users" }, tables.Order());
            Assert.Equal(new[] { "Admin", "Reader", "Author" }, db.Roles.OrderBy(r => r.Id).Select(r => r.RoleName).ToList());
        }

        [Fact]
        public void The_migration_matches_the_model()
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<NewsArchiveDbContext>();

            Assert.False(db.Database.HasPendingModelChanges());
            Assert.Empty(db.Database.GetPendingMigrations());
        }

        [Fact]
        public async Task Health_reports_a_reachable_database()
        {
            Assert.Equal("Healthy", await factory.CreateClient().GetStringAsync("/health"));
        }
    }
}
