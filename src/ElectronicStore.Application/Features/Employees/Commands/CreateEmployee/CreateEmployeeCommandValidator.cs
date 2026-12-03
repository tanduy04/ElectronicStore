using ElectronicStore.Application.Features.Accounts;
using FluentValidation;

namespace ElectronicStore.Application.Features.Employees.Commands.CreateEmployee;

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
