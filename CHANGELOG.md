# Changelog

All notable changes to CluelessCloset are recorded here, newest first.
Each entry explains **what** changed, **why**, and anything you need to **do** after pulling it.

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
