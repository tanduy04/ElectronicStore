using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Auth.Commands.ResetPassword;

/// <summary>Sets a new password with the token from a reset link and ends every session of the account.</summary>
public sealed record ResetPasswordCommand(string? Token, string? NewPassword) : IRequest<Result>;
