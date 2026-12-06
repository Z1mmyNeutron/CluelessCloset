namespace CluelessCloset.Models;

/// <summary>
/// A saved outfit (a "look" in the shop UI): a set of <see cref="ClothingItem"/>s plus
/// a history of the days you wore it.
/// </summary>
public class Outfit
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Free text such as "Work", "Date night", "Weekend".</summary>
    public string Occasion { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
    // Local time: this is a single-user app and SQLite stores dates without a time zone.
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>Optional photo of you wearing the look.</summary>
    public string? PhotoUrl { get; set; }

    /// <summary>The pieces that make up the look.</summary>
    public List<ClothingItem> Items { get; set; } = new();

    /// <summary>Every day this look was worn.</summary>
    public List<OutfitWear> Wears { get; set; } = new();

    // ---- Legacy fields --------------------------------------------------------
    // Outfits created before the wardrobe existed described their pieces as text.
    // They are kept so those outfits still display; new looks leave them empty.
    public string Top { get; set; } = string.Empty;
    public string Bottom { get; set; } = string.Empty;
    public string Shoes { get; set; } = string.Empty;
    public string Accessories { get; set; } = string.Empty;
    public int? BrandId { get; set; }
    public Brand? Brand { get; set; }

    /// <summary>True for an old text-only outfit that has no wardrobe items.</summary>
    public bool IsLegacy => Items.Count == 0 &&
        (Top.Length + Bottom.Length + Shoes.Length + Accessories.Length) > 0;
}
