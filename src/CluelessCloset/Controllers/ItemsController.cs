using CluelessCloset.Data;
using CluelessCloset.Models;
using CluelessCloset.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CluelessCloset.Controllers;

/// <summary>
/// Wardrobe items (the "products" in the shop UI).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly PhotoStorage _photos;

    public ItemsController(AppDbContext context, PhotoStorage photos)
    {
        _context = context;
        _photos = photos;
    }

    // GET: api/Items  — every item with its brand, newest first.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClothingItem>>> GetItems()
    {
        return await _context.ClothingItems
            .Include(i => i.Brand)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    // GET: api/Items/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ClothingItem>> GetItem(int id)
    {
        var item = await _context.ClothingItems
            .Include(i => i.Brand)
            .FirstOrDefaultAsync(i => i.Id == id);
        if (item == null) return NotFound();
        return item;
    }

    // GET: api/Items/5/outfits  — the looks this item appears in (with their items and wears).
    [HttpGet("{id}/outfits")]
    public async Task<ActionResult<IEnumerable<Outfit>>> GetItemOutfits(int id)
    {
        if (!await _context.ClothingItems.AnyAsync(i => i.Id == id)) return NotFound();

        return await _context.Outfits
            .Where(o => o.Items.Any(i => i.Id == id))
            .Include(o => o.Items)
            .Include(o => o.Wears)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    // POST: api/Items
    [HttpPost]
    public async Task<ActionResult<ClothingItem>> CreateItem(ClothingItemRequest request)
    {
        var error = Validate(request);
        if (error != null) return BadRequest(error);

        var item = new ClothingItem();
        Apply(request, item);
        _context.ClothingItems.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetItem), new { id = item.Id }, item);
    }

    // PUT: api/Items/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateItem(int id, ClothingItemRequest request)
    {
        var error = Validate(request);
        if (error != null) return BadRequest(error);

        var item = await _context.ClothingItems.FindAsync(id);
        if (item == null) return NotFound();

        Apply(request, item);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // PUT: api/Items/5/favorite  — body: true/false
    [HttpPut("{id}/favorite")]
    public async Task<IActionResult> SetFavorite(int id, [FromBody] bool isFavorite)
    {
        var item = await _context.ClothingItems.FindAsync(id);
        if (item == null) return NotFound();
        item.IsFavorite = isFavorite;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/Items/5  — also removes it from any looks and deletes its photo.
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteItem(int id)
    {
        var item = await _context.ClothingItems.FindAsync(id);
        if (item == null) return NotFound();

        _context.ClothingItems.Remove(item);
        await _context.SaveChangesAsync();
        _photos.Delete(item.PhotoUrl);
        return NoContent();
    }

    // POST: api/Items/5/photo  — multipart form with a "file" field. Replaces any existing photo.
    [HttpPost("{id}/photo")]
    public async Task<IActionResult> UploadPhoto(int id, IFormFile file)
    {
        var item = await _context.ClothingItems.FindAsync(id);
        if (item == null) return NotFound();

        var (url, error) = await _photos.SaveAsync(file);
        if (error != null) return BadRequest(error);

        var oldUrl = item.PhotoUrl;
        item.PhotoUrl = url;
        await _context.SaveChangesAsync();
        _photos.Delete(oldUrl);
        return Ok(new { photoUrl = url });
    }

    private static string? Validate(ClothingItemRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return "Name is required.";
        if (!ClothingCategories.All.Contains(request.Category))
            return $"Category must be one of: {string.Join(", ", ClothingCategories.All)}.";
        return null;
    }

    private static void Apply(ClothingItemRequest request, ClothingItem item)
    {
        item.Name = request.Name.Trim();
        item.Category = request.Category;
        item.Color = request.Color.Trim();
        item.Notes = request.Notes.Trim();
        item.BrandId = request.BrandId is > 0 ? request.BrandId : null;
        item.IsFavorite = request.IsFavorite;
    }
}
