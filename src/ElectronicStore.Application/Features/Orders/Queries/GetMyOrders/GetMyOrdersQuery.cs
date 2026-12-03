using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Orders.Queries.GetMyOrders;

/// <summary>The calling customer's orders, newest first.</summary>
public sealed record GetMyOrdersQuery : IRequest<Result<IReadOnlyList<OrderResponse>>>;
