using MediatR;

namespace ElectronicStore.Application.Features.Statistics.Queries.GetDailyStatistics;

/// <summary>Statistics for one day; today when no date is given.</summary>
public sealed record GetDailyStatisticsQuery(DateTime? Date) : IRequest<StatisticsResponse>;
