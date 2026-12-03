using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Carts.Commands.AddToCart;

/// <summary>Puts units of a product in the caller's cart, on top of those already there.</summary>
public sealed record AddToCartCommand(int ProductId, int Quantity = 1) : IRequest<Result>;
