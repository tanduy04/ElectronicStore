using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Suppliers.Commands.CreateSupplier;

public sealed record CreateSupplierCommand(string? SupplierName, string? SupplierPhone, string? SupplierAddress)
    : IRequest<Result<int>>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Suppliers];
}
