using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Products;

public sealed record GetProductByIdQuery(int ProductId) : IRequest<Result<ProductResponse>>;

internal sealed class GetProductByIdQueryHandler(ProductReader reader)
    : IRequestHandler<GetProductByIdQuery, Result<ProductResponse>>
{
    public async Task<Result<ProductResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken) =>
        await reader.FindAsync(request.ProductId, cancellationToken) is { } product ? product : ProductErrors.NotFound;
}
