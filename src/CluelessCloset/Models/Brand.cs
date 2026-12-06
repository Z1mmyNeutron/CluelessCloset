namespace CluelessCloset.Models;

public class Brand
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<Outfit> Outfits { get; set; } = new List<Outfit>();
}
