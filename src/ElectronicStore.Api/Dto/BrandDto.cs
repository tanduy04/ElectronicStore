namespace ElectronicStore.Api.Dto;

/// <summary>Multipart form for creating or updating a brand; validated by the use case.</summary>
public sealed class BrandDto
{
    public string? BrandName { get; set; }

    public IFormFile? BrandImage { get; set; }

    public bool IsActive { get; set; } = true;
}
