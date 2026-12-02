using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Products;

/// <summary>
/// Soft delete, refused once the product is in a cart or an order. Images and their files are
/// kept for a restore, so they must not be loaded here: removing the product would delete them.
/// </summary>
public sealed record DeleteProductCommand(int ProductId) : IRequest<Result>;

internal sealed class DeleteProductCommandHandler(IAppDbContext db) : IRequestHandler<DeleteProductCommand, Result>
{
    public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.ProductId == request.ProductId, cancellationToken);
        if (product is null)
            return ProductErrors.NotFound;

        if (await db.Carts.AnyAsync(c => c.ProductId == request.ProductId, cancellationToken)
            || await db.OrderDetails.AnyAsync(d => d.ProductId == request.ProductId, cancellationToken))
            return ProductErrors.Purchased;

        db.Products.Remove(product);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
