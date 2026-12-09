using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using MediatR;

namespace ElectronicStore.Application.Features.Suppliers.Queries.GetSuppliers;

public sealed record GetSuppliersQuery : IRequest<IReadOnlyList<SupplierResponse>>, ICacheableQuery
{
    string ICacheableQuery.CacheKey => "suppliers:list";

    IReadOnlyCollection<string> ICacheableQuery.CacheTags => [CacheTags.Suppliers];

    TimeSpan ICacheableQuery.CacheDuration => CacheDurations.Catalog;
}
