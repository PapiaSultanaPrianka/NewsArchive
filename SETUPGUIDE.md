# Setup guide

How to get The Meridian Newsfolio running on your own Windows PC. Follow the steps in order. The downloads are the slow part.

- **Steps 1 to 7** work with what is on the `main` branch today: the project setup and a home page.
- **Step 8** is only for later, when Prianka's part (accounts, articles, bookmarks, history) is in the branch you use.

## 1. Install the tools

Everything here is free.

| Tool | Version | Where |
|---|---|---|
| Visual Studio Community | 2026 | https://visualstudio.microsoft.com/downloads/ |
| .NET SDK | 10.0.100 or a later 10.0 | Comes with Visual Studio 2026. Separate download: https://dotnet.microsoft.com/download/dotnet/10.0 |
| SQL Server LocalDB | the one Visual Studio installs | Visual Studio Installer |
| SQL Server Management Studio (SSMS) | 22 | https://learn.microsoft.com/ssms/install/install |
| Git for Windows | current | https://git-scm.com/install/windows |

In the Visual Studio Installer:

1. On the **Workloads** tab, tick **ASP.NET and web development**.
2. On the **Individual components** tab, search for `LocalDB` and make sure **SQL Server Express LocalDB** is ticked. The name may include a year.
3. Press **Install**. Restart the PC if it asks.

SSMS is only for looking at the database and loading sample data. You can skip it until step 8.

## 2. Check the tools

Open a new **Command Prompt** and run these one at a time:

```
dotnet --list-sdks
sqllocaldb info MSSQLLocalDB
git --version
```

You should see an SDK that starts with `10.0`, details of `MSSQLLocalDB`, and a Git version. If a command is "not recognized", that tool is not installed, or the window was open before you installed it. Open a new window and try again.

## 3. Get the code

Pick a short folder outside OneDrive, for example `C:\Projects`.

```
mkdir C:\Projects
cd /d C:\Projects
git clone https://github.com/PapiaSultanaPrianka/NewsArchive.git
cd NewsArchive
```

Downloading needs no GitHub account. Pushing does (step 7).

## 4. Open and run

1. Open `NewsArchive\NewsArchiveSolution\NewsArchiveSolution.slnx` in Visual Studio 2026.
2. Wait for the packages to finish restoring. The first time needs internet.
3. In **Solution Explorer**, right-click the **NewsArchive** project and choose **Set as Startup Project**. Its name turns bold. BLL and DAL are libraries and cannot run.
4. In the toolbar, open the arrow beside the green Run button and pick **http**.
5. Press **F5**.

The browser opens `http://localhost:5096` and shows **The Meridian Newsfolio** and "The project is set up and running." Setup is done.

Press **Shift+F5** to stop the site.

Without Visual Studio, from the `NewsArchive` folder:

```
cd NewsArchiveSolution
dotnet run --project NewsArchive --launch-profile http
```

Press **Ctrl+C** to stop it.

## 5. Database setting

Most people change nothing here. The setting is `ConnectionStrings:DbConn` in `NewsArchiveSolution\NewsArchive\appsettings.json`. It uses `(localdb)\MSSQLLocalDB` and your Windows sign-in, so there is no password.

The setup on `main` has no tables. The home page opens even if LocalDB is not installed, and no database is created yet.

If your PC must use another SQL Server, do not edit and commit `appsettings.json`, because that breaks it for everyone else. Set it on your PC only, then restart Visual Studio:

```
setx ConnectionStrings__DbConn "Data Source=YOUR_SERVER;Initial Catalog=NewsArchiveDB;Integrated Security=True;TrustServerCertificate=True;"
```

## 6. Run the tests

In Visual Studio: **Test > Run All Tests**. Or, from the `NewsArchiveSolution` folder:

```
dotnet test
```

On `main` there is one test, and it should pass.

## 7. Team rules and daily work

### Rules: everyone must follow these

1. **Push only to your own branch.** Never push directly to `dev` or `main`.
2. **Pull from `dev` before you start any work.** Get the latest code first, then write code.
3. **Do not touch another member's branch.** No commits, pushes or merges there.
4. **Only Prianka merges into `dev` and `main`.** Nobody else merges branches on GitHub.

Code moves in one direction: **your branch, then `dev`, then `main`**.

| Member | Branch |
|---|---|
| Papia Sultana Prianka | `PapiaSultanaPrianka` |
| Arpita Mitra Sara | `ArpitaMitraSara` |
| Md Shamiul Basar Tanvir | `MdShamiulBasarTanvir` |

In the commands below, replace `YOUR_BRANCH_NAME` with your branch from this table. Run them inside the `NewsArchive` folder.

### Once per PC

Ask Prianka to add you: on GitHub, **Settings > Collaborators > Add people**. Accept the invitation before you push.

Tell Git who you are. The repository is public, so your commit email is visible to everyone. To keep it private, use the `noreply` address from https://github.com/settings/emails.

```
git config --global user.name "YOUR_GITHUB_USERNAME"
git config --global user.email "YOUR_EMAIL"
```

### Before you start work, every time

```
git switch YOUR_BRANCH_NAME
git status
git pull --no-rebase --no-edit origin dev
```

`git status` should say "nothing to commit". If it lists changes, commit them first. The last command brings the newest `dev` code into your branch. It does not change `dev`.

### After you finish some work

Run the site and the tests first. Then:

```
git status
git add .
git commit -m "Say what you changed"
git push origin YOUR_BRANCH_NAME
```

Check two things in `git status`: the first line must name your branch, and the list must hold only files you meant to change. The first push opens a browser window to sign in to GitHub.

### If the pull reports a conflict

"CONFLICT" means you and someone else changed the same lines.

1. Run `git status`. The files under "Unmerged paths" need fixing.
2. Open each one. Your code is between `<<<<<<<` and `=======`. The `dev` code is between `=======` and `>>>>>>>`.
3. Keep what is right, often both parts, and delete the three marker lines.
4. If the other code is not yours, ask the person who wrote it. Do not just delete it.
5. Build and run the tests, then:

```
git add .
git commit --no-edit
git push origin YOUR_BRANCH_NAME
```

To go back to how it was before the pull, run `git merge --abort`.

Agree with the team before changing files everyone uses, such as `Program.cs` and `NewsArchiveDbContext.cs`. That is where most conflicts happen.

### When your work is ready for `dev`

1. Pull from `dev` once more, run the tests, and push your branch.
2. On GitHub, open **Pull requests > New pull request**.
3. Set **base** to `dev` and **compare** to your branch. GitHub picks `main` as the base at first, so change it.
4. Write what you did, press **Create pull request**, and tell Prianka.
5. Do not press **Merge pull request** yourself.

### Prianka only: merging into `dev`

1. Open the pull request and check that it goes into `dev`.
2. Read the **Files changed** tab.
3. If GitHub reports conflicts, ask the member to pull from `dev`, fix them in their own branch and push again.
4. Press **Merge pull request**, then **Confirm merge**. Do not delete the member's branch.
5. Tell the team, so everyone pulls from `dev` before they continue.

Prianka's own work goes the same way: push to `PapiaSultanaPrianka`, then a pull request into `dev`.

### Prianka only: merging `dev` into `main`

Do this only when `dev` builds, all tests pass and the site opens.

1. Get the latest `dev` and test it:

```
git switch dev
git pull
cd NewsArchiveSolution
dotnet test
dotnet run --project NewsArchive --launch-profile http
```

2. Open the site and check the main pages. Stop it with **Ctrl+C**, then go back to your own branch:

```
cd ..
git switch PapiaSultanaPrianka
```

3. On GitHub, open a new pull request with **base** `main` and **compare** `dev`.
4. Read **Files changed**, press **Merge pull request**, then **Confirm merge**. Do not delete `dev`.

If something fails, do not merge. The member whose code fails fixes it in their own branch and opens a new pull request into `dev`.

## 8. Later: with Prianka's part

**Skip this until that code is in the branch you use.** You can tell by the `database\sample-data.sql` file: if it is missing, that part is not there yet.

### Tables

Press **F5** once. The site creates the `NewsArchiveDB` database and its tables by itself. Do not create them by hand. At this point there are roles but no users or articles.

### Look at the database in SSMS

1. **Server name:** `(localdb)\MSSQLLocalDB`
2. **Authentication:** Windows Authentication
3. Tick **Trust Server Certificate** and press **Connect**.
4. Open **Databases**. If `NewsArchiveDB` is not listed, right-click **Databases** and choose **Refresh**.

### Load the sample data

**Warning:** this script deletes all users, articles, categories, bookmarks and reading history in the database, then adds the samples. Do not run it if you have data you want to keep.

1. Run the site once so the tables exist, then stop it.
2. In SSMS, use **File > Open > File** and pick `database\sample-data.sql`.
3. In the database list in the toolbar, change `master` to **NewsArchiveDB**.
4. Press **Execute**.

### Sign in

Run the site and open the sign-in page. When you run it from Visual Studio, buttons there fill in a demo Admin, Author or Reader account. The demo accounts are described in `README.md`, under "Sample content". They are for your own PC only.

### Tests

These tests need LocalDB. They use their own database, `NewsArchiveTestDB`, and leave `NewsArchiveDB` alone.

### Switching branches

All branches use the same `NewsArchiveDB` on your PC. If two branches have different tables, the site can fail after you switch. To start clean, stop the site, delete `NewsArchiveDB` in SSMS (tick **Close existing connections**), press **F5**, and load the sample data again. This removes everything in your local database.

## Common problems

| What you see | What to do |
|---|---|
| "A project with an Output Type of Class Library cannot be started directly" | BLL or DAL is the startup project. Right-click **NewsArchive** > **Set as Startup Project**. |
| "You are about to install a certificate from a certification authority (CA) claiming to represent: localhost" | Visual Studio wants to trust a certificate for `https://localhost`. The **http** profile does not need it, so you can press **No** and check that **http** is selected. |
| "An Application Control policy has blocked this file" | See **Smart App Control** below. |
| "An element with the same key but a different value already exists" | Press **OK**, close Visual Studio completely, open the solution again and press **F5**. If it comes back, restart the PC. |
| "Could not load file or assembly 'DAL'" | Press **Shift+F5**, then **Build > Clean Solution**, then **Build > Rebuild Solution**. When it shows `0 failed`, press **F5**. If it comes back, check Smart App Control. |
| `NewsArchiveDB` is missing in SSMS | Right-click **Databases** > **Refresh**. On `main` today there is no database, so this is normal. |
| "A compatible .NET SDK was not found" | Install the .NET 10 SDK (step 1), then open a new window. |
| The solution file does not open, or .NET 10 is not supported | Use Visual Studio 2026. This project was not tested with older versions. |
| "Address already in use", or port 5096 is busy | The site is already running somewhere. Stop it with **Shift+F5** or **Ctrl+C**, or close the other window. |
| Cannot connect to `(localdb)\MSSQLLocalDB` | Run `sqllocaldb start MSSQLLocalDB` and try again. |
| "The file is locked" or "being used by another process" during a build | The site is still running. Stop it, then build. |
| Permission denied (403) on `git push` | You are not a collaborator yet, or Windows remembers another GitHub account. Check the invitation. Then remove the `github.com` entry in **Credential Manager > Windows Credentials** and push again. |

### Smart App Control

This Windows 11 feature can block programs you build yourself, because they are not signed.

To check it, open **Windows Security > App & browser control > Smart App Control settings**. If it is already off, leave it: the cause is something else. On a work or university PC, ask the person who manages it.

Windows has no way to allow just one program. The only way to run the project on that PC is to turn the feature off. **What you give up:** Windows will no longer block unknown or unsigned programs through this feature, for anything on the PC, not just this project. Microsoft Defender antivirus is separate and stays on. You may not be able to turn it back on: it depends on your Windows version, and some PCs need a reset. Microsoft explains it here: https://support.microsoft.com/kb/5008908

Turn it off only if you are blocked and accept that. Afterwards, do a **Rebuild Solution** before pressing **F5**.

## Still stuck?

Send the team a screenshot of the whole error, the step number, and the output of `dotnet --info`. Hide any password first.
