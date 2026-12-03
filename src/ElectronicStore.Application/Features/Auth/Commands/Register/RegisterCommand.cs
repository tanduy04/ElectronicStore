using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Auth.Commands.Register;

/// <summary>
/// Creates a customer account. A guest who already ordered with this phone number gets the account
/// on their existing customer record, so their order history follows them.
/// </summary>
public sealed record RegisterCommand(
    string? Username, string? Password, string? Email, string? PhoneNumber, string? FullName) : IRequest<Result>;
