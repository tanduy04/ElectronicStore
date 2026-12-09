using FluentValidation;

namespace ElectronicStore.Application.Features.Statistics.Queries.GetYearlyStatistics;

internal sealed class GetYearlyStatisticsQueryValidator : AbstractValidator<GetYearlyStatisticsQuery>
{
    public GetYearlyStatisticsQueryValidator()
    {
        RuleFor(q => q.Year).InclusiveBetween(StatisticsYear.Min, StatisticsYear.Max);
    }
}
