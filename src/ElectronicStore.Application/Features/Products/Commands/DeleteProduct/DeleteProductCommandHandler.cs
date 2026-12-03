using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Products.Commands.DeleteProduct;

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
