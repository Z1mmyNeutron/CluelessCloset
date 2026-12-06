using CluelessCloset.Data;
using CluelessCloset.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CluelessCloset.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OutfitsController : ControllerBase
{
    private readonly AppDbContext _context;
    public OutfitsController(AppDbContext context)
    {
        _context = context;
    }
     // GET: api/outfits
    [HttpGet]

    public  async Task<ActionResult<IEnumerable<Outfit>>> GetOutfits()
    {

          return await _context.Outfits.ToListAsync();
    }

    //Get: api/Outfits/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Outfit>>GetOutfit(int id)
    {
        var outfit = await _context.Outfits.FindAsync(id);
        if(outfit == null) return NotFound();
        return outfit;
    }
    //Post: api/outfits
    [HttpPost]
    public async Task<ActionResult<Outfit>> CreateOutfit(Outfit outfit)
    {
        _context.Outfits.Add(outfit);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetOutfit), new {id = outfit.Id}, outfit);
        
    }
    //Put
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOutfit(int id, Outfit outfit)
    {
        if(id != outfit.Id)return BadRequest();
        _context.Entry(outfit).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }
    //delete
    [HttpDelete("{id}")]
    public async Task<IActionResult>DeleteOutfit(int id)
    {
        var outfit = await _context.Outfits.FindAsync(id);
        if(outfit == null)return NotFound();
        _context.Outfits.Remove(outfit);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("with-brand")]
    public async Task<ActionResult<IEnumerable<Outfit>>> GetOutfitsWithBrand()
    {
        return await _context.Outfits
            .Include(o => o.Brand)
            .ToListAsync();
    }

    [HttpGet("by-brand/{brandId}")]
    public async Task<ActionResult<IEnumerable<Outfit>>> GetByBrand(int brandId)
    {
        return await _context.Outfits
            .Where(o => o.BrandId == brandId)
            .Include(o => o.Brand)
            .ToListAsync();
    }

    [HttpGet("count-by-brand")]
    public async Task<ActionResult<IEnumerable<object>>> CountByBrand()
    {
        return await _context.Outfits
            .GroupBy(o => o.Brand.Name)
            .Select(g => new { BrandName = g.Key, Count = g.Count() })
            .ToListAsync();
    }

    [HttpPost("{id}/photo")]
    public async Task<IActionResult> UploadPhoto(int id, IFormFile file)
    {
        var outfit = await _context.Outfits.FindAsync(id);
        if(outfit == null) return NotFound();
        if(file == null || file.Length == 0){
            return BadRequest("No file uploaded");

        }
        var allowedExtensions = new[]{".jpg", ".jpeg", ".png", ".webp", ".avif"};
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if(!allowedExtensions.Contains(extension))return BadRequest("Only .jpg, .jpeg, .png, .webp, avif");
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        Directory.CreateDirectory(uploadsFolder);
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);
        using(var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }
        outfit.PhotoUrl = $"/uploads/{fileName}";
        await _context.SaveChangesAsync();
        return Ok(new {photoUrl = outfit.PhotoUrl});

    }
    
}

