using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.FlashSales;

/// <summary>Today's sales that have not ended yet, and tomorrow's.</summary>
public sealed record GetUpcomingFlashSalesQuery : IRequest<Result<UpcomingFlashSalesResponse>>;

internal sealed class GetUpcomingFlashSalesQueryHandler(IAppDbContext db, IImageStorage images, TimeProvider clock)
    : IRequestHandler<GetUpcomingFlashSalesQuery, Result<UpcomingFlashSalesResponse>>
{
    public async Task<Result<UpcomingFlashSalesResponse>> Handle(
        GetUpcomingFlashSalesQuery request, CancellationToken cancellationToken)
    {
        var localNow = clock.GetLocalNow().DateTime;
        var today = DateOnly.FromDateTime(localNow);
        var tomorrow = today.AddDays(1);
        var time = TimeOnly.FromDateTime(localNow);

        var sales = await db.FlashSales
            .Where(fs => (fs.DateSale == today && fs.EndTime > time) || fs.DateSale == tomorrow)
            .ToResponsesAsync(images, cancellationToken);

        if (sales.Count == 0)
            return FlashSaleErrors.NoneUpcoming;

        return new UpcomingFlashSalesResponse(
            sales.Where(s => s.DateSale == today).ToList(),
            sales.Where(s => s.DateSale == tomorrow).ToList());
    }
}
