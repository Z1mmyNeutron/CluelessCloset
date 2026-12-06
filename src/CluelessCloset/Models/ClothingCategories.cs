namespace CluelessCloset.Models;

/// <summary>
/// The fixed list of wardrobe categories. Stored on <see cref="ClothingItem.Category"/> as plain text.
/// The order here is the order they appear in the shop menu and in a look.
/// </summary>
public static class ClothingCategories
{
    public const string Tops = "Tops";
    public const string Bottoms = "Bottoms";
    public const string Dresses = "Dresses";
    public const string Outerwear = "Outerwear";
    public const string Shoes = "Shoes";
    public const string Bags = "Bags";
    public const string Accessories = "Accessories";
    public const string Jewelry = "Jewelry";

    public static readonly IReadOnlyList<string> All =
        [Tops, Bottoms, Dresses, Outerwear, Shoes, Bags, Accessories, Jewelry];

    /// <summary>Position of a category in <see cref="All"/>; unknown categories sort last.</summary>
    public static int SortOrder(string category)
    {
        var index = All.ToList().IndexOf(category);
        return index < 0 ? All.Count : index;
    }
}
