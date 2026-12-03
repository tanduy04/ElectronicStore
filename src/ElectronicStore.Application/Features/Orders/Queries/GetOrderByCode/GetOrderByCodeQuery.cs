using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Orders.Queries.GetOrderByCode;

public sealed record GetOrderByCodeQuery(string OrderCode) : IRequest<Result<OrderResponse>>;
