using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Auth.Commands.RefreshToken;

/// <summary>Trades a refresh token for new tokens; the old refresh token stops working.</summary>
public sealed record RefreshTokenCommand(string? RefreshToken) : IRequest<Result<TokenResponse>>;
