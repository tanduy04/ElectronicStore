using ElectronicStore.Application.Common.Pagination;
using MediatR;

namespace ElectronicStore.Application.Features.Orders.Queries.GetOrders;

/// <summary>
/// All orders, newest first, optionally only those in <paramref name="Status"/> (any letter case;
/// an unknown status matches nothing).
/// </summary>
public sealed record GetOrdersQuery(string? Status, int Page, int PageSize)
    : IRequest<PagedList<OrderResponse>>, IPagedQuery;
