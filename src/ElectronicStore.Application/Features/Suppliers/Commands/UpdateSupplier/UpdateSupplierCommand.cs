using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Suppliers.Commands.UpdateSupplier;

public sealed record UpdateSupplierCommand(
    int SupplierId, string? SupplierName, string? SupplierPhone, string? SupplierAddress) : IRequest<Result>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Suppliers];
}
