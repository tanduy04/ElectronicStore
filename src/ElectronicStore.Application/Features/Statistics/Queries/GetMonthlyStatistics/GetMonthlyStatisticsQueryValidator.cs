using FluentValidation;

namespace ElectronicStore.Application.Features.Statistics.Queries.GetMonthlyStatistics;

internal sealed class GetMonthlyStatisticsQueryValidator : AbstractValidator<GetMonthlyStatisticsQuery>
{
    public GetMonthlyStatisticsQueryValidator()
    {
        RuleFor(q => q.Month).InclusiveBetween(1, 12);
        RuleFor(q => q.Year).InclusiveBetween(StatisticsYear.Min, StatisticsYear.Max);
    }
}
