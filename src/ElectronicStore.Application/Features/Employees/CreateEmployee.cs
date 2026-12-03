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

namespace ElectronicStore.Application.Features.Employees;

/// <summary>Hires an employee with a new account; the random first password is emailed to them.</summary>
public sealed record CreateEmployeeCommand(
    string? FullName,
    DateOnly BirthDate,
    string? Address,
    string? Position,
    decimal Salary,
    DateOnly HireDate,
    bool IsActive,
    string? Username,
    string? Email,
    string? PhoneNumber) : IRequest<Result<int>>, IEmployeeJobInput;

internal sealed class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
{
    public CreateEmployeeCommandValidator()
    {
        Include(new EmployeeJobInputValidator());
        RuleFor(c => c.FullName).NotEmpty();
        RuleFor(c => c.BirthDate).NotEmpty();
        RuleFor(c => c.Username).Username();
    }
}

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
