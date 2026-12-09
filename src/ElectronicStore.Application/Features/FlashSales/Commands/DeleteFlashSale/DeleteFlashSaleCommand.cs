using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.FlashSales.Commands.DeleteFlashSale;

/// <summary>Moves the sale to the recycle bin; its items stay, hidden with it, so a restore brings them back.</summary>
public sealed record DeleteFlashSaleCommand(int FlashSaleId) : IRequest<Result>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Products];
}
