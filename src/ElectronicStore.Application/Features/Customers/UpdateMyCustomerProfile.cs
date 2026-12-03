using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Customers;

/// <summary>The caller edits their own details; the avatar is replaced only when a new one is sent.</summary>
public sealed record UpdateMyCustomerProfileCommand(
    string? Email,
    string? PhoneNumber,
    string? Address,
    string? FullName,
    DateOnly? BirthDate,
    byte? Gender,
    ImageUpload? Avatar) : IRequest<Result>;

internal sealed class UpdateMyCustomerProfileCommandValidator : AbstractValidator<UpdateMyCustomerProfileCommand>
{
    public UpdateMyCustomerProfileCommandValidator()
    {
        RuleFor(c => c.Email).AccountEmail();
        RuleFor(c => c.PhoneNumber).PhoneNumber();
        RuleFor(c => c.Address).NotEmpty().Address();
        RuleFor(c => c.FullName).NotEmpty().PersonName();
        RuleFor(c => c.BirthDate).NotNull();
        RuleFor(c => c.Gender).NotNull();
        RuleFor(c => c.Avatar).ValidImage();
    }
}

internal sealed class UpdateMyCustomerProfileCommandHandler(IAppDbContext db, ICurrentUser user, IImageStorage images)
    : IRequestHandler<UpdateMyCustomerProfileCommand, Result>
{
    public async Task<Result> Handle(UpdateMyCustomerProfileCommand request, CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        var customer = await db.Customers
            .Include(c => c.Account)
            .FirstOrDefaultAsync(c => c.AccountId == accountId, cancellationToken);
        if (customer?.Account is not { } account)
            return CustomerErrors.NotFound;

        if (await db.IsEmailTakenAsync(request.Email!, accountId, cancellationToken))
            return AccountErrors.EmailTaken;

        if (await db.IsCustomerPhoneTakenAsync(request.PhoneNumber!, customer.CustomerId, cancellationToken))
            return AccountErrors.PhoneTaken;

        customer.UpdateProfile(
            request.FullName!, request.PhoneNumber!, request.Address!, request.BirthDate!.Value, request.Gender!.Value);
        account.ChangeEmail(request.Email!);

        await db.SaveChangesWithAvatarAsync(images, account, request.Avatar, cancellationToken);

        return Result.Success();
    }
}
