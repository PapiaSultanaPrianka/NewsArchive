# The Meridian Newsfolio

The starting structure of a news site built with ASP.NET Core MVC on .NET 10, Entity Framework Core and SQL Server, in three layers. It holds the project setup and a home page.

## Structure

| Folder | Holds |
|---|---|
| `NewsArchiveSolution/NewsArchive` | Web project: controllers, views, settings |
| `NewsArchiveSolution/BLL` | Business logic layer |
| `NewsArchiveSolution/DAL` | Data access layer: the database context |
| `NewsArchiveSolution/NewsArchive.Tests` | Tests |

The web project uses the BLL, and the BLL uses the DAL.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (installed with Visual Studio). The connection string is `ConnectionStrings:DbConn` in `NewsArchiveSolution/NewsArchive/appsettings.json`. The home page opens without a database.

## Run

- **Visual Studio:** open `NewsArchiveSolution/NewsArchiveSolution.slnx`, pick the **http** profile and press **F5**.
- **Command line:**

```bash
cd NewsArchiveSolution
dotnet run --project NewsArchive --launch-profile http
```

The site opens at `http://localhost:5096`.

## Test

```bash
cd NewsArchiveSolution
dotnet test
```
