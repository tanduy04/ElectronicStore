using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.FlashSales.Queries.GetFlashSaleById;

public sealed record GetFlashSaleByIdQuery(int FlashSaleId) : IRequest<Result<FlashSaleResponse>>;
