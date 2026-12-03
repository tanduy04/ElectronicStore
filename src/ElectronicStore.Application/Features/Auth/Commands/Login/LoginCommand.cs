using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Auth.Commands.Login;

/// <summary>Starts a session: an access token and a refresh token for this device.</summary>
public sealed record LoginCommand(string? Username, string? Password) : IRequest<Result<TokenResponse>>;
