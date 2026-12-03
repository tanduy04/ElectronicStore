using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales.Commands.CreateFlashSale;

internal sealed class CreateFlashSaleCommandHandler(IAppDbContext db) : IRequestHandler<CreateFlashSaleCommand, Result>
{
    public async Task<Result> Handle(CreateFlashSaleCommand request, CancellationToken cancellationToken)
    {
        var schedule = request.ToSchedule();
        if (await db.OverlapsAnotherSaleAsync(schedule, null, cancellationToken))
            return FlashSaleErrors.Overlaps;

        var items = request.Items!;
        var productIds = items.Select(i => i.ProductId).ToList();
        var existing = await db.Products
            .Where(p => productIds.Contains(p.ProductId))
            .Select(p => p.ProductId)
            .ToListAsync(cancellationToken);
        if (productIds.Except(existing).Select(id => (int?)id).FirstOrDefault() is { } missing)
            return FlashSaleErrors.MissingProduct(missing);

        var flashSale = FlashSale.Create(schedule);
        foreach (var item in items)
            flashSale.AddItem(item.ProductId, item.SellPrice, item.Quantity);

        db.FlashSales.Add(flashSale);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
