using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Customers.Commands.UpdateMyCustomerProfile;

/// <summary>The caller edits their own details; the avatar is replaced only when a new one is sent.</summary>
public sealed record UpdateMyCustomerProfileCommand(
    string? Email,
    string? PhoneNumber,
    string? Address,
    string? FullName,
    DateOnly? BirthDate,
    byte? Gender,
    ImageUpload? Avatar) : IRequest<Result>;
