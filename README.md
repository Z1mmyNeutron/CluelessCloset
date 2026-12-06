# CluelessCloset

A personal wardrobe app that feels like an online boutique. Upload your clothes, browse them like
products, drop pieces into a "bag" to put together an outfit, "check out" to save it as a look,
and see everything you've worn in an order-history style timeline.

Built with **ASP.NET Core (.NET 10)**, **Blazor Server** for the UI, and **Entity Framework Core + MySQL**
for storage (you can browse the data in **MySQL Workbench**).

See [CHANGELOG.md](CHANGELOG.md) for a detailed history of every change and why it was made.

---

## What you can do

| Shop term | In the app | Page |
|---|---|---|
| Storefront | Home: hero, shop by category, "New in", pieces you've never worn, latest looks | `/` |
| Product listing | Browse your whole wardrobe; filter by category, designer, colour, favorites; search; sort by newest, name or **most/least worn** | `/shop` |
| Product page | One piece: big photo, wear stats, the looks it's in, "complete the look" suggestions, edit, delete | `/item/{id}` |
| Sell an item | Upload a piece: photo (resized in the browser), name, category, colour, designer, notes | `/add` |
| Bulk listing | Pick many photos at once; each becomes a card to name and categorise, then "Add all" | `/add/bulk` |
| Add to bag | "Add to look" on any piece. A pop-up confirms it and the bag icon shows the count | any page |
| Bag / checkout | Review the pieces, see a flat-lay preview, get suggestions for what's missing, name the look, "Save look" | `/bag` |
| Shop the look | Every saved outfit as a collage; filter by occasion/favorites; sort by most/least/recently worn | `/looks` |
| Look page | Shop its pieces, "Wear it today", upload a photo of you in it, edit it, wear history | `/looks/{id}` |
| Order history | Every day you wore a look, grouped by month, with stats and "Wear it again" | `/history` |
| Brand directory | Designers A–Z with piece counts | `/brands` |

---

## Project layout

```
CluelessCloset/
├── CluelessCloset.slnx            ← open this in Visual Studio
├── README.md                      ← you are here
├── CHANGELOG.md                   ← what changed, when, and why
├── .gitignore                     ← keeps build output, old database files and photos out of git
├── run.cmd                        ← double-click to start the app and open the browser
├── .config/
│   └── dotnet-tools.json          ← pins the dotnet-ef tool version
├── database/
│   └── setup.sql                  ← run once in MySQL Workbench: creates the database + app login
└── src/
    └── CluelessCloset/            ← the web app (one project)
        ├── CluelessCloset.csproj  ← project file: target framework + NuGet packages
        ├── Program.cs             ← startup: registers services, database, API and Blazor;
        │                             applies pending migrations automatically
        ├── appsettings.json       ← config, including the MySQL connection string (no password;
        │                             the password lives in user-secrets, see "Database setup")
        ├── CluelessCloset.http    ← ready-made API requests you can run from Visual Studio
        ├── Properties/
        │   └── launchSettings.json← ports used by `dotnet run` (http://localhost:5014)
        ├── Components/            ← Blazor UI (what you see in the browser)
        │   ├── App.razor          ← the HTML page shell (<head>, fonts, css)
        │   ├── Routes.razor       ← maps URLs to pages, "not found" page
        │   ├── _Imports.razor     ← `@using`s shared by every .razor file
        │   ├── Layout/            ← MainLayout (promo bar, footer, bag persistence) + NavMenu (header)
        │   ├── Pages/             ← one file per page; the `@page` line is its URL
        │   └── Shared/            ← reusable pieces: ProductCard, LookCard, LookCollage,
        │                             ItemForm, ItemImage, BagToast, Icon, ErrorBanner
        ├── Controllers/           ← REST API under /api/... (the pages call these)
        ├── Services/              ← app logic that isn't a page or a controller (see below)
        ├── Data/
        │   ├── AppDbContext.cs    ← EF Core: tables and relationships
        │   ├── SqliteImporter.cs  ← one-time copy of an old closet.db (SQLite) into MySQL
        │   ├── DesignTimeDbContextFactory.cs ← lets `dotnet ef migrations add` run without a password
        │   └── Migrations/        ← generated history of database schema changes (MySQL)
        ├── Models/                ← C# classes that become database tables + API request bodies
        └── wwwroot/               ← static files served as-is
            ├── css/               ← app.const.css (design tokens) + styles.css
            └── uploads/           ← photos you upload (not committed to git)
```

### Services

| File | What it does |
|---|---|
| `ClosetApi.cs` | Typed client the Blazor pages use to call the API. One method per endpoint; failed calls throw `ClosetApiException` with the server's message. |
| `LookBag.cs` | The "shopping bag": items picked for the look being built. One per browser tab. Raises `Changed` / `ItemAdded` so the header badge and toast update. Can also hold an existing look being edited. |
| `PhotoStorage.cs` | Saves uploaded photos to `wwwroot/uploads` under random names (max 10 MB, jpg/png/webp/avif) and deletes replaced/removed ones. |
| `WardrobeStats.cs` | Wear counts per item, last-worn dates, "3 days ago" formatting. |

### How a request flows

1. You open a page, e.g. `/shop` → `Components/Pages/Shop.razor`.
2. The page calls `ClosetApi.GetItemsAsync()`, which sends `GET api/Items`.
3. `Controllers/ItemsController.cs` reads from the database via `Data/AppDbContext.cs`.
4. Rows come back as `Models/ClothingItem.cs` objects and the page renders them as `ProductCard`s.

The whole UI runs in **interactive server mode** (set once in `App.razor`), so the bag and header
keep their state as you move between pages. The bag's item ids are also saved to the browser's
local storage (see `MainLayout.razor`), so a page refresh doesn't empty it.

---

## Data model

```
Brand 1 ──── * ClothingItem * ──── * Outfit 1 ──── * OutfitWear
  │                       (join table: OutfitItems)
  └──── * Outfit (legacy brand link on old text-only outfits)
```

| Table | Holds |
|---|---|
| `Brands` | Designer names. Deleting one keeps its items/outfits and just clears their brand. |
| `ClothingItems` | One row per piece: name, category, colour, notes, photo URL, favorite, created date, optional brand. |
| `Outfits` | A saved look: name, occasion, notes, favorite, created date, optional "on me" photo. Old outfits also keep their text `Top`/`Bottom`/`Shoes`/`Accessories` and brand. |
| `OutfitItems` | Which pieces are in which look (many-to-many). Deleting a piece removes it from looks; deleting a look keeps the pieces. |
| `OutfitWears` | One row per day a look was worn. Deleting a look deletes its wear history. |

All of these live in the MySQL database **`clueless_closet`**. Text columns use **utf8mb4**, so
emoji and accented characters (✨, café) are stored correctly. Foreign keys are enforced by MySQL,
so e.g. an item can't point at a brand id that doesn't exist.

Categories are a fixed list in `Models/ClothingCategories.cs`:
Tops, Bottoms, Dresses, Outerwear, Shoes, Bags, Accessories, Jewelry.

---

## API reference

All endpoints are under `/api`. Swagger UI is at `/swagger` when running in Development.
Errors come back as `400` with a plain-text message, or `404`.

**Items**

| Method | Route | Does |
|---|---|---|
| GET | `/api/Items` | All items with brand, newest first |
| GET | `/api/Items/{id}` | One item with brand |
| GET | `/api/Items/{id}/outfits` | Looks containing the item (with their items and wears) |
| POST | `/api/Items` | Create. Body: `ClothingItemRequest` (name, category, color, notes, brandId, isFavorite) |
| PUT | `/api/Items/{id}` | Update. Same body |
| PUT | `/api/Items/{id}/favorite` | Body: `true` / `false` |
| POST | `/api/Items/{id}/photo` | Multipart form, field `file`. Replaces the old photo |
| DELETE | `/api/Items/{id}` | Delete the item and its photo; removes it from looks |

**Outfits (looks)**

| Method | Route | Does |
|---|---|---|
| GET | `/api/Outfits` | All looks with items (+brands), wears and legacy brand, newest first |
| GET | `/api/Outfits/{id}` | One look, same detail |
| POST | `/api/Outfits` | Create. Body: `OutfitRequest` (name, occasion, notes, isFavorite, itemIds, optional wornOn to also log a wear) |
| PUT | `/api/Outfits/{id}` | Replace details and items. Wear history is kept |
| PUT | `/api/Outfits/{id}/favorite` | Body: `true` / `false` |
| POST | `/api/Outfits/{id}/photo` | Multipart form, field `file` (photo of you in the look) |
| POST | `/api/Outfits/{id}/wears` | Log a wear. Body: `{ "wornOn": "2026-12-05", "note": "" }` |
| DELETE | `/api/Outfits/wears/{wearId}` | Remove one wear entry |
| DELETE | `/api/Outfits/{id}` | Delete the look and its wears (pieces are kept) |
| GET | `/api/Outfits/count-by-brand` | Legacy stats: outfits per brand |

**Brands**: `GET /api/Brands`, `GET /api/Brands/{id}`, `POST /api/Brands`, `PUT /api/Brands/{id}`, `DELETE /api/Brands/{id}`.

---

## Getting started

Requires:

- the [.NET 10 SDK](https://dotnet.microsoft.com/download);
- a **MySQL server** running on `localhost:3306` (MySQL 8.0 or newer), and optionally
  **MySQL Workbench** to look at the data. Do the one-time [Database setup](#database-setup) first.

**Easiest:** double-click `run.cmd` in the repo root. It starts the app and opens your browser when
it's ready. Close the window to stop it.

Or from a terminal:

```powershell
dotnet run --project src/CluelessCloset
```

Or in Visual Studio: open `CluelessCloset.slnx` and press **F5**.

Then open **http://localhost:5014**. On startup the app creates/updates the tables in MySQL
(migrations) by itself.

If the app stops right away with *"The MySQL connection string has no password"*, you skipped step 2
of the database setup below.

---

## Database setup

Do this once per computer. The app connects as its own MySQL login, `closet_app`, which can only
see the `clueless_closet` database. It never uses `root`.

**1. Create the database and login (MySQL Workbench)**

1. Make sure the MySQL server is running (Workbench's *Server Status* says **Running**, or the
   Windows service called `MySQL` is started in *Services*).
2. In Workbench, open your local connection (`root@localhost:3306`).
3. *File → Open SQL Script…* and pick [`database/setup.sql`](database/setup.sql).
4. Replace `CHANGE_ME` with a password you make up for the app (keep the quotes). Don't save the
   file with your real password, or at least don't commit it.
5. Click the ⚡ (Execute) button. The last result should show `clueless_closet`.

The script only creates an empty database. The app creates the tables itself.

**2. Give the app the password (user-secrets)**

From the repo folder, with the same password you used in step 1:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=clueless_closet;User=closet_app;Password=YOUR_PASSWORD;CharSet=utf8mb4;" --project src/CluelessCloset
```

This saves it in your Windows user profile
(`%APPDATA%\Microsoft\UserSecrets\8f1ea57f-be0e-4008-87e0-cbbfc799ab71\secrets.json`), **not** in the
repo, so the password never ends up in git. `appsettings.json` keeps the same string without the
password, as a template.

User-secrets are only read when the app runs in the **Development** environment, which is what
`run.cmd`, `dotnet run` and Visual Studio's F5 use.

**3. Start the app**

The first start:

- creates all the tables in `clueless_closet`;
- if an old SQLite database `src/CluelessCloset/closet.db` exists and MySQL is still empty, **copies
  everything from it into MySQL** with the same ids (brands, pieces, looks, wear history), then
  renames the file to `closet.db.imported` so it never imports twice. That file is your backup; delete
  it once you're happy. Photos in `wwwroot/uploads/` don't move, so they keep working.

In Workbench, refresh the *Schemas* panel and you'll see `clueless_closet` with the tables
`Brands`, `ClothingItems`, `Outfits`, `OutfitItems`, `OutfitWears` and `__EFMigrationsHistory`.

**Troubleshooting**

| You see | Meaning / fix |
|---|---|
| *The MySQL connection string has no password* | Do step 2. |
| *Unable to connect to any of the specified MySQL hosts* | The MySQL server isn't running. Start the `MySQL` Windows service (or Workbench → *Server* → *Startup/Shutdown*). |
| *Access denied for user 'closet_app'@'localhost'* | The password in user-secrets doesn't match the one in `setup.sql`. Run step 2 again with the right one, or in Workbench: `ALTER USER 'closet_app'@'localhost' IDENTIFIED BY 'new password';` |
| *Unknown database 'clueless_closet'* | Step 1 wasn't run (or ran against a different server). |
| Emoji show up as `?` | The connection string is missing `CharSet=utf8mb4`. The app adds it automatically when it's missing, so this should only happen with a custom `CharSet=` value. |
| Log says *Found closet.db but MySQL already has data, so it was NOT imported* | MySQL already has data, so the old file was left alone to avoid duplicates. Rename/delete `closet.db` to silence it. |

To start over with an empty database: in Workbench run `DROP DATABASE clueless_closet;`, run
`setup.sql` again (the `CREATE USER IF NOT EXISTS` line skips the existing login) and start the app.

---

## Changing the database

When you add or change a property in `Models/`, create a migration. Pending migrations are applied
automatically the next time the app starts:

```powershell
dotnet tool restore
dotnet ef migrations add <DescriptiveName> --project src/CluelessCloset --output-dir Data/Migrations
```

`migrations add` doesn't connect to MySQL, so it works without the password
(`Data/DesignTimeDbContextFactory.cs`). To apply migrations, just start the app.

If the build fails because a file in `bin\Debug` is locked, the app is still running (in Visual
Studio or `run.cmd`). Stop it first, or build into a different folder:
`dotnet ef migrations add <Name> --project src/CluelessCloset --output-dir Data/Migrations --configuration Migrate`.

Always **read the generated migration before running it**. EF guesses renames from column names and
can guess wrong (see the 2026-12-05 wardrobe entry in the CHANGELOG). Back up the database first if it
holds data you care about: Workbench → *Server* → *Data Export*. Commit the generated files in
`Data/Migrations/` with the model change.

---

## Conventions

- **One class per file**, file named after the class (`Outfit.cs` holds `Outfit`). Exception:
  `Models/Requests.cs` groups the small API request bodies.
- **Namespaces follow folders**: `CluelessCloset.Models`, `CluelessCloset.Controllers`,
  `CluelessCloset.Data`, `CluelessCloset.Services`, `CluelessCloset.Components.Shared`.
- **Pages never build URLs or HttpClients**: they go through `ClosetApi`.
- **API request bodies are separate from entities** (`Models/Requests.cs`), so clients can't set
  server-owned fields like `Id`, `CreatedAt` or `PhotoUrl`.
- **Dates are local time.** It's a single-user app and MySQL `datetime(6)` columns store dates
  without a time zone.
- **No passwords in the repo.** Connection strings in `appsettings.json` have no password; the real
  one lives in user-secrets.
- **Styling**: colours, sizes and spacing live as CSS variables in `wwwroot/css/app.const.css`;
  `styles.css` only reads them and is split into numbered sections.
- **Never commit** `bin/`, `obj/`, `*.db`, `*.db.imported*` or `wwwroot/uploads/` (handled by `.gitignore`).
- **Every change gets a CHANGELOG entry** describing what, why, and any steps needed after pulling.
