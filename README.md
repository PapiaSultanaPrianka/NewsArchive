# The Meridian Newsfolio

**News Preserved. Stories Rediscovered.** · **সংবাদ সংরক্ষিত, গল্পের নতুন আবিষ্কার।**

A bilingual (English and Bangla) news site built with ASP.NET Core MVC on .NET 10, Entity Framework Core and SQL Server, in three layers (UI → BLL → DAL).

This is Part 1 of the project: reading stories, accounts and roles, saved stories and reading history.

## Features

- **Reading:** English and Bangla lists of published stories with paging, story pages with section label, author and picture (a placeholder when the file is missing), a language switch, light and dark themes, and offline reading: copies of the last 20 stories you opened, and an offline page for everything else
- **Accounts:** register, sign in, sign out, password reset by emailed code, profile with picture, password change
- **Roles:** Reader, Author and Admin, checked on the server; the admin page adds, edits, searches and deletes users. An Author has the same pages as a Reader
- **Saved stories** (`/bookmarks`) and **reading history** (`/history`) with remove and clear
- **Security:** PBKDF2 password hashes, sign-in lockout, rate limits, CSRF protection, HTTPS with HSTS outside Development, a strict Content Security Policy and safe Markdown

## Structure

| Folder | Holds |
|---|---|
| `NewsArchiveSolution/DAL` | Database context, 6 entities, one migration, repositories, image storage on disk |
| `NewsArchiveSolution/BLL` | Services, DTOs, password hashing, the contract for email |
| `NewsArchiveSolution/NewsArchive` | MVC controllers, views, sign-in, email outbox, translations |
| `NewsArchiveSolution/NewsArchive.Tests` | Unit and integration tests |
| `database` | Sample data script |

Tables: `Roles`, `Users`, `Categories`, `Articles`, `Bookmarks`, `ReadingHistory`. An article has status 1 (draft) or 3 (published), and only published ones can be read.

Factory Method: `AccountNoticeSenderCreator.CreateSender()` makes an outbox sender in Development and a disabled sender everywhere else.

## Getting started

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and SQL Server LocalDB (installed with Visual Studio).

### 1. Run

- **Visual Studio:** open `NewsArchiveSolution/NewsArchiveSolution.slnx`, pick the **http** profile and press **F5**.
- **Command line:**

```bash
cd NewsArchiveSolution
dotnet run --project NewsArchive --launch-profile http
```

The site opens at `http://localhost:5096`. In Development it creates the database `NewsArchiveDB` and its tables on the first start.

The **https** profile opens `https://localhost:7240` instead. It needs the .NET development certificate: run `dotnet dev-certs https --trust` once.

The web fonts and icons load from Google Fonts and jsDelivr, so they need an internet connection.

To use another server, change `ConnectionStrings:DbConn` in `NewsArchiveSolution/NewsArchive/appsettings.json` or set the environment variable `ConnectionStrings__DbConn`.

### 2. Sample content

After the first start, from the folder that holds this file:

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d NewsArchiveDB -f 65001 -i database/sample-data.sql
```

`-f 65001` keeps the Bangla text intact. In SQL Server Management Studio, open the file, pick `NewsArchiveDB` and press **Execute**. The script **replaces** all users, sections, stories, bookmarks and history in that database with 6 users, 11 sections, 22 published stories (12 English, 10 Bangla), 14 bookmarks and 30 history entries.

| Email | Role |
|---|---|
| `admin@meridiannewsfolio.local` | Admin |
| `farhana@meridiannewsfolio.local`, `tanvir@meridiannewsfolio.local` | Author |
| `nusrat@meridiannewsfolio.local`, `imran@meridiannewsfolio.local`, `sadia@meridiannewsfolio.local` | Reader |

All sample accounts use the password `Meridian@2026`. In Development the sign-in page has a button for one account of each role. The stories and people are fictional, and the story pictures and sample profile pictures are AI-generated.

### 3. Tests

```bash
cd NewsArchiveSolution
dotnet test NewsArchive.Tests --collect "XPlat Code Coverage"
```

The integration tests use their own database, `NewsArchiveTestDB`, on `(localdb)\MSSQLLocalDB`. Set `NEWSARCHIVE_TEST_DB` to a connection string to use another server.

## Email

No real email is sent. In Development each message, such as a password-reset code, is written as a text file to `NewsArchive/App_Data/outbox`. Everywhere else sending is turned off, so password reset does not work on a public host until a real sender is added.

## Configuration

| Setting | Purpose |
|---|---|
| `Site:Name`, `Site:Tagline`, `Site:Description`, `Site:DefaultImage` | Brand text and the default share picture |
| `Site:BaseUrl` | Public address used in canonical and share links |
| `Site:TimeZone` | Time zone of every stored and shown time |
| `Site:ShowDemoNotice`, `Site:DemoAccounts` | Sample-content banner and demo sign-in buttons (set only in `appsettings.Development.json`) |
| `Email:FromAddress`, `Email:FromName`, `Email:OutboxFolder` | Sender name and outbox folder |
| `Hosting:KnownProxies`, `Hosting:TrustAllProxies` | Proxies whose forwarded headers are trusted |
| `Database:MigrateOnStartup` | Apply migrations on startup outside Development |

Before going live: change or remove the sample accounts, set `Site:BaseUrl`, and serve the site over HTTPS.

AutoMapper 14.0.0 has published security advisories (build warning NU1903); every mapping has a depth limit.

## License

No license has been chosen yet. All rights reserved by the author.
