using Microsoft.AspNetCore.Components.Forms;

namespace CluelessCloset.Components.Shared;

/// <summary>
/// What <see cref="ItemForm"/> hands back on save, besides the request it edits in place:
/// the chosen photo (if a new one was picked) and a brand name to create (if "+ New brand" was used).
/// </summary>
public record ItemFormResult(IBrowserFile? Photo, string? NewBrandName);
