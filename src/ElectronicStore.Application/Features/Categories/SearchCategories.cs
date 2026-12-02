using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Categories;

/// <summary>Categories whose name contains <paramref name="Name"/>; no match is a not-found error.</summary>
public sealed record SearchCategoriesQuery(string? Name) : IRequest<Result<IReadOnlyList<CategoryResponse>>>;

internal sealed class SearchCategoriesQueryValidator : AbstractValidator<SearchCategoriesQuery>
{
    public SearchCategoriesQueryValidator() =>
        RuleFor(q => q.Name).NotEmpty().WithMessage("Search term is required.");
}

internal sealed class SearchCategoriesQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<SearchCategoriesQuery, Result<IReadOnlyList<CategoryResponse>>>
{
    public async Task<Result<IReadOnlyList<CategoryResponse>>> Handle(
        SearchCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await db.Categories.AsNoTracking()
            .Where(c => c.CategoryName.Contains(request.Name!))
            .OrderBy(c => c.CategoryId)
            .ToListAsync(cancellationToken);

        if (categories.Count == 0)
            return CategoryErrors.NoMatch;

        return categories.Select(c => c.ToResponse(images)).ToList();
    }
}
