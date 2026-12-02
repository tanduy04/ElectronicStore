using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Products;

public sealed record GetProductStockQuery(int ProductId) : IRequest<Result<ProductStockResponse>>;

internal sealed class GetProductStockQueryHandler(IAppDbContext db)
    : IRequestHandler<GetProductStockQuery, Result<ProductStockResponse>>
{
    public async Task<Result<ProductStockResponse>> Handle(
        GetProductStockQuery request, CancellationToken cancellationToken)
    {
        var stock = await db.Products
            .Where(p => p.ProductId == request.ProductId)
            .Select(p => new ProductStockResponse(p.StockQuantity))
            .FirstOrDefaultAsync(cancellationToken);

        return stock is null ? ProductErrors.NotFound : stock;
    }
}
