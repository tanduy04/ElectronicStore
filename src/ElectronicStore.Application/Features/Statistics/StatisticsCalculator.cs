using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Statistics;

/// <summary>Sums revenue and expense over a half-open date range.</summary>
internal static class StatisticsCalculator
{
    /// <summary>
    /// Range comparisons (instead of <c>.Date</c>/<c>.Year</c>) keep the filters index friendly.
    /// </summary>
    public static async Task<StatisticsResponse> CalculateAsync(
        this IAppDbContext db, string type, string period, DateTime from, DateTime to, CancellationToken cancellationToken)
    {
        var revenue = await db.Orders
            .Where(o => o.Status == OrderStatus.Delivered && o.OrderDate >= from && o.OrderDate < to)
            .SumAsync(o => (decimal?)o.TotalAmount, cancellationToken) ?? 0;

        var expense = await db.Imports
            .Where(i => i.Status == ImportStatus.Delivered && i.ImportDate >= from && i.ImportDate < to)
            .SumAsync(i => (decimal?)i.TotalAmount, cancellationToken) ?? 0;

        return new StatisticsResponse(type, period, revenue, expense, revenue - expense);
    }
}
