using CluelessCloset.Models;
using Microsoft.EntityFrameworkCore;

namespace CluelessCloset.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Brand> Brands { get; set; }
    public DbSet<Outfit> Outfits { get; set; }
}
