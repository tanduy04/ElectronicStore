using ElectronicStore.Application.Abstractions.Data;
using MediatR;

namespace ElectronicStore.Application.Features.Statistics.Queries.GetDailyStatistics;

internal sealed class GetDailyStatisticsQueryHandler(IAppDbContext db, TimeProvider clock)
    : IRequestHandler<GetDailyStatisticsQuery, StatisticsResponse>
{
    public Task<StatisticsResponse> Handle(GetDailyStatisticsQuery request, CancellationToken cancellationToken)
    {
        var day = (request.Date ?? clock.GetLocalNow().DateTime).Date;
        return db.CalculateAsync("Day", day.ToString("yyyy-MM-dd"), day, day.AddDays(1), cancellationToken);
    }
}
