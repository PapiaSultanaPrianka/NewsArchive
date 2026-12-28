using Microsoft.AspNetCore.Mvc.Testing;

namespace NewsArchive.Tests.Integration
{
    internal static class TestSite
    {
        public static string NewEmail(string prefix) => $"{prefix}{Guid.NewGuid():N}@example.test";

        public static HttpClient Client(WebApplicationFactory<Program> app)
        {
            return app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        }

        public static int UserId(string email) => (int)AppFactory.Scalar("SELECT UserId FROM Users WHERE Email = @e", ("@e", email))!;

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
