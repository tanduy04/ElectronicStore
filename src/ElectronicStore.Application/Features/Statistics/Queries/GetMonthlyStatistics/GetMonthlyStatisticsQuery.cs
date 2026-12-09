using MediatR;

namespace ElectronicStore.Application.Features.Statistics.Queries.GetMonthlyStatistics;

/// <summary>Statistics for one month; the current month/year fills in what is missing.</summary>
public sealed record GetMonthlyStatisticsQuery(int? Month, int? Year) : IRequest<StatisticsResponse>;
