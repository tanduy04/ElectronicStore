using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Brands.Queries.SearchBrands;

/// <summary>Brands whose name contains <paramref name="Name"/>; no match is a not-found error.</summary>
public sealed record SearchBrandsQuery(string? Name) : IRequest<Result<IReadOnlyList<BrandResponse>>>;
