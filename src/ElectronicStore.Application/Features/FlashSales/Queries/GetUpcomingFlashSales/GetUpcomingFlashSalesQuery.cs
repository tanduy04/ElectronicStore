using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.FlashSales.Queries.GetUpcomingFlashSales;

/// <summary>Today's sales that have not ended yet, and tomorrow's.</summary>
public sealed record GetUpcomingFlashSalesQuery : IRequest<Result<UpcomingFlashSalesResponse>>;
