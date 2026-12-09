using MediatR;

namespace ElectronicStore.Application.Features.Statistics.Queries.GetYearlyStatistics;

/// <summary>Statistics for one year; the current year when none is given.</summary>
public sealed record GetYearlyStatisticsQuery(int? Year) : IRequest<StatisticsResponse>;
