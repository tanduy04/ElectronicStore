using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Carts.Commands.AddToCart;

internal sealed class AddToCartCommandHandler(IAppDbContext db, ICurrentUser user)
    : IRequestHandler<AddToCartCommand, Result>
{
    public async Task<Result> Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        var line = await db.Carts.FirstOrDefaultAsync(
            c => c.CartId == accountId && c.ProductId == request.ProductId, cancellationToken);

        var total = (line?.Quantity ?? 0) + request.Quantity;
        if (await db.CheckAsync(request.ProductId, total, cancellationToken) is { } error)
            return error;

        if (line is null)
            db.Carts.Add(Cart.Create(accountId, request.ProductId, request.Quantity));
        else
            line.Add(request.Quantity);

        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
