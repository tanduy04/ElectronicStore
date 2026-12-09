using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.FlashSales.Commands.AddFlashSaleItem;

public sealed record AddFlashSaleItemCommand(int FlashSaleId, int ProductId, decimal SellPrice, int Quantity)
    : IRequest<Result>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Products];
}
