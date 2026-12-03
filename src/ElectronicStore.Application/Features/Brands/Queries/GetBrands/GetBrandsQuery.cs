using MediatR;

namespace ElectronicStore.Application.Features.Brands.Queries.GetBrands;

/// <summary>All brands, or only those with products in <paramref name="CategoryId"/>.</summary>
public sealed record GetBrandsQuery(int? CategoryId = null) : IRequest<IReadOnlyList<BrandResponse>>;
