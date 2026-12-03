using MediatR;

namespace ElectronicStore.Application.Features.Carts.Queries.GetCart;

/// <summary>The caller's cart.</summary>
public sealed record GetCartQuery : IRequest<IReadOnlyList<CartItemResponse>>;
