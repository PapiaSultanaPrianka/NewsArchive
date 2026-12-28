using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace NewsArchive.Tests
{
    public class HomePageTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> factory;

        public HomePageTests(WebApplicationFactory<Program> factory)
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
