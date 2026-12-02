using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Brands;

/// <summary>Brands whose name contains <paramref name="Name"/>; no match is a not-found error.</summary>
public sealed record SearchBrandsQuery(string? Name) : IRequest<Result<IReadOnlyList<BrandResponse>>>;

internal sealed class SearchBrandsQueryValidator : AbstractValidator<SearchBrandsQuery>
{
    public SearchBrandsQueryValidator() =>
        RuleFor(q => q.Name).NotEmpty().WithMessage("Search term is required.");
}

internal sealed class SearchBrandsQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<SearchBrandsQuery, Result<IReadOnlyList<BrandResponse>>>
{
    public async Task<Result<IReadOnlyList<BrandResponse>>> Handle(
        SearchBrandsQuery request, CancellationToken cancellationToken)
    {
        var brands = await db.Brands.AsNoTracking()
            .Where(b => b.BrandName.Contains(request.Name!))
            .OrderBy(b => b.BrandId)
            .ToListAsync(cancellationToken);

        if (brands.Count == 0)
            return BrandErrors.NoMatch;

        return brands.Select(b => b.ToResponse(images)).ToList();
    }
}
