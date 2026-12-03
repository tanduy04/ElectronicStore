using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.FlashSales.Commands.DeleteFlashSaleItem;

/// <summary>Takes a product out of a sale; the audit log keeps its old price and quantity.</summary>
public sealed record DeleteFlashSaleItemCommand(int ItemId) : IRequest<Result>;
