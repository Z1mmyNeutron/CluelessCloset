using CluelessCloset.Models;
using Microsoft.EntityFrameworkCore;

namespace CluelessCloset.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Brand> Brands { get; set; }
    public DbSet<ClothingItem> ClothingItems { get; set; }
    public DbSet<Outfit> Outfits { get; set; }
    public DbSet<OutfitWear> OutfitWears { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Deleting a brand keeps its items/outfits and just clears their brand.
        modelBuilder.Entity<ClothingItem>()
            .HasOne(i => i.Brand)
            .WithMany(b => b.Items)
            .HasForeignKey(i => i.BrandId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Outfit>()
            .HasOne(o => o.Brand)
            .WithMany(b => b.Outfits)
            .HasForeignKey(o => o.BrandId)
            .OnDelete(DeleteBehavior.SetNull);

        // Many-to-many: an outfit has many items, an item appears in many outfits.
        // EF creates the join table "OutfitItems" automatically. Deleting either side
        // only removes the link rows, never the other side.
        modelBuilder.Entity<Outfit>()
            .HasMany(o => o.Items)
            .WithMany(i => i.Outfits)
            .UsingEntity(j => j.ToTable("OutfitItems"));

        // Deleting an outfit deletes its wear history.
        modelBuilder.Entity<OutfitWear>()
            .HasOne(w => w.Outfit)
            .WithMany(o => o.Wears)
            .HasForeignKey(w => w.OutfitId)
            .OnDelete(DeleteBehavior.Cascade);

        // IsLegacy is computed in C#, not a column.
        modelBuilder.Entity<Outfit>().Ignore(o => o.IsLegacy);
    }
}
