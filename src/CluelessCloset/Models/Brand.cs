using System.Text.Json.Serialization;

namespace CluelessCloset.Models;

public class Brand
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Back-references are not serialized, so returning an item or outfit with its
    // brand doesn't also drag along every other item of that brand.
    [JsonIgnore]
    public List<Outfit> Outfits { get; set; } = new List<Outfit>();

    [JsonIgnore]
    public List<ClothingItem> Items { get; set; } = new List<ClothingItem>();
}
