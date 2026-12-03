using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Carts.Commands.ClearCart;

internal sealed class ClearCartCommandHandler(IAppDbContext db, ICurrentUser user) : IRequestHandler<ClearCartCommand>
{
    public async Task Handle(ClearCartCommand request, CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        await db.Carts.Where(c => c.CartId == accountId).ExecuteDeleteAsync(cancellationToken);
    }
}
