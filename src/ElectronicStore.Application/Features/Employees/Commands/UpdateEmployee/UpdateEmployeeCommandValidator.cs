using FluentValidation;

namespace ElectronicStore.Application.Features.Employees.Commands.UpdateEmployee;

internal sealed class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeCommandValidator() => Include(new EmployeeJobInputValidator());
}
