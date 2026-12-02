using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.Categories;

internal static class CategoryErrors
{
    public static readonly Error NotFound = Error.NotFound("Category.NotFound", "Category not found.");

    public static readonly Error NoMatch = Error.NotFound("Category.NoMatch", "Not found");

    public static readonly Error HasProducts = Error.Failure(
        "Category.HasProducts", "Cannot delete category because there are products associated with it.");
}
