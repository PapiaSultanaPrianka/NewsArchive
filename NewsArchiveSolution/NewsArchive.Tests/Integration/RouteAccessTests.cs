using System.Reflection;
using BLL;
using Microsoft.AspNetCore.Mvc;
using NewsArchive.Controllers;
using NewsArchive.Filters;
using static NewsArchive.Tests.Integration.TestSite;

namespace NewsArchive.Tests.Integration
{
    [Collection("app")]
    public class RouteAccessTests
    {
        private const string Admins = "1";
        private const string Members = "2,3";
        private const string SignedIn = "1,2,3";
        private readonly AppFactory factory;

        public RouteAccessTests(AppFactory factory)
        {
            this.factory = factory;
        }

        private static readonly (string Method, string Path, string Allowed)[] Routes =
        {
            ("GET", "/Admin/AllUser", Admins),
            ("POST", "/Admin/AllUser", Admins),
            ("GET", "/Admin/Create", Admins),
            ("POST", "/Admin/Create", Admins),
            ("GET", "/Admin/Edit/987654321", Admins),
            ("POST", "/Admin/Edit", Admins),
            ("GET", "/Admin/Delete/987654321", Admins),
            ("POST", "/Admin/Delete/987654321", Admins),
            ("GET", "/Admin/Profile", Admins),
            ("POST", "/Admin/Profile", Admins),
            ("GET", "/Admin/ChangePassword", Admins),
            ("POST", "/Admin/ChangePassword", Admins),
            ("GET", "/Member/Profile", Members),
            ("POST", "/Member/Profile", Members),
            ("GET", "/Member/ChangePassword", Members),
            ("POST", "/Member/ChangePassword", Members),
            ("POST", "/Avatar/Upload", SignedIn),
            ("POST", "/Avatar/Remove", SignedIn),
            ("GET", "/bookmarks", SignedIn),
            ("POST", "/bookmarks/toggle", SignedIn),
            ("GET", "/history", SignedIn),
            ("POST", "/history/remove", SignedIn),
            ("POST", "/history/clear", SignedIn)
        };

        [Fact]
        public async Task Protected_pages_refuse_visitors_and_wrong_roles()
        {
            foreach (var role in new[] { 0, AppRoles.Admin, AppRoles.Reader, AppRoles.Author })
            {
                var client = role == 0 ? Client(factory) : (await NewAccount(factory, role)).Client;
                foreach (var route in Routes)
                {
                    var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(route.Method), route.Path));
                    var target = response.Headers.Location?.OriginalString ?? string.Empty;
                    if (role == 0)
                        Assert.True(target.Contains("/Auth/Login"), $"visitor {route}: {response.StatusCode} {target}");
                    else
                        Assert.True(target.Contains("/Auth/AccessDenied") == !route.Allowed.Contains(role.ToString()), $"role {role} {route}: {response.StatusCode} {target}");
                }
            }
        }

        private static IEnumerable<MethodInfo> Actions() => typeof(AppController).Assembly.GetTypes()
            .Where(t => typeof(Controller).IsAssignableFrom(t) && !t.IsAbstract)
            .SelectMany(t => t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly));

        private static bool IsProtected(MethodInfo action) =>
            action.IsDefined(typeof(CustomAuthorize)) || action.DeclaringType!.IsDefined(typeof(CustomAuthorize));

        [Fact]
        public void Only_reading_sign_in_and_error_pages_are_open()
        {
            var open = Actions().Where(a => !IsProtected(a)).Select(a => a.DeclaringType!.Name).Distinct().Order();

            Assert.Equal(new[] { "ArticleController", "AuthController", "PagesController" }, open);
        }

        [Fact]
        public void Every_protected_action_is_in_the_route_table()
        {
            Assert.Equal(Actions().Count(IsProtected), Routes.Length);
        }

        [Theory]
        [InlineData("/Admin")]
        [InlineData("/Member")]
        [InlineData("/search")]
        [InlineData("/search/suggest?q=a")]
        [InlineData("/trending")]
        [InlineData("/breaking-news")]
        [InlineData("/archive")]
        [InlineData("/tags")]
        [InlineData("/Category")]
        [InlineData("/authors")]
        [InlineData("/rss.xml")]
        [InlineData("/sitemap.xml")]
        [InlineData("/newsletter/confirm")]
        [InlineData("/swagger")]
        [InlineData("/api/articles")]
        [InlineData("/Article/Create")]
        [InlineData("/Admin/PendingArticles")]
        [InlineData("/Admin/Comments")]
        [InlineData("/Admin/Audit")]
        public async Task Addresses_outside_this_version_are_not_found(string path)
        {
            Assert.Equal(System.Net.HttpStatusCode.NotFound, (await Client(factory).GetAsync(path)).StatusCode);
        }
    }
}
