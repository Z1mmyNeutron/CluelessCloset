using CluelessCloset.Data;
using CluelessCloset.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CluelessCloset.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrandsController : ControllerBase
{
    private readonly AppDbContext _context;
    public BrandsController(AppDbContext context)
    {
        _context = context;
    }
    //Get
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Brand>>> GetBrands()
    {
        return await _context.Brands.ToListAsync();
    }

    //get api five
    [HttpGet("{id}")]
    public async Task<ActionResult<Brand>> GetBrand(int id)
    {
        var brand = await _context.Brands.FindAsync(id);
        if(brand == null) return NotFound();
        return brand;
    }

    //post
    [HttpPost]
    public async Task<ActionResult<Brand>> CreateBrand(Brand brand)
    {
        _context.Brands.Add(brand);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetBrand), new {id = brand.Id}, brand);
    } 

    //put
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBrand(int id, Brand brand)
    {
        if(id != brand.Id) return BadRequest();
        _context.Entry(brand).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();

    }
  //Delete
  [HttpDelete("{id}")]
  public async Task<IActionResult> DeleteBrand(int id)
    {
        var brand = await _context.Brands.FindAsync(id);
        if(brand == null) return NotFound();
        _context.Brands.Remove(brand);
        await _context.SaveChangesAsync();
        return NoContent();

    }
    

 


}