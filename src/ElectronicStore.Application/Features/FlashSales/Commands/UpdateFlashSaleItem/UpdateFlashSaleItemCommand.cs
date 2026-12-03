using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.FlashSales.Commands.UpdateFlashSaleItem;

public sealed record UpdateFlashSaleItemCommand(int ItemId, decimal SellPrice, int Quantity) : IRequest<Result>;
