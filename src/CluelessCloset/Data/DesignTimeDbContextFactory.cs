using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CluelessCloset.Data;

/// <summary>
/// Used only by `dotnet ef migrations add ...`. Generating a migration doesn't connect
/// to the database, so this placeholder connection string (no password) is enough, and
/// it means you can create migrations without setting up user-secrets first.
/// `dotnet ef database update` still needs the real one: run the app instead, which
/// applies migrations on startup.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySQL("Server=localhost;Port=3306;Database=clueless_closet;User=closet_app;CharSet=utf8mb4;")
            .Options;
        return new AppDbContext(options);
    }
}
