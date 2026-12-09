using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.FlashSales.Commands.CreateFlashSale;

/// <summary>Schedules a flash sale with its products, all saved together.</summary>
public sealed record CreateFlashSaleCommand(
    string? FlashSaleName,
    string? Description,
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime,
    IReadOnlyList<FlashSaleItemInput>? Items) : IRequest<Result>, IFlashSaleScheduleInput, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Products];
}
