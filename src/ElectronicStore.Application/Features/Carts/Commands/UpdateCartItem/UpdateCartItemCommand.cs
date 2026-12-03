using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Carts.Commands.UpdateCartItem;

/// <summary>Sets how many units of a product already in the caller's cart they want.</summary>
public sealed record UpdateCartItemCommand(int ProductId, int Quantity) : IRequest<Result>;
