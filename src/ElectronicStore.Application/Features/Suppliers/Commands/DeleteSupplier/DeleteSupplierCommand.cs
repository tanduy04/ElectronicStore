using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Suppliers.Commands.DeleteSupplier;

/// <summary>Soft delete; import history may keep pointing at the supplier, live products may not.</summary>
public sealed record DeleteSupplierCommand(int SupplierId) : IRequest<Result>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Suppliers];
}
