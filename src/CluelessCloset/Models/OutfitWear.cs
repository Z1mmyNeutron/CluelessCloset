using System.Text.Json.Serialization;

namespace CluelessCloset.Models;

/// <summary>
/// One day an outfit was worn. An outfit can be worn many times; together these
/// form the "order history" page.
/// </summary>
public class OutfitWear
{
    public int Id { get; set; }
    public DateTime WornOn { get; set; }
    public string Note { get; set; } = string.Empty;

    public int OutfitId { get; set; }

    [JsonIgnore]
    public Outfit? Outfit { get; set; }
}
