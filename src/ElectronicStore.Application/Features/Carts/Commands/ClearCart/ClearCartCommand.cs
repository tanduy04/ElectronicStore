using MediatR;

namespace ElectronicStore.Application.Features.Carts.Commands.ClearCart;

/// <summary>Empties the caller's cart.</summary>
public sealed record ClearCartCommand : IRequest;
