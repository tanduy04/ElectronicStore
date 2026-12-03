using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Categories.Queries.SearchCategories;

/// <summary>Categories whose name contains <paramref name="Name"/>; no match is a not-found error.</summary>
public sealed record SearchCategoriesQuery(string? Name) : IRequest<Result<IReadOnlyList<CategoryResponse>>>;
