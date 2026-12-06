using System.Text.Json.Serialization;

namespace CluelessCloset.Models;

/// <summary>
/// One piece of clothing in your wardrobe (a "product" in the shop UI).
/// </summary>
public class ClothingItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>One of <see cref="ClothingCategories.All"/>, e.g. "Tops".</summary>
    public string Category { get; set; } = ClothingCategories.Tops;

    public string Color { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    /// <summary>Relative URL of the uploaded photo, e.g. /uploads/abc.jpg.</summary>
    public string? PhotoUrl { get; set; }

    public bool IsFavorite { get; set; }
    // Local time: this is a single-user app and SQLite stores dates without a time zone.
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>Optional. Deleting a brand leaves the item with no brand.</summary>
    public int? BrandId { get; set; }
    public Brand? Brand { get; set; }

    /// <summary>Looks this item is part of. Not serialized (avoids loops); use GET api/Items/{id}/outfits.</summary>
    [JsonIgnore]
    public List<Outfit> Outfits { get; set; } = new();
}
