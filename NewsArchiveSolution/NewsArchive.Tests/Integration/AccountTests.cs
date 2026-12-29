using System.Net;
using BLL;
using DAL.EF.Tables;
using DAL.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NewsArchive.Auth;
using static NewsArchive.Tests.Integration.TestSite;

namespace NewsArchive.Tests.Integration
{
    [Collection("app")]
    public class AccountTests
    {
        private readonly AppFactory factory;

        public AccountTests(AppFactory factory)
        {
            this.factory = factory;
        }

        [Fact]
        public async Task Forms_without_an_antiforgery_token_are_rejected()
        {
            var response = await Client(factory).PostAsync("/Auth/Login", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Email"] = "admin@test.local",
                ["Password"] = Password
            }));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Pages_send_security_headers()
        {
            var response = await Client(factory).GetAsync("/Auth/Login");

            Assert.Contains("script-src 'self'", response.Headers.GetValues("Content-Security-Policy").Single());
            Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
            Assert.Equal("SAMEORIGIN", response.Headers.GetValues("X-Frame-Options").Single());
            Assert.True(response.Headers.CacheControl!.NoStore);
        }

        [Fact]
        public async Task Outside_development_https_is_required()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseEnvironment("Production"));
            var client = app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://news.example.test") });

            var response = await client.GetAsync("/Auth/Login");

            Assert.True(response.Headers.Contains("Strict-Transport-Security"));
            Assert.Contains("secure", response.Headers.GetValues("Set-Cookie").First(c => c.StartsWith("Meridian.Antiforgery", StringComparison.Ordinal)));
        }

        [Fact]
        public async Task Outside_development_http_is_sent_to_https()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseEnvironment("Production").UseSetting("https_port", "443"));
            var client = app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("http://news.example.test") });

            var response = await client.GetAsync("/Auth/Login");

            Assert.Equal(HttpStatusCode.TemporaryRedirect, response.StatusCode);
            Assert.Equal("https://news.example.test/Auth/Login", response.Headers.Location!.OriginalString);
        }

        [Fact]
        public async Task A_visitor_registers_signs_in_and_signs_out()
        {
            var reader = await NewAccount(factory);
            Assert.Contains("action=\"/Auth/Logout\"", await reader.Client.GetStringAsync("/"));

            await Post(reader.Client, "/Auth/Logout", new());

            Assert.DoesNotContain("action=\"/Auth/Logout\"", await reader.Client.GetStringAsync("/"));
        }

        [Fact]
        public async Task Registration_always_creates_a_reader()
        {
            var email = NewEmail();
            await Post(Client(factory), "/Auth/Create", new()
            {
                ["Name"] = "Would-be Admin",
                ["Email"] = email,
                ["PasswordHash"] = Password,
                ["ConfPassword"] = Password,
                ["RoleId"] = AppRoles.Admin.ToString()
            }, "/Auth/Create");

            Assert.Equal(AppRoles.Reader, (int)AppFactory.Scalar("SELECT RoleId FROM Users WHERE Email = @e", ("@e", email))!);
        }

        [Theory]
        [InlineData("en", "Email already exists.")]
        [InlineData("bn", "এই ইমেইল দিয়ে আগেই অ্যাকাউন্ট খোলা হয়েছে।")]
        public async Task A_taken_email_is_refused_on_the_form(string language, string message)
        {
            var reader = await NewAccount(factory);
            var client = Client(factory);
            await client.GetAsync("/?lang=" + language);

            var response = await Register(client, " " + reader.Email.ToUpperInvariant() + " ");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains(message, await response.Content.ReadAsStringAsync());
            Assert.Equal(1, (int)AppFactory.Scalar("SELECT COUNT(*) FROM Users WHERE Email = @e", ("@e", reader.Email))!);
        }

        [Theory]
        [InlineData("/Auth/Create", "en", "Email must be at most 150 characters")]
        [InlineData("/Auth/Create", "bn", "ইমেইল ১৫০ অক্ষরের বেশি হতে পারবে না")]
        [InlineData("/Auth/Login", "en", "Email must be at most 150 characters")]
        public async Task A_too_long_email_gets_a_message_on_the_form(string page, string language, string message)
        {
            var client = Client(factory);
            await client.GetAsync("/?lang=" + language);
            var email = new string('a', 150) + "@example.test";

            var response = page == "/Auth/Login" ? await SignIn(client, email) : await Register(client, email);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains(message, await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task A_signed_in_visitor_is_sent_away_from_the_guest_pages()
        {
            var reader = await NewAccount(factory);

            Assert.Equal("/", (await reader.Client.GetAsync("/Auth/Login")).Headers.Location!.OriginalString);
            Assert.Equal("/", (await reader.Client.GetAsync("/Auth/Create")).Headers.Location!.OriginalString);
        }

        [Theory]
        [InlineData("/news/7?lang=bn", "/news/7?lang=bn")]
        [InlineData("/news/7/নদী", "/news/7/%E0%A6%A8%E0%A6%A6%E0%A7%80")]
        [InlineData("/news/7/%E0%A6%A8%E0%A6%A6%E0%A7%80", "/news/7/%E0%A6%A8%E0%A6%A6%E0%A7%80")]
        [InlineData("https://evil.test/", "/")]
        [InlineData("//evil.test", "/")]
        [InlineData("/\\evil.test", "/")]
        public async Task Sign_in_returns_only_to_an_address_on_this_site(string returnUrl, string expected)
        {
            using var app = factory.WithWebHostBuilder(_ => { });
            app.UseKestrel(0);
            app.StartServer();
            using var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { BaseAddress = app.ClientOptions.BaseAddress };
            var email = NewEmail();
            await Register(client, email);

            var response = await Post(client, "/Auth/Login?returnUrl=" + Uri.EscapeDataString(returnUrl), new() { ["Email"] = email, ["Password"] = Password }, "/Auth/Login");

            Assert.Equal(expected, response.Headers.Location!.OriginalString);
        }

        [Fact]
        public async Task Another_spelling_that_the_database_treats_as_equal_does_not_sign_in()
        {
            var reader = await NewAccount(factory);

            Assert.Equal(HttpStatusCode.Redirect, (await SignIn(Client(factory), " " + reader.Email.ToUpperInvariant() + " ")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await SignIn(Client(factory), "\uFF54" + reader.Email[1..])).StatusCode);
        }

        [Theory]
        [InlineData("DELETE FROM Users WHERE UserId = @id")]
        [InlineData("UPDATE Users SET RoleId = 3 WHERE UserId = @id")]
        [InlineData("UPDATE Users SET PasswordHash = 'x' WHERE UserId = @id")]
        public async Task A_removed_or_changed_account_is_signed_out(string change)
        {
            var reader = await NewAccount(factory);
            Assert.Contains("action=\"/Auth/Logout\"", await reader.Client.GetStringAsync("/"));

            AppFactory.Execute(change, ("@id", reader.UserId));

            Assert.DoesNotContain("action=\"/Auth/Logout\"", await reader.Client.GetStringAsync("/"));
        }

        [Fact]
        public async Task Two_registrations_for_one_email_at_once_create_exactly_one_account()
        {
            var email = NewEmail("dup");

            var responses = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => Register(Client(factory), email)));

            Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Redirect);
            Assert.Equal(1, (int)AppFactory.Scalar("SELECT COUNT(*) FROM Users WHERE Email = @e", ("@e", email))!);
        }

        [Fact]
        public void A_duplicate_insert_returns_false_and_the_repository_keeps_working()
        {
            var email = NewEmail("dup");
            User NewUser() => new() { Name = "Twin", Email = email, PasswordHash = "x", RoleId = AppRoles.Reader, CreatedAt = SiteClock.Now };
            using var scope = factory.Services.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IDataAccessFactory>().GetUserRepository();

            Assert.True(repo.Create(NewUser()));
            Assert.False(repo.Create(NewUser()));
            Assert.NotNull(repo.GetByEmail(email));
        }

        [Fact]
        public async Task Twelve_parallel_wrong_passwords_get_five_checks_and_then_the_account_is_locked()
        {
            var victim = await NewAccount(factory);
            var attacker = Client(factory, $"10.250.{Random.Shared.Next(256)}.{Random.Shared.Next(1, 255)}");
            var token = await Token(attacker, "/Auth/Login");
            async Task<string> Attempt(string password)
            {
                var response = await attacker.PostAsync("/Auth/Login", new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["Email"] = victim.Email,
                    ["Password"] = password,
                    ["__RequestVerificationToken"] = token
                }));
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                return await response.Content.ReadAsStringAsync();
            }

            var pages = await Task.WhenAll(Enumerable.Range(0, 12).Select(_ => Attempt("Wrong@Pass1")));

            Assert.Equal(LoginThrottle.MaxFailures, pages.Count(p => p.Contains("Invalid username/email or password")));
            Assert.Equal(12 - LoginThrottle.MaxFailures, pages.Count(p => p.Contains("Too many failed attempts")));
            Assert.Contains("Too many failed attempts", await Attempt(Password));
        }

        [Fact]
        public async Task One_address_cannot_post_account_forms_without_limit()
        {
            var client = Client(factory, $"10.251.{Random.Shared.Next(256)}.{Random.Shared.Next(1, 255)}");

            var codes = new List<HttpStatusCode>();
            for (var i = 0; i <= RateLimits.AccountPerMinute; i++)
                codes.Add((await client.PostAsync("/Auth/Login", null)).StatusCode);

            Assert.Equal(HttpStatusCode.TooManyRequests, codes[^1]);
            Assert.DoesNotContain(HttpStatusCode.TooManyRequests, codes.Take(RateLimits.AccountPerMinute));
        }

        [Fact]
        public void The_lockout_is_one_instance_for_the_whole_app()
        {
            using var first = factory.Services.CreateScope();
            using var second = factory.Services.CreateScope();

            Assert.Same(first.ServiceProvider.GetRequiredService<LoginThrottle>(), second.ServiceProvider.GetRequiredService<LoginThrottle>());
        }
    }
}
