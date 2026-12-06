using CluelessCloset.Models;

namespace CluelessCloset.Services;

/// <summary>
/// The "shopping bag": the items you've picked for the look you're putting together.
/// One instance per browser tab (scoped to the Blazor circuit). The layout saves its
/// item ids to the browser's local storage so a page refresh doesn't empty it.
///
/// When <see cref="EditingOutfitId"/> is set the bag is editing an existing look, and
/// checking out updates that look instead of creating a new one.
/// </summary>
public class LookBag
{
    private readonly List<ClothingItem> _items = new();

    public IReadOnlyList<ClothingItem> Items => _items;
    public int Count => _items.Count;

    public int? EditingOutfitId { get; private set; }
    public string Name { get; set; } = string.Empty;
    public string Occasion { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    /// <summary>Raised whenever the contents change (the navbar badge listens to this).</summary>
    public event Action? Changed;

    /// <summary>Raised when an item is added (the "added to your look" toast listens to this).</summary>
    public event Action<ClothingItem>? ItemAdded;

    public bool Contains(int itemId) => _items.Any(i => i.Id == itemId);

    public void Add(ClothingItem item)
    {
        if (Contains(item.Id)) return;
        _items.Add(item);
        Changed?.Invoke();
        ItemAdded?.Invoke(item);
    }

    public void Remove(int itemId)
    {
        if (_items.RemoveAll(i => i.Id == itemId) > 0) Changed?.Invoke();
    }

    /// <summary>If the bag holds this item, swap in the fresh copy (after an edit).</summary>
    public void Replace(ClothingItem updated)
    {
        var index = _items.FindIndex(i => i.Id == updated.Id);
        if (index < 0) return;
        _items[index] = updated;
        Changed?.Invoke();
    }

    public void Toggle(ClothingItem item)
    {
        if (Contains(item.Id)) Remove(item.Id);
        else Add(item);
    }

    /// <summary>Items in display order: by category (tops first), then name.</summary>
    public IEnumerable<ClothingItem> Sorted() => _items
        .OrderBy(i => ClothingCategories.SortOrder(i.Category))
        .ThenBy(i => i.Name);

    /// <summary>Loads an existing look into the bag so it can be edited and re-saved.</summary>
    public void LoadForEditing(Outfit outfit)
    {
        _items.Clear();
        _items.AddRange(outfit.Items);
        EditingOutfitId = outfit.Id;
        Name = outfit.Name;
        Occasion = outfit.Occasion;
        Notes = outfit.Notes;
        Changed?.Invoke();
    }

    /// <summary>Restores items after a page refresh, without firing the "added" toast.</summary>
    public void Restore(IEnumerable<ClothingItem> items)
    {
        _items.Clear();
        _items.AddRange(items);
        Changed?.Invoke();
    }

    public void Clear()
    {
        _items.Clear();
        EditingOutfitId = null;
        Name = Occasion = Notes = string.Empty;
        Changed?.Invoke();
    }
}
