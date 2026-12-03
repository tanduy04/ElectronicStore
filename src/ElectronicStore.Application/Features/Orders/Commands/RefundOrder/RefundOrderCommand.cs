using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Orders.Commands.RefundOrder;

/// <summary>Records that the money of a cancelled, paid order went back to the customer.</summary>
public sealed record RefundOrderCommand(string OrderCode) : IRequest<Result>;
