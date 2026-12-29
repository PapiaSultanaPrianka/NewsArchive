using System.Net;
using System.Text.RegularExpressions;
using BLL;
using BLL.Interfaces;
using BLL.Services;
using DAL.EF.Tables;
using DAL.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using NewsArchive.Auth;
using NewsArchive.Tests.Support;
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
        public async Task A_password_change_needs_the_current_password()
        {
            var reader = await NewAccount(factory);

            var wrong = await Post(reader.Client, "/Member/ChangePassword", new() { ["CurrentPassword"] = "Wrong@Pass1", ["PasswordHash"] = "Brand@New99", ["ConfPassword"] = "Brand@New99" });

            Assert.Contains("Your current password is not correct.", await wrong.Content.ReadAsStringAsync());
            Assert.Equal(HttpStatusCode.Redirect, (await SignIn(Client(factory), reader.Email)).StatusCode);
        }

        [Fact]
        public async Task A_member_changes_only_their_own_name()
        {
            var reader = await NewAccount(factory);
            var other = await NewAccount(factory);

            var saved = await Post(reader.Client, "/Member/Profile", new()
            {
                ["Name"] = "  নাদিয়া রহমান  ",
                ["UserId"] = other.UserId.ToString(),
                ["Email"] = other.Email,
                ["RoleId"] = AppRoles.Admin.ToString()
            });

            Assert.Contains("/Member/Profile", saved.Headers.Location!.OriginalString);
            string Row(int id) => (string)AppFactory.Scalar("SELECT CONCAT(Name, '|', Email, '|', RoleId) FROM Users WHERE UserId = @id", ("@id", id))!;
            Assert.Equal($"নাদিয়া রহমান|{reader.Email}|{AppRoles.Reader}", Row(reader.UserId));
            Assert.Equal($"Test User|{other.Email}|{AppRoles.Reader}", Row(other.UserId));
            Assert.Contains("value=\"নাদিয়া রহমান\"", await reader.Client.GetStringAsync("/Member/Profile"));
        }

        [Fact]
        public async Task A_name_outside_the_limits_is_not_saved()
        {
            var reader = await NewAccount(factory);

            foreach (var name in new[] { "", "   ", " R ", new string('n', 101) })
                Assert.Equal(HttpStatusCode.OK, (await Post(reader.Client, "/Member/Profile", new() { ["Name"] = name })).StatusCode);

            Assert.Equal("Test User", AppFactory.Scalar("SELECT Name FROM Users WHERE UserId = @id", ("@id", reader.UserId)));
        }

        [Theory]
        [InlineData("/Member/Profile", AppRoles.Author, AppRoles.Reader)]
        public async Task Saving_a_name_never_brings_back_an_old_role(string page, int oldRole, int newRole)
        {
            using var app = factory.WithWebHostBuilder(b => b.ConfigureTestServices(services => services.AddScoped(provider =>
            {
                var real = ActivatorUtilities.CreateInstance<UserService>(provider);
                var (users, control) = Fake<IUserService>.Create();
                foreach (var method in typeof(IUserService).GetMethods())
                    control.On(method.Name, args => method.Invoke(real, args));
                control.On(nameof(IUserService.Get), args =>
                {
                    var user = real.Get((int)args[0]!);
                    AppFactory.Execute("UPDATE Users SET RoleId = @role WHERE UserId = @id", ("@role", newRole), ("@id", args[0]!));
                    return user;
                });
                return users;
            })));
            var member = await NewAccount(app, oldRole);

            await Post(member.Client, page, new() { ["Name"] = "Renamed" });

            Assert.Equal("Renamed|" + newRole, AppFactory.Scalar("SELECT CONCAT(Name, '|', RoleId) FROM Users WHERE UserId = @id", ("@id", member.UserId)));
        }

        [Fact]
        public async Task A_new_password_signs_out_other_devices_only()
        {
            var reader = await NewAccount(factory);
            var phone = Client(factory);
            await SignIn(phone, reader.Email);

            var changed = await Post(reader.Client, "/Member/ChangePassword", new() { ["CurrentPassword"] = Password, ["PasswordHash"] = "Brand@New99", ["ConfPassword"] = "Brand@New99" });

            Assert.Contains("/Member/Profile", changed.Headers.Location!.OriginalString);
            Assert.Equal(HttpStatusCode.OK, (await reader.Client.GetAsync("/Member/Profile")).StatusCode);
            Assert.Contains("/Auth/Login", (await phone.GetAsync("/Member/Profile")).Headers.Location!.OriginalString);
            Assert.Equal(HttpStatusCode.OK, (await SignIn(Client(factory), reader.Email)).StatusCode);
            Assert.Equal(HttpStatusCode.Redirect, (await SignIn(Client(factory), reader.Email, "Brand@New99")).StatusCode);
        }

        [Fact]
        public async Task Weak_or_unconfirmed_new_passwords_are_refused()
        {
            var reader = await NewAccount(factory);

            foreach (var (password, confirm) in new[] { ("short1", "short1"), ("onlyletters", "onlyletters"), ("12345678", "12345678"), ("Brand@New99", "Brand@New98"), ("", "") })
                Assert.Equal(HttpStatusCode.OK, (await Post(reader.Client, "/Member/ChangePassword", new() { ["CurrentPassword"] = Password, ["PasswordHash"] = password, ["ConfPassword"] = confirm })).StatusCode);

            Assert.Equal(HttpStatusCode.Redirect, (await SignIn(Client(factory), reader.Email)).StatusCode);
        }

        [Fact]
        public async Task Tries_at_the_current_password_are_limited()
        {
            var reader = await NewAccount(factory);
            Task<HttpResponseMessage> Change(string current) => Post(reader.Client, "/Member/ChangePassword", new() { ["CurrentPassword"] = current, ["PasswordHash"] = "Brand@New99", ["ConfPassword"] = "Brand@New99" });

            for (var i = 0; i < LoginThrottle.MaxFailures; i++)
                Assert.Contains("Your current password is not correct.", await (await Change("Wrong@Pass" + i)).Content.ReadAsStringAsync());

            Assert.Contains("Too many failed attempts.", await (await Change(Password)).Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task An_empty_current_password_gets_a_bangla_message()
        {
            var reader = await NewAccount(factory);

            var html = await reader.Client.GetStringAsync("/Member/ChangePassword?lang=bn");

            Assert.Contains("data-val-required=\"পাসওয়ার্ড প্রয়োজন\"", Regex.Match(html, "<input[^>]*name=\"CurrentPassword\"[^>]*>").Value);
        }

        [Theory]
        [InlineData(AppRoles.Admin)]
        [InlineData(AppRoles.Author)]
        [InlineData(AppRoles.Reader)]
        public async Task The_account_menu_is_a_button_and_every_link_in_it_opens(int role)
        {
            var member = await NewAccount(factory, role);
            var html = await member.Client.GetStringAsync("/");

            Assert.Matches("<button type=\"button\" class=\"nav-link dropdown-toggle\"", html);
            foreach (Match link in Regex.Matches(html, "class=\"dropdown-item\" href=\"([^\"]+)\""))
                Assert.Equal(HttpStatusCode.OK, (await member.Client.GetAsync(link.Groups[1].Value)).StatusCode);
        }

        [Theory]
        [InlineData(AppRoles.Reader, "/Member/Profile", "Profile")]
        [InlineData(AppRoles.Reader, "/Member/ChangePassword", "Change password")]
        public async Task Account_pages_have_their_own_title_and_stay_out_of_search(int role, string page, string title)
        {
            var member = await NewAccount(factory, role);

            var html = await member.Client.GetStringAsync(page);

            Assert.Contains("<title>" + title, html);
            Assert.Contains("noindex", html);
        }

        [Fact]
        public async Task Profile_pages_are_not_kept_by_the_browser()
        {
            var reader = await NewAccount(factory);

            Assert.True((await reader.Client.GetAsync("/Member/Profile")).Headers.CacheControl!.NoStore);
            Assert.True((await reader.Client.GetAsync("/Member/ChangePassword")).Headers.CacheControl!.NoStore);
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
