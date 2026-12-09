namespace ElectronicStore.Application.Features.Statistics;

/// <summary>Years a statistics period may start in (the next one must still fit in <see cref="DateTime"/>).</summary>
internal static class StatisticsYear
{
    public const int Min = 1;
    public const int Max = 9998;
}
