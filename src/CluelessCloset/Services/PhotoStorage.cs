namespace CluelessCloset.Services;

/// <summary>
/// Saves uploaded photos to wwwroot/uploads and deletes them again.
/// Used by both the items and outfits API so the rules live in one place.
/// </summary>
public class PhotoStorage
{
    public const long MaxBytes = 10 * 1024 * 1024; // 10 MB
    public static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".avif"];

    private readonly string _uploadsFolder;

    public PhotoStorage(IWebHostEnvironment env)
    {
        _uploadsFolder = Path.Combine(env.WebRootPath, "uploads");
    }

    /// <summary>
    /// Validates and saves the file under a random name.
    /// Returns the public URL (e.g. /uploads/abc.jpg), or an error message.
    /// </summary>
    public async Task<(string? Url, string? Error)> SaveAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0) return (null, "No file uploaded.");
        if (file.Length > MaxBytes) return (null, "Photo must be 10 MB or smaller.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return (null, $"Only {string.Join(", ", AllowedExtensions)} files are allowed.");

        Directory.CreateDirectory(_uploadsFolder);
        var fileName = $"{Guid.NewGuid()}{extension}";
        await using (var stream = new FileStream(Path.Combine(_uploadsFolder, fileName), FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }
        return ($"/uploads/{fileName}", null);
    }

    /// <summary>Deletes a photo previously returned by <see cref="SaveAsync"/>. Ignores anything else.</summary>
    public void Delete(string? url)
    {
        if (string.IsNullOrEmpty(url) || !url.StartsWith("/uploads/")) return;

        // Only use the file name part so a crafted URL can't point outside the folder.
        var path = Path.Combine(_uploadsFolder, Path.GetFileName(url));
        if (File.Exists(path)) File.Delete(path);
    }
}
