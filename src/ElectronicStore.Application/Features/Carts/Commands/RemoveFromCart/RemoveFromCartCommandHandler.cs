using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Carts.Commands.RemoveFromCart;

internal sealed class RemoveFromCartCommandHandler(IAppDbContext db, ICurrentUser user)
    : IRequestHandler<RemoveFromCartCommand, Result>
{
    public async Task<Result> Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        var removed = await db.Carts
            .Where(c => c.CartId == accountId && c.ProductId == request.ProductId)
            .ExecuteDeleteAsync(cancellationToken);

        return removed == 0 ? CartErrors.ItemNotFound : Result.Success();
    }
}
