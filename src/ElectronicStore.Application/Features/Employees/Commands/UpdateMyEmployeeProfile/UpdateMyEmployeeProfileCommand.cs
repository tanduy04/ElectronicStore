using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Employees.Commands.UpdateMyEmployeeProfile;

/// <summary>The caller edits their own details; the avatar is replaced only when a new one is sent.</summary>
public sealed record UpdateMyEmployeeProfileCommand(
    string? Email,
    string? PhoneNumber,
    string? Address,
    string? FullName,
    DateOnly? BirthDate,
    ImageUpload? Avatar) : IRequest<Result>;
