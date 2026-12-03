using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.FlashSales.Queries.GetFlashSalePrice;

/// <summary>The unit price right now: the flash sale price while enough units are left at it, else the normal price.</summary>
public sealed record GetFlashSalePriceQuery(int ProductId, int Quantity) : IRequest<Result<decimal>>;
