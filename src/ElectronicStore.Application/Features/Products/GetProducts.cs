using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Pagination;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.Products;

/// <summary>Products of a category, brand or supplier (any combination), inactive ones included.</summary>
public sealed record GetProductsQuery(
    int? CategoryId,
    int? BrandId,
    int? SupplierId,
    string? SortBy,
    string? SortOrder,
    int Page,
    int PageSize) : IRequest<PageResponse<ProductResponse>>, IPagedQuery;

internal sealed class GetProductsQueryValidator : AbstractValidator<GetProductsQuery>
{
    public GetProductsQueryValidator() => Include(new PagedQueryValidator());
}

internal sealed class GetProductsQueryHandler(IAppDbContext db, ProductReader reader)
    : IRequestHandler<GetProductsQuery, PageResponse<ProductResponse>>
{
    public Task<PageResponse<ProductResponse>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = db.Products.AsQueryable();

        if (request.CategoryId is { } categoryId)
            products = products.Where(p => p.CategoryId == categoryId);

        if (request.BrandId is { } brandId)
            products = products.Where(p => p.BrandId == brandId);

        if (request.SupplierId is { } supplierId)
            products = products.Where(p => p.SupplierId == supplierId);

        return reader.GetPageAsync(products, request.SortBy, request.SortOrder, request, cancellationToken);
    }
}
