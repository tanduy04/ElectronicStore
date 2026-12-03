using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Employees;

/// <summary>The caller edits their own details; the avatar is replaced only when a new one is sent.</summary>
public sealed record UpdateMyEmployeeProfileCommand(
    string? Email,
    string? PhoneNumber,
    string? Address,
    string? FullName,
    DateOnly? BirthDate,
    ImageUpload? Avatar) : IRequest<Result>;

internal sealed class UpdateMyEmployeeProfileCommandValidator : AbstractValidator<UpdateMyEmployeeProfileCommand>
{
    public UpdateMyEmployeeProfileCommandValidator()
    {
        RuleFor(c => c.Email).AccountEmail();
        RuleFor(c => c.PhoneNumber).PhoneNumber();
        RuleFor(c => c.Address).Address();
        RuleFor(c => c.FullName).PersonName();
        RuleFor(c => c.Avatar).ValidImage();
    }
}

internal sealed class UpdateMyEmployeeProfileCommandHandler(IAppDbContext db, ICurrentUser user, IImageStorage images)
    : IRequestHandler<UpdateMyEmployeeProfileCommand, Result>
{
    public async Task<Result> Handle(UpdateMyEmployeeProfileCommand request, CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        var employee = await db.Employees
            .Include(e => e.Account)
            .FirstOrDefaultAsync(e => e.AccountId == accountId, cancellationToken);
        if (employee is null)
            return EmployeeErrors.NotFound;

        if (await db.IsEmailTakenAsync(request.Email!, accountId, cancellationToken))
            return AccountErrors.EmailTaken;

        if (await db.IsEmployeePhoneTakenAsync(request.PhoneNumber!, employee.EmployeeId, cancellationToken))
            return AccountErrors.PhoneTaken;

        employee.UpdateProfile(request.FullName, request.PhoneNumber!, request.Address, request.BirthDate);
        employee.Account.ChangeEmail(request.Email!);

        await db.SaveChangesWithAvatarAsync(images, employee.Account, request.Avatar, cancellationToken);

        return Result.Success();
    }
}
