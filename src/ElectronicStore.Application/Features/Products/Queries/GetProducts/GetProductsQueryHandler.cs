using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Pagination;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.Products.Queries.GetProducts;

internal sealed class GetProductsQueryHandler(IAppDbContext db, ProductReader reader)
    : IRequestHandler<GetProductsQuery, PagedList<ProductResponse>>
{
    public Task<PagedList<ProductResponse>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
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
