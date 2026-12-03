using ElectronicStore.Application.Abstractions.Authentication;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using ElectronicStore.Domain.Constants;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Auth;

/// <summary>
/// Creates a customer account. A guest who already ordered with this phone number gets the account
/// on their existing customer record, so their order history follows them.
/// </summary>
public sealed record RegisterCommand(
    string? Username, string? Password, string? Email, string? PhoneNumber, string? FullName) : IRequest<Result>;

internal sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(c => c.Username).Username()
            .MinimumLength(8).WithMessage("Username must be at least 8 characters long");
        RuleFor(c => c.Password).StrongPassword();
        RuleFor(c => c.Email).AccountEmail();
        RuleFor(c => c.PhoneNumber).PhoneNumber();
        RuleFor(c => c.FullName).NotEmpty().PersonName();
    }
}

internal sealed class RegisterCommandHandler(IAppDbContext db, IPasswordHasher passwordHasher)
    : IRequestHandler<RegisterCommand, Result>
{
    public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var phone = request.PhoneNumber!;

        if (await db.IsEmailTakenAsync(request.Email!, null, cancellationToken))
            return AccountErrors.EmailTaken;

        if (await db.IsUsernameTakenAsync(request.Username!, cancellationToken))
            return AccountErrors.UsernameTaken;

        if (await db.Customers.AnyAsync(c => c.Phone == phone && c.AccountId != null, cancellationToken))
            return AccountErrors.PhoneTaken;

        var roleId = await db.Roles
            .Where(r => r.RoleName == RoleNames.Customer)
            .Select(r => r.RoleId)
            .SingleAsync(cancellationToken);

        var account = Account.Create(request.Username!, request.Email!, passwordHasher.Hash(request.Password!), roleId);
        db.Accounts.Add(account);

        var guest = await db.Customers
            .FirstOrDefaultAsync(c => c.Phone == phone && c.AccountId == null, cancellationToken);
        if (guest is null)
            db.Customers.Add(Customer.Register(account, request.FullName!, phone));
        else
            guest.LinkAccount(account, request.FullName!);

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
