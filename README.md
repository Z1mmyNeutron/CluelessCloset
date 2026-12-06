# CluelessCloset

A personal wardrobe app that feels like an online boutique. Upload your clothes, browse them like
products, drop pieces into a "bag" to put together an outfit, "check out" to save it as a look,
and see everything you've worn in an order-history style timeline.

Built with **ASP.NET Core (.NET 10)**, **Blazor Server** for the UI, and **Entity Framework Core + SQLite** for storage.

See [CHANGELOG.md](CHANGELOG.md) for a detailed history of every change and why it was made.

---

## What you can do

| Shop term | In the app | Page |
|---|---|---|
| Storefront | Home: hero, shop by category, "New in", pieces you've never worn, latest looks | `/` |
| Product listing | Browse your whole wardrobe; filter by category, designer, colour, favorites; search; sort by newest, name or **most/least worn** | `/shop` |
| Product page | One piece: big photo, wear stats, the looks it's in, "complete the look" suggestions, edit, delete | `/item/{id}` |
| Sell an item | Upload a piece: photo (resized in the browser), name, category, colour, designer, notes | `/add` |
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
├── .gitignore                     ← keeps build output, the database and photos out of git
├── .config/
│   └── dotnet-tools.json          ← pins the dotnet-ef tool version
└── src/
    └── CluelessCloset/            ← the web app (one project)
        ├── CluelessCloset.csproj  ← project file: target framework + NuGet packages
        ├── Program.cs             ← startup: registers services, database, API and Blazor;
        │                             applies pending migrations automatically
        ├── appsettings.json       ← config, including the database connection string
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
        │   └── Migrations/        ← generated history of database schema changes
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

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
dotnet run --project src/CluelessCloset
```

Then open **http://localhost:5014**. The database (`src/CluelessCloset/closet.db`) is created and
migrated automatically on startup.

---

## Changing the database

When you add or change a property in `Models/`, create a migration. Pending migrations are applied
automatically the next time the app starts, or you can apply them yourself:

```powershell
dotnet tool restore
dotnet ef migrations add <DescriptiveName> --project src/CluelessCloset --output-dir Data/Migrations
dotnet ef database update --project src/CluelessCloset
```

Always **read the generated migration before running it**. EF guesses renames from column names and
can guess wrong (see the 2026-12-05 wardrobe entry in the CHANGELOG). Back up `closet.db` first if
it holds data you care about. Commit the generated files in `Data/Migrations/` with the model change.

---

## Conventions

- **One class per file**, file named after the class (`Outfit.cs` holds `Outfit`). Exception:
  `Models/Requests.cs` groups the small API request bodies.
- **Namespaces follow folders**: `CluelessCloset.Models`, `CluelessCloset.Controllers`,
  `CluelessCloset.Data`, `CluelessCloset.Services`, `CluelessCloset.Components.Shared`.
- **Pages never build URLs or HttpClients**: they go through `ClosetApi`.
- **API request bodies are separate from entities** (`Models/Requests.cs`), so clients can't set
  server-owned fields like `Id`, `CreatedAt` or `PhotoUrl`.
- **Dates are local time.** It's a single-user app and SQLite stores dates without a time zone.
- **Styling**: colours, sizes and spacing live as CSS variables in `wwwroot/css/app.const.css`;
  `styles.css` only reads them and is split into numbered sections.
- **Never commit** `bin/`, `obj/`, `*.db` or `wwwroot/uploads/` (handled by `.gitignore`).
- **Every change gets a CHANGELOG entry** describing what, why, and any steps needed after pulling.
