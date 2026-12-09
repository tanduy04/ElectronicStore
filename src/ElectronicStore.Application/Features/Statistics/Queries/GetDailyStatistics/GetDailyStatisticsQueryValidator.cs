using FluentValidation;

namespace ElectronicStore.Application.Features.Statistics.Queries.GetDailyStatistics;

internal sealed class GetDailyStatisticsQueryValidator : AbstractValidator<GetDailyStatisticsQuery>
{
    public GetDailyStatisticsQueryValidator()
    {
        RuleFor(q => q.Date).LessThan(new DateTime(StatisticsYear.Max + 1, 1, 1));
    }
}
