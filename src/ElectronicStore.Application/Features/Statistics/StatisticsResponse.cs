namespace ElectronicStore.Application.Features.Statistics;

/// <summary>Revenue (delivered orders) against expense (delivered imports) for one period.</summary>
public sealed record StatisticsResponse(string Type, string Period, decimal TotalRevenue, decimal TotalExpense, decimal Profit);
