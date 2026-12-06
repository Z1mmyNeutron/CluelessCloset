using CluelessCloset.Components;
using CluelessCloset.Data;
using CluelessCloset.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---- API ----------------------------------------------------------------------
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontEnd", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

// ---- Database -----------------------------------------------------------------
// MySQL. appsettings.json holds the connection string WITHOUT the password; the full
// string (with password) comes from .NET user-secrets on your machine, so it never
// gets committed. See README "Database setup".
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString) ||
    !connectionString.Contains("Password=", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException(
        "The MySQL connection string has no password. Set it once with:\n" +
        "  dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" " +
        "\"Server=localhost;Port=3306;Database=clueless_closet;User=closet_app;Password=<your password>;CharSet=utf8mb4;\" " +
        "--project src/CluelessCloset\n" +
        "See README.md, section \"Database setup\".");
}
// Without CharSet=utf8mb4 MySQL Connector/NET talks to the server in a 3-byte charset
// and emoji (and some symbols) are silently saved as "?". Add it if it's missing.
if (!connectionString.Contains("CharSet=", StringComparison.OrdinalIgnoreCase))
{
    connectionString = connectionString.TrimEnd(';') + ";CharSet=utf8mb4;";
}
builder.Services.AddDbContext<AppDbContext>(options => options.UseMySQL(connectionString));

// ---- App services -------------------------------------------------------------
builder.Services.AddSingleton<PhotoStorage>();   // saves/deletes files in wwwroot/uploads
builder.Services.AddHttpClient();
builder.Services.AddScoped<ClosetApi>();         // typed client the Blazor pages use to call the API
builder.Services.AddScoped<LookBag>();           // the "shopping bag" of items for the look being built (one per browser tab)

// ---- Blazor UI ----------------------------------------------------------------
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Apply any pending database migrations on startup (creates the tables in MySQL the
// first time), then copy over data from the old SQLite file if MySQL is still empty.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    var sqlitePath = Path.Combine(app.Environment.ContentRootPath, "closet.db");
    await SqliteImporter.ImportIfNeededAsync(db, sqlitePath, app.Logger);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontEnd");
app.UseStaticFiles();
app.UseAntiforgery();

app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
