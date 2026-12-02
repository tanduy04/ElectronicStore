using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Application.Features.Categories;

public sealed record CategoryResponse(int CategoryId, string CategoryName, string ImageUrl, bool IsActive);

internal static class CategoryMappings
{
    public static CategoryResponse ToResponse(this Category category, IImageStorage images) =>
        new(
            category.CategoryId,
            category.CategoryName,
            images.GetUrl(ImageFolder.Categories, category.CategoryImage),
            category.IsActive);
}
