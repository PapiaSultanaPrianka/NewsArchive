using System.Net;
using NewsArchive.Tests.Integration;

namespace NewsArchive.Tests
{
    [Collection("app")]
    public class HomePageTests
    {
        private readonly AppFactory factory;

        public HomePageTests(AppFactory factory)
        {
            this.factory = factory;
        }

        [Fact]
        public async Task The_home_page_opens()
        {
            var response = await factory.CreateClient().GetAsync("/");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("The Meridian Newsfolio", await response.Content.ReadAsStringAsync());
        }
    }
}
