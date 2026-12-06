using System.Net.Http.Headers;
using System.Net.Http.Json;
using CluelessCloset.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace CluelessCloset.Services;

/// <summary>
/// Typed wrapper around the app's own REST API (Controllers/). Every Blazor page talks
/// to the server through this class instead of building URLs and HttpClients itself.
/// Failed requests throw <see cref="ClosetApiException"/> with the server's message.
/// </summary>
public class ClosetApi
{
    private readonly HttpClient _http;

    public ClosetApi(IHttpClientFactory factory, NavigationManager navigation)
    {
        _http = factory.CreateClient();
        _http.BaseAddress = new Uri(navigation.BaseUri);
    }

    // ---- Items ------------------------------------------------------------------
    public Task<List<ClothingItem>> GetItemsAsync() => GetAsync<List<ClothingItem>>("api/Items");
    public Task<ClothingItem> GetItemAsync(int id) => GetAsync<ClothingItem>($"api/Items/{id}");
    public Task<List<Outfit>> GetItemOutfitsAsync(int id) => GetAsync<List<Outfit>>($"api/Items/{id}/outfits");

    public async Task<ClothingItem> CreateItemAsync(ClothingItemRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/Items", request);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<ClothingItem>())!;
    }

    public async Task UpdateItemAsync(int id, ClothingItemRequest request) =>
        await EnsureSuccess(await _http.PutAsJsonAsync($"api/Items/{id}", request));

    public async Task SetItemFavoriteAsync(int id, bool isFavorite) =>
        await EnsureSuccess(await _http.PutAsJsonAsync($"api/Items/{id}/favorite", isFavorite));

    public async Task DeleteItemAsync(int id) =>
        await EnsureSuccess(await _http.DeleteAsync($"api/Items/{id}"));

    public Task<string> UploadItemPhotoAsync(int id, IBrowserFile file) => UploadPhotoAsync($"api/Items/{id}/photo", file);

    /// <summary>Uploads a photo that is already in memory (used by the bulk add page).</summary>
    public async Task<string> UploadItemPhotoAsync(int id, byte[] bytes, string fileName, string contentType)
    {
        await using var stream = new MemoryStream(bytes);
        return await UploadPhotoAsync($"api/Items/{id}/photo", stream, fileName, contentType);
    }

    // ---- Outfits ("looks") ------------------------------------------------------
    public Task<List<Outfit>> GetOutfitsAsync() => GetAsync<List<Outfit>>("api/Outfits");
    public Task<Outfit> GetOutfitAsync(int id) => GetAsync<Outfit>($"api/Outfits/{id}");

    public async Task<Outfit> CreateOutfitAsync(OutfitRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/Outfits", request);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<Outfit>())!;
    }

    public async Task UpdateOutfitAsync(int id, OutfitRequest request) =>
        await EnsureSuccess(await _http.PutAsJsonAsync($"api/Outfits/{id}", request));

    public async Task SetOutfitFavoriteAsync(int id, bool isFavorite) =>
        await EnsureSuccess(await _http.PutAsJsonAsync($"api/Outfits/{id}/favorite", isFavorite));

    public async Task DeleteOutfitAsync(int id) =>
        await EnsureSuccess(await _http.DeleteAsync($"api/Outfits/{id}"));

    public async Task AddWearAsync(int outfitId, WearRequest request) =>
        await EnsureSuccess(await _http.PostAsJsonAsync($"api/Outfits/{outfitId}/wears", request));

    public async Task DeleteWearAsync(int wearId) =>
        await EnsureSuccess(await _http.DeleteAsync($"api/Outfits/wears/{wearId}"));

    public Task<string> UploadOutfitPhotoAsync(int id, IBrowserFile file) => UploadPhotoAsync($"api/Outfits/{id}/photo", file);

    // ---- Brands -----------------------------------------------------------------
    public Task<List<Brand>> GetBrandsAsync() => GetAsync<List<Brand>>("api/Brands");

    public async Task<Brand> CreateBrandAsync(string name)
    {
        var response = await _http.PostAsJsonAsync("api/Brands", new Brand { Name = name.Trim() });
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<Brand>())!;
    }

    public async Task DeleteBrandAsync(int id) =>
        await EnsureSuccess(await _http.DeleteAsync($"api/Brands/{id}"));

    // ---- Helpers ----------------------------------------------------------------
    private async Task<T> GetAsync<T>(string url)
    {
        var response = await _http.GetAsync(url);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    private async Task<string> UploadPhotoAsync(string url, IBrowserFile file)
    {
        await using var stream = file.OpenReadStream(maxAllowedSize: PhotoStorage.MaxBytes);
        return await UploadPhotoAsync(url, stream, file.Name, file.ContentType);
    }

    private async Task<string> UploadPhotoAsync(string url, Stream stream, string fileName, string? contentType)
    {
        using var content = new MultipartFormDataContent();
        var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(
            string.IsNullOrEmpty(contentType) ? "application/octet-stream" : contentType);
        content.Add(fileContent, "file", fileName);

        var response = await _http.PostAsync(url, content);
        await EnsureSuccess(response);
        var result = await response.Content.ReadFromJsonAsync<PhotoResult>();
        return result?.PhotoUrl ?? string.Empty;
    }

    private static async Task EnsureSuccess(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var body = await response.Content.ReadAsStringAsync();
        // The API returns plain-text messages for 400s; fall back to the status code otherwise.
        var message = response.StatusCode == System.Net.HttpStatusCode.BadRequest && body.Length is > 0 and < 300 && !body.TrimStart().StartsWith('{')
            ? body.Trim('"')
            : $"Request failed ({(int)response.StatusCode} {response.StatusCode}).";
        throw new ClosetApiException(message);
    }

    private record PhotoResult(string PhotoUrl);
}

public class ClosetApiException(string message) : Exception(message);
