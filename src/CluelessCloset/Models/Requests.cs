namespace CluelessCloset.Models;

// Request bodies the API accepts. They are kept separate from the database entities
// so a client can't set server-owned fields (Id, CreatedAt, photo URLs, ...).

/// <summary>Body for POST/PUT api/Items.</summary>
public class ClothingItemRequest
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = ClothingCategories.Tops;
    public string Color { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public int? BrandId { get; set; }
    public bool IsFavorite { get; set; }
}

/// <summary>Body for POST/PUT api/Outfits ("check out" a look from the bag).</summary>
public class OutfitRequest
{
    public string Name { get; set; } = string.Empty;
    public string Occasion { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
    public List<int> ItemIds { get; set; } = new();

    /// <summary>POST only: if set, also logs a wear on this date.</summary>
    public DateTime? WornOn { get; set; }
}

/// <summary>Body for POST api/Outfits/{id}/wears.</summary>
public class WearRequest
{
    public DateTime WornOn { get; set; } = DateTime.Today;
    public string Note { get; set; } = string.Empty;
}
