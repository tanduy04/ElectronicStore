using MediatR;

namespace ElectronicStore.Application.Features.FlashSales.Queries.GetFlashSales;

public sealed record GetFlashSalesQuery : IRequest<IReadOnlyList<FlashSaleResponse>>;
