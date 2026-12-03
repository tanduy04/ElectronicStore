using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Carts.Commands.UpdateCartItem;

internal sealed class UpdateCartItemCommandHandler(IAppDbContext db, ICurrentUser user)
    : IRequestHandler<UpdateCartItemCommand, Result>
{
    public async Task<Result> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        var line = await db.Carts.FirstOrDefaultAsync(
            c => c.CartId == accountId && c.ProductId == request.ProductId, cancellationToken);

        if (line is null)
            return CartErrors.ItemNotFound;

        if (await db.CheckAsync(request.ProductId, request.Quantity, cancellationToken) is { } error)
            return error;

        line.ChangeQuantity(request.Quantity);
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
