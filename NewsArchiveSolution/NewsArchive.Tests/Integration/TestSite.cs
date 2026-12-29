using System.Net;
using System.Text.RegularExpressions;
using BLL;
using Microsoft.AspNetCore.Mvc.Testing;

namespace NewsArchive.Tests.Integration
{
    internal static partial class TestSite
    {
        public const string Password = "Test@Pass123";

        public sealed record Account(HttpClient Client, int UserId, string Email);

        [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
        private static partial Regex FormToken();

        public static string NewEmail(string prefix = "t") => $"{prefix}{Guid.NewGuid():N}@example.test";

        public static HttpClient Client(WebApplicationFactory<Program> app, string? ip = null)
        {
            var client = app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            client.DefaultRequestHeaders.Add(AppFactory.IpHeader, ip ?? $"10.{Random.Shared.Next(256)}.{Random.Shared.Next(256)}.{Random.Shared.Next(1, 255)}");
            return client;
        }

        public static async Task<string> Token(HttpClient client, string page) =>
            FormToken().Match(await client.GetStringAsync(page)).Groups[1].Value;

        public static async Task<HttpResponseMessage> Post(HttpClient client, string path, Dictionary<string, string> fields, string page = "/")
        {
            fields["__RequestVerificationToken"] = await Token(client, page);
            return await client.PostAsync(path, new FormUrlEncodedContent(fields));
        }

        public static Task<HttpResponseMessage> Register(HttpClient client, string email, string password = Password) =>
            Post(client, "/Auth/Create", new()
            {
                ["Name"] = "Test User",
                ["Email"] = email,
                ["PasswordHash"] = password,
                ["ConfPassword"] = password,
                ["RoleId"] = AppRoles.Reader.ToString()
            }, "/Auth/Create");

        public static Task<HttpResponseMessage> SignIn(HttpClient client, string email, string password = Password) =>
            Post(client, "/Auth/Login", new() { ["Email"] = email, ["Password"] = password }, "/Auth/Login");

        public static int UserId(string email) => (int)AppFactory.Scalar("SELECT UserId FROM Users WHERE Email = @e", ("@e", email))!;

        public static async Task<Account> NewAccount(WebApplicationFactory<Program> app, int roleId = AppRoles.Reader)
        {
            var email = NewEmail();
            var client = Client(app);
            Assert.Equal(HttpStatusCode.Redirect, (await Register(client, email)).StatusCode);
            AppFactory.Execute("UPDATE Users SET RoleId = @role WHERE Email = @e", ("@role", roleId), ("@e", email));
            Assert.Equal(HttpStatusCode.Redirect, (await SignIn(client, email)).StatusCode);
            return new Account(client, UserId(email), email);
        }

        public static int Story(string title, string language = "en", int status = 3, string content = "The harbour lights are working again.", int? authorId = null, string? imagePath = null)
        {
            if (authorId == null)
            {
                var email = NewEmail("author");
                AppFactory.Execute("INSERT INTO Users (Name, Email, PasswordHash, RoleId, CreatedAt) VALUES (N'Story Author', @e, 'x', 3, GETDATE())", ("@e", email));
                authorId = UserId(email);
            }
            return (int)AppFactory.Scalar("""
                DECLARE @section int;
                INSERT INTO Categories (Name, NameBn) VALUES (@name, N'নদীবন্দর');
                SET @section = SCOPE_IDENTITY();
                INSERT INTO Articles (Title, Slug, Summary, Content, PublishDate, CategoryId, AuthorId, StatusId, LanguageCode, ImagePath)
                VALUES (@title, N'harbour-lights', N'Lights along the river harbour.', @content, GETDATE(), @section, @author, @status, @language, @image);
                SELECT CAST(SCOPE_IDENTITY() AS int);
                """, ("@name", "Section " + Guid.NewGuid().ToString("N")[..12]), ("@title", title), ("@content", content),
                ("@author", authorId.Value), ("@status", status), ("@language", language), ("@image", (object?)imagePath ?? DBNull.Value))!;
        }
    }
}
