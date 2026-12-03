using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Auth.Commands.ChangePassword;

/// <summary>Changes the caller's password and ends every session, so each device logs in again.</summary>
public sealed record ChangePasswordCommand(string? OldPassword, string? NewPassword) : IRequest<Result>;
