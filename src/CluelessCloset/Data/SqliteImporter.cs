using CluelessCloset.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CluelessCloset.Data;

/// <summary>
/// One-time move from the old SQLite file (closet.db) into MySQL.
///
/// Runs at startup and only does something when BOTH are true:
///   1. closet.db exists next to the app, and
///   2. the MySQL database has no brands, items or outfits yet.
/// Everything is copied with the same ids (so photo links and looks stay intact) inside
/// one transaction. Afterwards closet.db is renamed to closet.db.imported, so the import
/// never runs twice. The renamed file is your backup; delete it whenever you like.
/// </summary>
public static class SqliteImporter
{
    public static async Task ImportIfNeededAsync(AppDbContext db, string sqlitePath, ILogger logger)
    {
        if (!File.Exists(sqlitePath)) return;

        if (await db.Brands.AnyAsync() || await db.ClothingItems.AnyAsync() || await db.Outfits.AnyAsync())
        {
            logger.LogWarning(
                "Found {Path} but MySQL already has data, so it was NOT imported. " +
                "Delete or rename the file to silence this message.", sqlitePath);
            return;
        }

        logger.LogInformation("Importing existing closet from {Path} into MySQL…", sqlitePath);

        var brands = new List<Brand>();
        var items = new Dictionary<int, ClothingItem>();
        var outfits = new Dictionary<int, Outfit>();
        var wears = new List<OutfitWear>();

        // Pooling=false so the file isn't held open afterwards and can be renamed.
        await using (var sqlite = new SqliteConnection($"Data Source={sqlitePath};Mode=ReadOnly;Pooling=false"))
        {
            await sqlite.OpenAsync();

            await foreach (var r in Query(sqlite, "SELECT Id, Name FROM Brands"))
                brands.Add(new Brand { Id = r.GetInt32(0), Name = Text(r, 1) });

            await foreach (var r in Query(sqlite,
                "SELECT Id, Name, Category, Color, Notes, PhotoUrl, IsFavorite, CreatedAt, BrandId FROM ClothingItems"))
            {
                items[r.GetInt32(0)] = new ClothingItem
                {
                    Id = r.GetInt32(0), Name = Text(r, 1), Category = Text(r, 2), Color = Text(r, 3),
                    Notes = Text(r, 4), PhotoUrl = NullableText(r, 5), IsFavorite = r.GetInt64(6) != 0,
                    CreatedAt = r.GetDateTime(7), BrandId = r.IsDBNull(8) ? null : r.GetInt32(8),
                };
            }

            await foreach (var r in Query(sqlite,
                "SELECT Id, Name, Occasion, Notes, IsFavorite, CreatedAt, PhotoUrl, " +
                "Top, Bottom, Shoes, Accessories, BrandId FROM Outfits"))
            {
                outfits[r.GetInt32(0)] = new Outfit
                {
                    Id = r.GetInt32(0), Name = Text(r, 1), Occasion = Text(r, 2), Notes = Text(r, 3),
                    IsFavorite = r.GetInt64(4) != 0, CreatedAt = r.GetDateTime(5), PhotoUrl = NullableText(r, 6),
                    Top = Text(r, 7), Bottom = Text(r, 8), Shoes = Text(r, 9), Accessories = Text(r, 10),
                    BrandId = r.IsDBNull(11) ? null : r.GetInt32(11),
                };
            }

            await foreach (var r in Query(sqlite, "SELECT OutfitsId, ItemsId FROM OutfitItems"))
            {
                if (outfits.TryGetValue(r.GetInt32(0), out var outfit) && items.TryGetValue(r.GetInt32(1), out var item))
                    outfit.Items.Add(item);
            }

            await foreach (var r in Query(sqlite, "SELECT Id, WornOn, Note, OutfitId FROM OutfitWears"))
                wears.Add(new OutfitWear { Id = r.GetInt32(0), WornOn = r.GetDateTime(1), Note = Text(r, 2), OutfitId = r.GetInt32(3) });
        }

        await using (var transaction = await db.Database.BeginTransactionAsync())
        {
            db.Brands.AddRange(brands);
            db.ClothingItems.AddRange(items.Values);
            db.Outfits.AddRange(outfits.Values);
            db.OutfitWears.AddRange(wears);
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        db.ChangeTracker.Clear();

        // Rename the WAL side files too (if SQLite left any), so the backup stays a
        // complete, openable database: SQLite pairs "X-wal" with "X", so
        // closet.db.imported-wal belongs to closet.db.imported.
        File.Move(sqlitePath, sqlitePath + ".imported", overwrite: true);
        foreach (var suffix in new[] { "-wal", "-shm" })
        {
            if (File.Exists(sqlitePath + suffix))
                File.Move(sqlitePath + suffix, sqlitePath + ".imported" + suffix, overwrite: true);
        }
        logger.LogInformation(
            "Imported {Brands} brands, {Items} items, {Outfits} outfits and {Wears} wears. " +
            "The old file was renamed to {Path}.imported.",
            brands.Count, items.Count, outfits.Count, wears.Count, sqlitePath);
    }

    private static async IAsyncEnumerable<SqliteDataReader> Query(SqliteConnection connection, string sql)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) yield return reader;
    }

    private static string Text(SqliteDataReader r, int i) => r.IsDBNull(i) ? string.Empty : r.GetString(i);
    private static string? NullableText(SqliteDataReader r, int i) => r.IsDBNull(i) ? null : r.GetString(i);
}
