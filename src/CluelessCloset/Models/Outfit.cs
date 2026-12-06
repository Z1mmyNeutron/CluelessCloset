namespace CluelessCloset.Models;

public class Outfit
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Top { get; set; } = string.Empty;
    public string Bottom { get; set; } = string.Empty;
    public string Shoes { get; set; } = string.Empty;
    public string Accessories { get; set; } = string.Empty;
    public DateTime DateWorn { get; set; }
    public int BrandId { get; set; }
    public Brand? Brand { get; set; }

    public string? PhotoUrl { get; set; }
}
