using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Employees;

/// <summary>An admin edits the job, contact details and whether the employee may log in.</summary>
public sealed record UpdateEmployeeCommand(
    int EmployeeId,
    string? Email,
    string? PhoneNumber,
    string? Position,
    decimal Salary,
    DateOnly HireDate,
    bool IsActive,
    string? Address,
    string? FullName) : IRequest<Result>, IEmployeeJobInput;

internal sealed class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeCommandValidator() => Include(new EmployeeJobInputValidator());
}

internal sealed class UpdateEmployeeCommandHandler(IAppDbContext db) : IRequestHandler<UpdateEmployeeCommand, Result>
{
    public async Task<Result> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await db.Employees
            .Include(e => e.Account)
            .FirstOrDefaultAsync(e => e.EmployeeId == request.EmployeeId, cancellationToken);
        if (employee is null)
            return EmployeeErrors.NotFound;

        if (await db.IsEmailTakenAsync(request.Email!, employee.AccountId, cancellationToken))
            return AccountErrors.EmailTaken;

        if (await db.IsEmployeePhoneTakenAsync(request.PhoneNumber!, employee.EmployeeId, cancellationToken))
            return AccountErrors.PhoneTaken;

        employee.UpdateByAdmin(request.FullName, request.PhoneNumber!, request.ToJob());
        employee.Account.ChangeEmail(request.Email!);
        employee.Account.SetActive(request.IsActive);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
