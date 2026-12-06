# CluelessCloset

A personal wardrobe app: upload your clothes, put together outfits, save them, and look back at what you've worn.

Built with **ASP.NET Core (.NET 10)**, **Blazor Server** for the UI, and **Entity Framework Core + SQLite** for storage.

See [CHANGELOG.md](CHANGELOG.md) for a detailed history of every change and why it was made.

---

## Project layout

```
CluelessCloset/
├── CluelessCloset.slnx            ← open this in Visual Studio
├── README.md                      ← you are here
├── CHANGELOG.md                   ← what changed, when, and why
├── .gitignore                     ← keeps build output, the database and photos out of git
├── .config/
│   └── dotnet-tools.json          ← pins the dotnet-ef tool version
└── src/
    └── CluelessCloset/            ← the web app (one project)
        ├── CluelessCloset.csproj  ← project file: target framework + NuGet packages
        ├── Program.cs             ← startup: registers services, database, API and Blazor
        ├── appsettings.json       ← config, including the database connection string
        ├── CluelessCloset.http    ← ready-made API requests you can run from Visual Studio
        ├── Properties/
        │   └── launchSettings.json← ports used by `dotnet run` (http://localhost:5014)
        ├── Components/            ← Blazor UI (what you see in the browser)
        │   ├── App.razor          ← the HTML page shell (<head>, fonts, css)
        │   ├── Routes.razor       ← maps URLs to pages
        │   ├── _Imports.razor     ← `@using`s shared by every .razor file
        │   ├── Layout/            ← MainLayout (page frame) + NavMenu (top bar)
        │   └── Pages/             ← one file per page; the `@page` line is its URL
        ├── Controllers/           ← REST API under /api/... (the pages call these)
        ├── Data/
        │   ├── AppDbContext.cs    ← EF Core: which tables exist
        │   └── Migrations/        ← generated history of database schema changes
        ├── Models/                ← C# classes that become database tables
        └── wwwroot/               ← static files served as-is
            ├── css/               ← app.const.css (design tokens) + styles.css
            └── uploads/           ← photos you upload (not committed to git)
```

### How a request flows

1. You open a page, e.g. `/` → `Components/Pages/Outfits.razor`.
2. The page calls the API with `HttpClient`, e.g. `GET api/Outfits/with-brand`.
3. `Controllers/OutfitsController.cs` reads from the database via `Data/AppDbContext.cs`.
4. Rows come back as `Models/Outfit.cs` objects and the page renders them.

Uploaded photos are saved to `wwwroot/uploads/` and the database stores only their URL.

---

## Getting started

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
dotnet tool restore
dotnet ef database update --project src/CluelessCloset
dotnet run --project src/CluelessCloset
```

Then open **http://localhost:5014**. API docs (Swagger) are at http://localhost:5014/swagger.

---

## Changing the database

When you add or change a property in `Models/`, create a migration and apply it:

```powershell
dotnet ef migrations add <DescriptiveName> --project src/CluelessCloset --output-dir Data/Migrations
dotnet ef database update --project src/CluelessCloset
```

Commit the generated files in `Data/Migrations/` together with the model change.

---

## Conventions

- **One class per file**, file named after the class (`Outfit.cs` holds `Outfit`).
- **Namespaces follow folders**: `CluelessCloset.Models`, `CluelessCloset.Controllers`, `CluelessCloset.Data`.
- **Styling**: colors, sizes and spacing live as CSS variables in `wwwroot/css/app.const.css`;
  `styles.css` only reads them.
- **Never commit** `bin/`, `obj/`, `*.db` or `wwwroot/uploads/` (handled by `.gitignore`).
- **Every change gets a CHANGELOG entry** describing what, why, and any steps needed after pulling.
