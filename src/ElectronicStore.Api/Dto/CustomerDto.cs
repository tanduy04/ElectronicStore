using ElectronicStore.Api.Common;
using ElectronicStore.Application.Features.Customers.Commands.UpdateCustomer;
using ElectronicStore.Application.Features.Customers.Commands.UpdateMyCustomerProfile;

namespace ElectronicStore.Api.Dto;

/// <summary>Form staff use to edit a customer; validated by the use case.</summary>
public sealed class CustomerDto
{
    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public bool IsActive { get; set; }

    public string? Address { get; set; }

    public string? FullName { get; set; }

    public UpdateCustomerCommand ToCommand(int customerId) =>
        new(customerId, Email, PhoneNumber, IsActive, Address, FullName);
}

/// <summary>Form a customer uses to edit their own profile; the avatar is optional.</summary>
public sealed class CustomerProfileDto
{
    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }

    public string? FullName { get; set; }

    public IFormFile? Avatar { get; set; }

    public DateOnly? BirthDate { get; set; }

    public byte? Gender { get; set; }

    public UpdateMyCustomerProfileCommand ToCommand() =>
        new(Email, PhoneNumber, Address, FullName, BirthDate, Gender, Avatar.ToImageUpload());
}
