using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Carts.Commands.RemoveFromCart;

public sealed record RemoveFromCartCommand(int ProductId) : IRequest<Result>;
