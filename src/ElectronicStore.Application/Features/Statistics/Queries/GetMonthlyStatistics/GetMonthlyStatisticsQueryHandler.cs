using ElectronicStore.Application.Abstractions.Data;
using MediatR;

namespace ElectronicStore.Application.Features.Statistics.Queries.GetMonthlyStatistics;

internal sealed class GetMonthlyStatisticsQueryHandler(IAppDbContext db, TimeProvider clock)
    : IRequestHandler<GetMonthlyStatisticsQuery, StatisticsResponse>
{
    public Task<StatisticsResponse> Handle(GetMonthlyStatisticsQuery request, CancellationToken cancellationToken)
    {
        var now = clock.GetLocalNow().DateTime;
        var start = new DateTime(request.Year ?? now.Year, request.Month ?? now.Month, 1);
        return db.CalculateAsync("Month", $"{start.Month}/{start.Year}", start, start.AddMonths(1), cancellationToken);
    }
}
