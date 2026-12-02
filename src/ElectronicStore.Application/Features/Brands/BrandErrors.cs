using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.Brands;

internal static class BrandErrors
{
    public static readonly Error NotFound = Error.NotFound("Brand.NotFound", "Brand not found.");

    public static readonly Error NoMatch = Error.NotFound("Brand.NoMatch", "Not found");

    public static readonly Error HasProducts = Error.Failure(
        "Brand.HasProducts", "Cannot delete brand because there are products associated with it.");
}
