using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Imports.Commands.ChangeImportStatus;

internal sealed class ChangeImportStatusCommandHandler(IAppDbContext db)
    : IRequestHandler<ChangeImportStatusCommand, Result>
{
    public async Task<Result> Handle(ChangeImportStatusCommand request, CancellationToken cancellationToken)
    {
        var import = await db.Imports
            .Include(i => i.ImportDetails)
            .FirstOrDefaultAsync(i => i.ImportId == request.ImportId, cancellationToken);

        if (import is null)
            return ImportErrors.NotFound;

        if (!import.IsPending)
            return ImportErrors.NotPending;

        if (request.Status == ImportStatus.Delivered)
        {
            await RestockAsync(import, cancellationToken);
            import.Deliver();
        }
        else
        {
            import.Cancel();
        }

        // Stock and status change together.
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private async Task RestockAsync(Import import, CancellationToken cancellationToken)
    {
        var productIds = import.ImportDetails.Select(d => d.ProductId).ToList();

        // Goods that arrive still count for a product hidden or deleted since the order.
        var products = await db.Products
            .IgnoreQueryFilters()
            .Where(p => productIds.Contains(p.ProductId))
            .ToDictionaryAsync(p => p.ProductId, cancellationToken);

        foreach (var line in import.ImportDetails)
            products[line.ProductId].Restock(line.Quantity);
    }
}
