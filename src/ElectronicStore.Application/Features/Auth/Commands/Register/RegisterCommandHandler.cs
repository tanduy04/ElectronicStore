using ElectronicStore.Application.Abstractions.Authentication;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using ElectronicStore.Domain.Constants;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Auth.Commands.Register;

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
