using System.Linq.Expressions;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales;

internal static class FlashSaleRules
{
    /// <summary>
    /// An item is on sale today, inside the sale hours (shop local time), while at least
    /// <paramref name="quantity"/> units are left at the sale price.
    /// </summary>
    public static Expression<Func<FlashSaleItem, bool>> OnSaleAt(DateTime localNow, int quantity = 1)
    {
        var today = DateOnly.FromDateTime(localNow);
        var time = TimeOnly.FromDateTime(localNow);

        return item => item.FlashSale.DateSale == today
                       && item.FlashSale.StartTime <= time
                       && item.FlashSale.EndTime >= time
                       && item.Quantity >= quantity;
    }

    /// <summary>Two sales may not share any minute of the same day; <paramref name="exceptId"/> is the sale being edited.</summary>
    public static Task<bool> OverlapsAnotherSaleAsync(
        this IAppDbContext db, FlashSaleSchedule schedule, int? exceptId, CancellationToken cancellationToken) =>
        db.FlashSales.AnyAsync(fs => fs.FlashSaleId != exceptId
                                     && fs.DateSale == schedule.Date
                                     && fs.StartTime < schedule.EndTime
                                     && schedule.StartTime < fs.EndTime, cancellationToken);
}

/// <summary>What staff send to schedule a flash sale.</summary>
internal interface IFlashSaleScheduleInput
{
    string? FlashSaleName { get; }

    string? Description { get; }

    DateOnly Date { get; }

    TimeOnly StartTime { get; }

    TimeOnly EndTime { get; }
}

internal sealed class FlashSaleScheduleValidator : AbstractValidator<IFlashSaleScheduleInput>
{
    public FlashSaleScheduleValidator()
    {
        RuleFor(s => s.FlashSaleName).MaximumLength(100);
        RuleFor(s => s.Description).MaximumLength(500);
        RuleFor(s => s.Date).NotEmpty();
        RuleFor(s => s.EndTime).GreaterThan(s => s.StartTime).WithMessage("End time must be after start time.");
    }
}

/// <summary>Sale price and units of one product in a sale.</summary>
internal static class FlashSaleItemRules
{
    private const string Message = "Quantity and Sell Price must be greater than zero.";

    public static void SellPriceRules<T>(this IRuleBuilder<T, decimal> rule) => rule.GreaterThan(0).WithMessage(Message);

    public static void QuantityRules<T>(this IRuleBuilder<T, int> rule) => rule.GreaterThan(0).WithMessage(Message);
}

internal static class FlashSaleInputExtensions
{
    public static FlashSaleSchedule ToSchedule(this IFlashSaleScheduleInput input) =>
        new(input.FlashSaleName, input.Description, input.Date, input.StartTime, input.EndTime);
}
