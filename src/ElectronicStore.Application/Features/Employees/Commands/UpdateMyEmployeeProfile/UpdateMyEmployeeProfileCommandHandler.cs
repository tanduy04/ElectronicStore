using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Employees.Commands.UpdateMyEmployeeProfile;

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
