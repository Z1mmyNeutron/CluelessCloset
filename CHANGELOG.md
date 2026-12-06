# Changelog

All notable changes to CluelessCloset are recorded here, newest first.
Each entry explains **what** changed, **why**, and anything you need to **do** after pulling it.

---

## 2026-12-05 — Add many pieces at once (`/add/bulk`)

- **What:**
  - New page **Add many pieces** (`/add/bulk`, linked from the menu and from *Add a piece*).
    Pick many photos at once (up to 200 per pick, pick again to add more). Each photo becomes a
    card with name, category, colour, brand and favorite. A "Set for every card" bar applies one
    category/brand (or a new brand) to all cards. **Add all** saves them one by one and shows
    progress; cards that fail stay on the page, marked in red, and can be retried without
    creating duplicates.
  - Names are pre-filled from the file name (`black-silk_cami.jpg` → "Black silk cami"); camera
    names like `IMG_1234` are left blank, and every card needs a name before saving.
  - Photos are shrunk in the browser (1200×1600 JPEG, like *Add a piece*) when picked. Files the
    browser can't read (usually iPhone HEIC) are listed and skipped.
  - `ClosetApi.UploadItemPhotoAsync` gained an overload that uploads bytes already in memory;
    `ItemForm.CommonColors` is now public so both pages share the colour suggestions.
- **Why:** adding a whole wardrobe one form at a time was too slow.
- **Do:** nothing. No database changes.

---

## 2026-12-05 — Storage moves from SQLite to MySQL (+ History tab fix)

Looks, pieces, brands and wear history are now saved in a **MySQL** database (`clueless_closet`)
that you can open in **MySQL Workbench**, instead of the `closet.db` file.

### Do (once, after pulling)

1. Have a MySQL server running on `localhost:3306`.
2. Run [`database/setup.sql`](database/setup.sql) in Workbench (put your own password in place of
   `CHANGE_ME`). It creates the empty `clueless_closet` database and the `closet_app` login.
3. Store that password for the app (it is **not** in the repo):
   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=clueless_closet;User=closet_app;Password=YOUR_PASSWORD;CharSet=utf8mb4;" --project src/CluelessCloset
   ```
4. Start the app. It creates the tables and imports your existing `closet.db` automatically.

Full walkthrough and troubleshooting table: README → *Database setup*.

### What changed

**Packages (`CluelessCloset.csproj`)**

- Removed `Microsoft.EntityFrameworkCore.Sqlite`.
- Added `MySql.EntityFrameworkCore` **10.0.12** (Oracle's official EF Core provider). The popular
  Pomelo provider was considered but its latest release (9.0.0) doesn't support EF Core 10, which this
  app uses.
- Added `Microsoft.Data.Sqlite` (just the plain SQLite reader) so the one-time importer can still read
  the old `closet.db`.
- Added a `UserSecretsId` so the password can be kept in user-secrets.

**Connection string and secrets**

- `appsettings.json`:
  `Server=localhost;Port=3306;Database=clueless_closet;User=closet_app;CharSet=utf8mb4;`. There's
  **no password** in it on purpose; the full string (with password) is set per machine with
  `dotnet user-secrets`, which overrides it.
- `Program.cs` stops at startup with a clear message (the exact `user-secrets` command to run) if the
  connection string has no password, instead of a confusing *Access denied* later.
- `Program.cs` adds `CharSet=utf8mb4` when the string doesn't specify a charset. **Why:** while
  testing, an item named "Test white tee ✨" was saved as "Test white tee ?" (hex `3F` in the table),
  even though the columns are utf8mb4. MySQL Connector/NET wasn't talking utf8mb4 on the
  connection. With `CharSet=utf8mb4`, ✨ (`E29CA8`), é (`C3A9`) and 👖 (`F09F9196`) all round-trip.

**Migrations: the old ones were replaced by one new `InitialMySql`**

- Deleted every SQLite migration (`InitialCreate`, `AddOutfitPhotoUrl`, `RenamePhotoUrlColumn`,
  `AddWardrobeItemsAndWearHistory`, `DropOutfitDateWorn`) and the SQLite model snapshot.
- Added `Data/Migrations/*_InitialMySql.cs`, which creates the current schema in one go: `Brands`,
  `ClothingItems`, `Outfits`, `OutfitItems`, `OutfitWears`, with the same columns, keys, indexes and
  delete rules as before (brand delete → *set null*; look delete → its wears and item links are
  deleted; item delete → removed from looks). Text is `longtext`, dates `datetime(6)`, booleans
  `tinyint(1)`, charset utf8mb4.
- **Why replace them instead of keeping them:** migrations are written for one database engine. The
  old ones contained SQLite-only types and hand-written SQLite SQL (the step that copied `DateWorn`
  into `OutfitWears`). Replaying them against MySQL would fail, and the data they were moving already
  exists in its final shape. Existing data is moved by the importer below instead.
- Added `Data/DesignTimeDbContextFactory.cs` so `dotnet ef migrations add` works without the
  password (it doesn't need to connect).

**One-time import of the old SQLite data (`Data/SqliteImporter.cs`)**

- Runs at startup right after migrations. It only does something if `closet.db` exists **and**
  MySQL has no brands, items or outfits yet.
- Copies `Brands`, `ClothingItems`, `Outfits` (including the legacy text fields), `OutfitItems` and
  `OutfitWears` **with their original ids**, so photo paths, look ↔ piece links and wear history
  stay intact. New rows continue from the highest id (a new look after looks 3 and 4 becomes 5).
- All in one transaction: if anything fails, MySQL is left empty and `closet.db` is untouched, so
  the next start tries again.
- Afterwards renames `closet.db` → `closet.db.imported` (and any `-wal`/`-shm` side files with it, so
  the backup stays a complete database). It's your backup; `.gitignore` ignores it.
- If MySQL already has data it logs a warning and leaves the file alone, rather than creating
  duplicates.

**Other**

- New `database/setup.sql`: creates `clueless_closet` (utf8mb4) and the `closet_app`@`localhost`
  login with rights on that database only. Commented step by step for Workbench.
- `.gitignore`: added `*.db.imported*`.
- README: new *Database setup* section (Workbench steps, user-secrets, first start, troubleshooting,
  starting over), updated stack, project layout, data model, getting started, migrations and
  conventions.

### History tab ("not found")

The History page code was fine. The copy of the app that was running had been built **before**
`/history` existed: Visual Studio's debug session (an old `CluelessCloset.exe`) kept running and
locked the files in `bin\Debug`, so newer builds couldn't replace them and the old version kept being
served. **Fix:** in Visual Studio use *Debug → Stop All* (or close the old `run.cmd` window), then
start again (F5). If a build ever says a file in `bin\Debug` is *locked by CluelessCloset*, that's the
same thing.

### Verified

Against a throwaway MySQL database, using a copy of the real `closet.db`:

- First start created all tables and imported 8 brands, 2 classic outfits and 2 wears; the copy was
  renamed to `closet.db.imported`.
- Added pieces, put them in the bag, saved a look (with and without "I'm wearing this"), logged a wear
  with "Wear it today": rows landed in `Outfits`, `OutfitItems` and `OutfitWears`.
- `/history` listed the new wear plus both imported ones (August and September 2026); `/looks` showed
  all four looks with wear counts.
- Emoji/accents stored correctly (checked as hex in MySQL).
- Note: posting an item with a `brandId` that doesn't exist now fails with a foreign-key error (500),
  because MySQL enforces it. The UI only offers existing brands, so it only matters for hand-written
  API calls.

---

## 2026-12-05 — One-click launcher (`run.cmd`)

- **What:** added `run.cmd` in the repo root. It starts the app with `dotnet run` and opens
  http://localhost:5014 in your browser as soon as the app answers.
- **Why:** an easy way to start the app without opening Visual Studio or typing commands.
- **Do:** nothing. Double-click `run.cmd` to use it; close its window to stop the app.

---

## 2026-12-05 — Wardrobe + "shop your closet" UI (branch `restructure-closet-app`)

The app goes from a single "add an outfit as text" form to a full wardrobe you browse like an
online shop: upload pieces, add them to a bag, check out a look, and look back at what you wore.

### Data model (2 migrations)

**New tables**

| Table | Purpose |
|---|---|
| `ClothingItems` | Your pieces: name, category, colour, notes, photo, favorite, created date, optional brand. |
| `OutfitItems` | Join table: which pieces are in which look (many-to-many). |
| `OutfitWears` | One row per day a look was worn, so a look can be worn many times. |

**Changes to `Outfits`**

- Added `Occasion`, `Notes`, `IsFavorite`, `CreatedAt`.
- `BrandId` is now **optional**, and deleting a brand **clears** it instead of deleting the outfit.
  Before this, deleting a brand silently deleted every outfit of that brand (cascade delete).
- `DateWorn` was **removed**. Its value now lives in `OutfitWears`.
- `Top`, `Bottom`, `Shoes`, `Accessories` are **kept** as "legacy" fields so outfits saved before the
  wardrobe existed still display. New looks leave them empty. `Outfit.IsLegacy` tells them apart.

**Why two migrations?** When asked for one migration, EF assumed `DateWorn` had been *renamed* to
`Occasion` (both were single text columns on `Outfits`). That would have silently turned every wear
date into occasion text. So the change is split:

1. `AddWardrobeItemsAndWearHistory`: adds the new tables and columns, then runs hand-written SQL
   that copies each outfit's `DateWorn` into `OutfitWears` and sets `CreatedAt = DateWorn`.
2. `DropOutfitDateWorn`: drops `DateWorn` only after it was copied. Its `Down()` restores each
   outfit's most recent wear date, so rolling back doesn't lose dates either.

EF logs a warning while applying migration 1 that SQLite table rebuilds can't run inside a
transaction. That's expected for SQLite. It means a crash *during* the migration would need a
manual fix, so back up `closet.db` before migrating anything you care about.

**Verified on the real database** (after backing it up): both existing outfits ("Monster Monday
Outfit", "Casual Friday") kept their name, pieces text, brand and photo, and each now has one wear
on its original date (2026-08-31 and 2026-09-04). `has-pending-model-changes` reports none.

### API

- **New `ItemsController`** (`/api/Items`): list, get, create, update, favorite, delete, photo
  upload, and "which looks is this item in".
- **`OutfitsController` reworked**:
  - `GET` now includes items (+ their brands), wears and the legacy brand.
  - `POST`/`PUT` take an `OutfitRequest` (name, occasion, notes, favorite, **item ids**, optional
    `wornOn`) instead of a raw `Outfit` entity. **Breaking:** the old body with
    `top`/`bottom`/`shoes`/`brandId` is no longer accepted.
  - New: `PUT {id}/favorite`, `POST {id}/wears`, `DELETE wears/{wearId}`.
  - **Removed:** `GET with-brand` and `GET by-brand/{brandId}`. Plain `GET` now returns everything
    `with-brand` did and more. The only caller was the old outfits page, which is gone.
  - `count-by-brand` fixed for outfits without a brand (also clears the nullable warning).
- **New `PhotoStorage` service** holds the upload rules (10 MB max; jpg/png/webp/avif; random file
  names) for items and outfits in one place. Replacing or deleting a photo now deletes the old file.
  Before, replaced photos were left behind in `wwwroot/uploads`.
- API request bodies live in `Models/Requests.cs`, so clients can't set `Id`, `CreatedAt` or `PhotoUrl`.
- Back-references (`Brand.Items`, `Brand.Outfits`, `ClothingItem.Outfits`, `OutfitWear.Outfit`) are
  `[JsonIgnore]`, so responses no longer include `"outfits":[null]` cycle stubs.

### UI: every page redesigned as a boutique storefront

| Page | Route | Highlights |
|---|---|---|
| Home | `/` | Hero, shop by category tiles, New in, "Waiting for their debut" (never-worn pieces), Shop the look |
| Shop | `/shop` | Filters (category, designer, colour, favorites), search, sort incl. most/least worn; filters live in the URL |
| Product page | `/item/{id}` | Add to look, favorite, wear stats, looks it's in, "complete the look", inline edit, delete with confirm |
| Add a piece | `/add` | Photo picker with preview (resized in the browser to ≤1200×1600 JPEG), category chips, colour suggestions, create a new brand inline, "add another" |
| Bag | `/bag` | Line items, flat-lay preview, per-category summary, "complete your look" suggestions, name/occasion/notes, "I'm wearing this" + date, Save look / Update look |
| Lookbook | `/looks` | Collage cards, filter by occasion/favorites, sort by newest/recently/most/least worn |
| Look page | `/looks/{id}` | Confirmation banner after saving, wear it today (any date), upload an "on me" photo, edit in bag, restyle from this, wear timeline |
| Wear history | `/history` | Order-history cards grouped by month; stats (total, last 30 days, most-worn look & piece); wear it again |
| Designers | `/brands` | A–Z directory with piece counts; delete keeps pieces |

**Removed:** `Components/Pages/Outfits.razor` (the old text form at `/`). Its outfits still show in
the lookbook and history as "Classic outfit".

**How it works**

- The whole app is now interactive (`@rendermode` set once in `App.razor` instead of per page),
  so the bag and header keep their state between pages.
- `LookBag` (scoped service) is the bag. `MainLayout` saves its item ids to the browser's local
  storage (`ProtectedLocalStorage`) and restores them after a refresh.
- `ClosetApi` is the one place pages call the API from. Previously each page built its own
  `HttpClient`.
- New shared components in `Components/Shared/`: `ProductCard`, `LookCard`, `LookCollage`,
  `ItemForm`, `ItemImage`, `BagToast`, `Icon` (inline SVG, no icon library), `ErrorBanner`.
- `Program.cs` now applies pending migrations on startup.
- `app.const.css` tokens reworked for a wider storefront layout (max width 720 → 1240px).
  `styles.css` rewritten in numbered sections, with phone layouts (filters behind a button,
  2-column grids, bottom toast).
- Dates (`CreatedAt`) use local time, because SQLite stores no time zone and UTC values were
  showing up as the previous day.

### What you need to do after pulling

- **Stop and restart the app** if it's running in Visual Studio. This machine's `closet.db` is
  already migrated; on any other machine the migrations run automatically at startup.
- Old outfits appear as "Classic outfit". To get the full experience, add their pieces at `/add`
  and rebuild them as looks.

### Verified

Run against a **copy** of the database with sample pieces (your real closet wasn't touched by testing):

- Build: 0 warnings, 0 errors.
- Browsed home, shop (category/designer/colour filters, sort), product, add, bag, lookbook, look,
  history and designers pages in a browser, at desktop and phone widths.
- Added pieces from listing and product pages: the toast and header badge updated, and the bag
  survived three full page reloads.
- Checked out a look marked as worn: confirmation shown, bag emptied, wear logged, history updated.
- Edited a look (removed a piece): favorite and wear history kept.
- Added a piece with a new brand and a PNG photo: brand created and selected, photo stored as a
  ~17 KB JPEG and served.
- API edge cases: deleting a designer un-brands its 3 pieces (nothing deleted). Deleting a piece
  removes it from its look and keeps the look's wears. Invalid category, an empty look, and unknown
  item ids return 400 with a readable message.

### Known limitations

- The bag lives per browser tab. Two tabs have two bags. Closing a tab keeps the bag in local storage.
- No accounts or login. Anyone who can reach the app can edit the closet.
- Colour swatches understand CSS colour names plus a few fashion names (cream, camel, blush,
  denim…). Anything else shows a grey dot.

---

## 2026-12-05 — Project restructure (branch `restructure-closet-app`)

The app started life as a "TaskTracker" tutorial project and was reshaped into an outfit tracker
without the files ever being renamed. This restructure makes the layout match what the app actually is.
**No features or behaviour changed** — the same pages, API endpoints and data all work exactly as before.

### 1. Stopped committing generated and personal files

| Removed from git (still on your disk) | Why |
|---|---|
| `TaskTracker/bin/`, `TaskTracker/obj/` | Build output. Regenerated on every build; committing it bloats the repo and causes constant noise in `git status`. |
| `tasktracker.db`, `-shm`, `-wal` | Your local SQLite database. Each machine should have its own; it is recreated by `dotnet ef database update`. |
| `wwwroot/uploads/` | Your personal clothing photos. Kept locally, not published with the code. |
| `.DS_Store` | macOS Finder metadata, not part of the project. |

A `.gitignore` was added so these never get committed again.

### 2. Renamed the project from TaskTracker to CluelessCloset

| Before | After |
|---|---|
| `TaskTracker/` | `src/CluelessCloset/` |
| `TaskTracker.csproj` | `CluelessCloset.csproj` |
| `TaskTracker.http` | `CluelessCloset.http` (now calls the real API instead of the template's `/weatherforecast`) |
| `tasktracker.db` | `closet.db` (file renamed on disk, data kept; connection string in `appsettings.json` updated) |
| namespace `TaskTracker.*` | namespace `CluelessCloset.*` |

### 3. Organised the code inside the project

| Before | After | Why |
|---|---|---|
| `Models/Outfits.cs` | `Models/Outfit.cs` | File name now matches the class it contains (`Outfit`). |
| `Data/AppDBContext.cs` | `Data/AppDbContext.cs` | File name now matches the class name's casing. |
| `Migrations/` | `Data/Migrations/` | Migrations belong to the database layer, next to `AppDbContext`. |
| `dotnet-tools.json` (in project) | `.config/dotnet-tools.json` (repo root) | Standard location, so `dotnet tool restore` works from the repo root. |
| Models, controllers, DbContext had no namespace | `CluelessCloset.Models`, `CluelessCloset.Controllers`, `CluelessCloset.Data` | Avoids name clashes and makes `using` statements explicit. |

Removed an unused `using SQLitePCL;` from `OutfitsController`.

**Note on the diff:** `Program.cs`, `launchSettings.json` and both `appsettings` files show as fully
rewritten in this commit. Besides the `using` lines and connection string described above, only
their line endings changed: git normalised them from Windows CRLF to LF when they were re-added.
Confirm with `git diff --stat --ignore-cr-at-eol c08973a e04cc47` (3 lines added, 2 removed).

The EF Core migration files were updated to the new namespace and entity names.
`dotnet ef migrations has-pending-model-changes` reports **no changes**, so the existing database
did not need a new migration.

### 4. Added solution and docs

- `CluelessCloset.slnx` at the repo root — open this in Visual Studio.
- `README.md` rewritten with layout, run and migration instructions.
- This `CHANGELOG.md`.

### What you need to do after pulling

- **Visual Studio:** close the old folder and open `CluelessCloset.slnx`.
- **On another machine** (no `closet.db` yet): run `dotnet tool restore` then
  `dotnet ef database update --project src/CluelessCloset` to create the database.
- **This machine:** nothing — your database was renamed to `closet.db` and your photos are still in
  `src/CluelessCloset/wwwroot/uploads/`.

### Verified

- `dotnet build CluelessCloset.slnx` — succeeds (1 pre-existing nullable warning in `OutfitsController.CountByBrand`).
- App started with `dotnet run`; `GET /api/Outfits/with-brand` returned the existing outfits with
  their brands and photo URL, and `/` returned 200.
