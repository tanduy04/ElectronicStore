using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Customers;

/// <summary>Staff edit contact details; for members also the login email and whether it may log in.</summary>
public sealed record UpdateCustomerCommand(
    int CustomerId, string? Email, string? PhoneNumber, bool IsActive, string? Address, string? FullName)
    : IRequest<Result>;

internal sealed class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerCommandValidator()
    {
        RuleFor(c => c.Email).AccountEmail();
        RuleFor(c => c.PhoneNumber).PhoneNumber();
        RuleFor(c => c.Address).Address();
        RuleFor(c => c.FullName).PersonName();
    }
}

internal sealed class UpdateCustomerCommandHandler(IAppDbContext db) : IRequestHandler<UpdateCustomerCommand, Result>
{
    public async Task<Result> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await db.Customers
            .Include(c => c.Account)
            .FirstOrDefaultAsync(c => c.CustomerId == request.CustomerId, cancellationToken);
        if (customer is null)
            return CustomerErrors.NotFound;

        var account = customer.Account;
        if (account is not null && await db.IsEmailTakenAsync(request.Email!, account.AccountId, cancellationToken))
            return AccountErrors.EmailTaken;

        if (await db.IsCustomerPhoneTakenAsync(request.PhoneNumber!, customer.CustomerId, cancellationToken))
            return AccountErrors.PhoneTaken;

        customer.UpdateContact(request.FullName, request.PhoneNumber!, request.Address);
        if (account is not null)
        {
            account.ChangeEmail(request.Email!);
            account.SetActive(request.IsActive);
        }

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
