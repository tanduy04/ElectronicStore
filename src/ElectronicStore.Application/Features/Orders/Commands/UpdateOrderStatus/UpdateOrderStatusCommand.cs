using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Enums;
using MediatR;

namespace ElectronicStore.Application.Features.Orders.Commands.UpdateOrderStatus;

/// <summary>Moves an order one step forward; null when the client sent an unknown status.</summary>
public sealed record UpdateOrderStatusCommand(string OrderCode, OrderStatus? NewStatus) : IRequest<Result>;
