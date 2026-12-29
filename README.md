# The Meridian Newsfolio

The starting structure of a news site built with ASP.NET Core MVC on .NET 10, Entity Framework Core and SQL Server, in three layers. It holds the project setup, the database model, the site layout in English and Bangla, the story list, the story pages, registration and sign-in, the profile page with password change and picture, password reset by an emailed code, saved stories, reading history, and user management for admins.

## Structure

| Folder | Holds |
|---|---|
| `NewsArchiveSolution/NewsArchive` | Web project: controllers, views, styles, translations, settings |
| `NewsArchiveSolution/BLL` | Business logic layer, with the contract for email |
| `NewsArchiveSolution/DAL` | Data access layer: the database context, 6 entities, one migration and image storage on disk |
| `NewsArchiveSolution/NewsArchive.Tests` | Tests |

The web project uses the BLL, and the BLL uses the DAL.

Tables: `Roles`, `Users`, `Categories`, `Articles`, `Bookmarks`, `ReadingHistory`.

Factory Method: `AccountNoticeSenderCreator.CreateSender()` makes an outbox sender in Development and a disabled sender everywhere else.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (installed with Visual Studio). The connection string is `ConnectionStrings:DbConn` in `NewsArchiveSolution/NewsArchive/appsettings.json`. In Development the site creates the database and its tables on the first start.

## Run

- **Visual Studio:** open `NewsArchiveSolution/NewsArchiveSolution.slnx`, pick the **http** profile and press **F5**.
- **Command line:**

```bash
cd NewsArchiveSolution
dotnet run --project NewsArchive --launch-profile http
```

The site opens at `http://localhost:5096`.

The **https** profile opens `https://localhost:7240` instead. It needs the .NET development certificate: run `dotnet dev-certs https --trust` once.

The web fonts and icons load from Google Fonts and jsDelivr, so they need an internet connection.

## Email

No real email is sent. In Development each notice, such as a password-reset code, is written as a text file to `NewsArchive/App_Data/outbox`. Everywhere else sending is turned off, so password reset does not work there. The sender name and the folder are set in the `Email` section of `appsettings.json`.

## Test

```bash
cd NewsArchiveSolution
dotnet test
```

The tests use their own database, `NewsArchiveTestDB`, on `(localdb)\MSSQLLocalDB`. Set `NEWSARCHIVE_TEST_DB` to a connection string to use another server.
