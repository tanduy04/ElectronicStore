namespace ElectronicStore.Api.Dto;

/// <summary>Multipart form for creating or updating a category; validated by the use case.</summary>
public sealed class CategoryDto
{
    public string? CategoryName { get; set; }

    public IFormFile? CategoryImage { get; set; }

    public bool IsActive { get; set; } = true;
}
