using ElectronicStore.Application.Abstractions.Authentication;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using ElectronicStore.Domain.Constants;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Employees.Commands.CreateEmployee;

internal sealed class CreateEmployeeCommandHandler(IAppDbContext db, IPasswordHasher passwordHasher, IEmailService emails)
    : IRequestHandler<CreateEmployeeCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        if (await db.IsEmailTakenAsync(request.Email!, null, cancellationToken))
            return AccountErrors.EmailTaken;

        if (await db.IsUsernameTakenAsync(request.Username!, cancellationToken))
            return AccountErrors.UsernameTaken;

        if (await db.IsEmployeePhoneTakenAsync(request.PhoneNumber!, null, cancellationToken))
            return AccountErrors.PhoneTaken;

        var roleId = await db.Roles
            .Where(r => r.RoleName == RoleNames.Employee)
            .Select(r => r.RoleId)
            .SingleAsync(cancellationToken);

        var password = PasswordGenerator.Generate();
        var account = Account.Create(request.Username!, request.Email!, passwordHasher.Hash(password), roleId);
        account.SetActive(request.IsActive);

        var employee = Employee.Hire(account, request.FullName!, request.BirthDate, request.PhoneNumber!, request.ToJob());
        db.Employees.Add(employee);

        // Mail first: if it cannot be sent, nothing is created and the admin can simply try again.
        await emails.SendNewPasswordAsync(account.Email, account.Username, password, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return employee.EmployeeId;
    }
}
