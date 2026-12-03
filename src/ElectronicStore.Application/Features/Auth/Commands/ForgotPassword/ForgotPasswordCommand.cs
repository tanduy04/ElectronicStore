using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Auth.Commands.ForgotPassword;

/// <summary>Emails a new random password and ends every session of the account.</summary>
public sealed record ForgotPasswordCommand(string? Email) : IRequest<Result>;
