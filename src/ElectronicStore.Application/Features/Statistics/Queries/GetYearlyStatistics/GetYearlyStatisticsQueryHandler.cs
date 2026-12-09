using ElectronicStore.Application.Abstractions.Data;
using MediatR;

namespace ElectronicStore.Application.Features.Statistics.Queries.GetYearlyStatistics;

internal sealed class GetYearlyStatisticsQueryHandler(IAppDbContext db, TimeProvider clock)
    : IRequestHandler<GetYearlyStatisticsQuery, StatisticsResponse>
{
    public Task<StatisticsResponse> Handle(GetYearlyStatisticsQuery request, CancellationToken cancellationToken)
    {
        var start = new DateTime(request.Year ?? clock.GetLocalNow().Year, 1, 1);
        return db.CalculateAsync("Year", start.Year.ToString(), start, start.AddYears(1), cancellationToken);
    }
}
