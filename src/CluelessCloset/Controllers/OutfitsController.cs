using CluelessCloset.Data;
using CluelessCloset.Models;
using CluelessCloset.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CluelessCloset.Controllers;

/// <summary>
/// Saved outfits ("looks") and the days they were worn.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OutfitsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly PhotoStorage _photos;

    public OutfitsController(AppDbContext context, PhotoStorage photos)
    {
        _context = context;
        _photos = photos;
    }

    /// <summary>Outfits with everything a page needs: items (+ their brand), wears and legacy brand.</summary>
    private IQueryable<Outfit> OutfitsWithDetails() => _context.Outfits
        .Include(o => o.Items).ThenInclude(i => i.Brand)
        .Include(o => o.Wears)
        .Include(o => o.Brand)
        .AsSplitQuery();

    // GET: api/Outfits  — every outfit with items and wear history, newest first.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Outfit>>> GetOutfits()
    {
        return await OutfitsWithDetails()
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    // GET: api/Outfits/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Outfit>> GetOutfit(int id)
    {
        var outfit = await OutfitsWithDetails().FirstOrDefaultAsync(o => o.Id == id);
        if (outfit == null) return NotFound();
        return outfit;
    }

    // POST: api/Outfits  — save a new look from a list of item ids.
    [HttpPost]
    public async Task<ActionResult<Outfit>> CreateOutfit(OutfitRequest request)
    {
        var (items, error) = await LoadItems(request);
        if (error != null) return BadRequest(error);

        var outfit = new Outfit();
        Apply(request, outfit, items!);
        if (request.WornOn is DateTime wornOn)
        {
            outfit.Wears.Add(new OutfitWear { WornOn = wornOn.Date });
        }

        _context.Outfits.Add(outfit);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetOutfit), new { id = outfit.Id }, outfit);
    }

    // PUT: api/Outfits/5  — replace a look's details and items. Wear history is kept.
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOutfit(int id, OutfitRequest request)
    {
        var outfit = await _context.Outfits.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (outfit == null) return NotFound();

        var (items, error) = await LoadItems(request);
        if (error != null) return BadRequest(error);

        Apply(request, outfit, items!);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // PUT: api/Outfits/5/favorite  — body: true/false
    [HttpPut("{id}/favorite")]
    public async Task<IActionResult> SetFavorite(int id, [FromBody] bool isFavorite)
    {
        var outfit = await _context.Outfits.FindAsync(id);
        if (outfit == null) return NotFound();
        outfit.IsFavorite = isFavorite;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/Outfits/5  — deletes the look and its wear history. The clothing items stay.
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOutfit(int id)
    {
        var outfit = await _context.Outfits.FindAsync(id);
        if (outfit == null) return NotFound();
        _context.Outfits.Remove(outfit);
        await _context.SaveChangesAsync();
        _photos.Delete(outfit.PhotoUrl);
        return NoContent();
    }

    // POST: api/Outfits/5/wears  — log that you wore this look on a day.
    [HttpPost("{id}/wears")]
    public async Task<ActionResult<OutfitWear>> AddWear(int id, WearRequest request)
    {
        if (!await _context.Outfits.AnyAsync(o => o.Id == id)) return NotFound();

        var wear = new OutfitWear { OutfitId = id, WornOn = request.WornOn.Date, Note = request.Note.Trim() };
        _context.OutfitWears.Add(wear);
        await _context.SaveChangesAsync();
        return Ok(wear);
    }

    // DELETE: api/Outfits/wears/7  — remove one entry from the wear history.
    [HttpDelete("wears/{wearId}")]
    public async Task<IActionResult> DeleteWear(int wearId)
    {
        var wear = await _context.OutfitWears.FindAsync(wearId);
        if (wear == null) return NotFound();
        _context.OutfitWears.Remove(wear);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // POST: api/Outfits/5/photo  — multipart form with a "file" field (a photo of you in the look).
    [HttpPost("{id}/photo")]
    public async Task<IActionResult> UploadPhoto(int id, IFormFile file)
    {
        var outfit = await _context.Outfits.FindAsync(id);
        if (outfit == null) return NotFound();

        var (url, error) = await _photos.SaveAsync(file);
        if (error != null) return BadRequest(error);

        var oldUrl = outfit.PhotoUrl;
        outfit.PhotoUrl = url;
        await _context.SaveChangesAsync();
        _photos.Delete(oldUrl);
        return Ok(new { photoUrl = url });
    }

    // GET: api/Outfits/count-by-brand  — legacy stats endpoint (outfits that have a brand).
    [HttpGet("count-by-brand")]
    public async Task<ActionResult<IEnumerable<object>>> CountByBrand()
    {
        return await _context.Outfits
            .Where(o => o.Brand != null)
            .GroupBy(o => o.Brand!.Name)
            .Select(g => new { BrandName = g.Key, Count = g.Count() })
            .ToListAsync();
    }

    private async Task<(List<ClothingItem>? Items, string? Error)> LoadItems(OutfitRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return (null, "Name is required.");

        var ids = request.ItemIds.Distinct().ToList();
        if (ids.Count == 0) return (null, "A look needs at least one item.");

        var items = await _context.ClothingItems.Where(i => ids.Contains(i.Id)).ToListAsync();
        if (items.Count != ids.Count) return (null, "One or more items no longer exist.");
        return (items, null);
    }

    private static void Apply(OutfitRequest request, Outfit outfit, List<ClothingItem> items)
    {
        outfit.Name = request.Name.Trim();
        outfit.Occasion = request.Occasion.Trim();
        outfit.Notes = request.Notes.Trim();
        outfit.IsFavorite = request.IsFavorite;
        outfit.Items.Clear();
        outfit.Items.AddRange(items);
    }
}
