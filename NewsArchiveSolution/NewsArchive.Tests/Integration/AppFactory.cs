using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace NewsArchive.Tests.Integration
{
    public sealed class AppFactory : WebApplicationFactory<Program>
    {
        public static readonly string Connection = Environment.GetEnvironmentVariable("NEWSARCHIVE_TEST_DB")
            ?? @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=NewsArchiveTestDB;Integrated Security=True;TrustServerCertificate=True;";

        public AppFactory()
        {
            Environment.SetEnvironmentVariable("ConnectionStrings__DbConn", Connection);
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
        }
    }

    [CollectionDefinition("app", DisableParallelization = true)]
    public sealed class AppCollection : ICollectionFixture<AppFactory>
    {
    }
}
