using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales;

public sealed record FlashSaleItemInput(int ProductId, decimal SellPrice, int Quantity);

/// <summary>Schedules a flash sale with its products, all saved together.</summary>
public sealed record CreateFlashSaleCommand(
    string? FlashSaleName,
    string? Description,
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime,
    IReadOnlyList<FlashSaleItemInput>? Items) : IRequest<Result>, IFlashSaleScheduleInput;

internal sealed class CreateFlashSaleCommandValidator : AbstractValidator<CreateFlashSaleCommand>
{
    public CreateFlashSaleCommandValidator()
    {
        Include(new FlashSaleScheduleValidator());
        RuleFor(c => c.Items).NotEmpty().WithMessage("Flash sale must have at least one item.");
        RuleFor(c => c.Items)
            .Must(items => items!.Select(i => i.ProductId).Distinct().Count() == items!.Count)
            .When(c => c.Items is { Count: > 0 })
            .WithMessage("Each product can appear only once in a flash sale.");
        RuleForEach(c => c.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.SellPrice).SellPriceRules();
            item.RuleFor(i => i.Quantity).QuantityRules();
        });
    }
}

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
