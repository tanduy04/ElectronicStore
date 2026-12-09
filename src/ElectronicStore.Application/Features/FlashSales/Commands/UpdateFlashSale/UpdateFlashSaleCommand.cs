using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.FlashSales.Commands.UpdateFlashSale;

/// <summary>Changes the name, description and hours; the items stay as they are.</summary>
public sealed record UpdateFlashSaleCommand(
    int FlashSaleId,
    string? FlashSaleName,
    string? Description,
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime) : IRequest<Result>, IFlashSaleScheduleInput, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Products];
}
