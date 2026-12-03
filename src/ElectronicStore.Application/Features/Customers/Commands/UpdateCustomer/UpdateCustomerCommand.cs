using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Customers.Commands.UpdateCustomer;

/// <summary>Staff edit contact details; for members also the login email and whether it may log in.</summary>
public sealed record UpdateCustomerCommand(
    int CustomerId, string? Email, string? PhoneNumber, bool IsActive, string? Address, string? FullName)
    : IRequest<Result>;
