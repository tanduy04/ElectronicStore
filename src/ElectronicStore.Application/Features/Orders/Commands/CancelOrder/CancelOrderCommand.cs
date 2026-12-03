using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Orders.Commands.CancelOrder;

/// <summary>Cancels a pending order. Customers can only cancel their own orders.</summary>
public sealed record CancelOrderCommand(string OrderCode) : IRequest<Result>;
