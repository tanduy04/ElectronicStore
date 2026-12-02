namespace ElectronicStore.Api.Dto;

/// <summary>Multipart form for creating or updating a banner; the image is optional on update.</summary>
public sealed class BannerDto
{
    public string? BannerName { get; set; }

    public IFormFile? ImageFile { get; set; }
}
