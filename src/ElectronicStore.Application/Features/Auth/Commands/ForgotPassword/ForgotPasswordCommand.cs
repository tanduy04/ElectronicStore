using MediatR;

namespace ElectronicStore.Application.Features.Auth.Commands.ForgotPassword;

/// <summary>
/// Emails a link to choose a new password. Answers the same whether or not the email is registered,
/// so nobody can find out which emails have an account.
/// </summary>
public sealed record ForgotPasswordCommand(string? Email) : IRequest;
