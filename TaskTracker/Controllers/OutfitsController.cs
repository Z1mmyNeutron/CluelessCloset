using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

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
    public async Task<ActionResult<IEnumerable<Outfit>>> GetOutfits()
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
}

