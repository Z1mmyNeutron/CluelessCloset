using CluelessCloset.Models;

namespace CluelessCloset.Services;

/// <summary>
/// Small calculations over outfits and their wear history, shared by several pages.
/// An item is "worn" once for every wear of every outfit that contains it.
/// </summary>
public static class WardrobeStats
{
    /// <summary>itemId → number of times worn.</summary>
    public static Dictionary<int, int> ItemWearCounts(IEnumerable<Outfit> outfits)
    {
        var counts = new Dictionary<int, int>();
        foreach (var outfit in outfits)
        foreach (var item in outfit.Items)
        {
            counts[item.Id] = counts.GetValueOrDefault(item.Id) + outfit.Wears.Count;
        }
        return counts;
    }

    /// <summary>itemId → the most recent day it was worn.</summary>
    public static Dictionary<int, DateTime> ItemLastWorn(IEnumerable<Outfit> outfits)
    {
        var last = new Dictionary<int, DateTime>();
        foreach (var outfit in outfits.Where(o => o.Wears.Count > 0))
        {
            var outfitLast = outfit.Wears.Max(w => w.WornOn);
            foreach (var item in outfit.Items)
            {
                if (!last.TryGetValue(item.Id, out var existing) || outfitLast > existing)
                    last[item.Id] = outfitLast;
            }
        }
        return last;
    }

    public static DateTime? LastWorn(Outfit outfit) =>
        outfit.Wears.Count == 0 ? null : outfit.Wears.Max(w => w.WornOn);

    /// <summary>"today", "yesterday", "3 days ago", "2 weeks ago", or a date.</summary>
    public static string Ago(DateTime date)
    {
        var days = (DateTime.Today - date.Date).Days;
        return days switch
        {
            < 0 => date.ToString("MMM d, yyyy"),
            0 => "today",
            1 => "yesterday",
            < 7 => $"{days} days ago",
            < 14 => "last week",
            < 60 => $"{days / 7} weeks ago",
            _ => date.ToString("MMM d, yyyy"),
        };
    }
}
