using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.ProductReviews;

/// <summary>Staff edit any review; a customer only those left with the phone number on their profile.</summary>
public sealed record UpdateReviewCommand(int ReviewId, string? Content) : IRequest<Result>;

internal sealed class UpdateReviewCommandValidator : AbstractValidator<UpdateReviewCommand>
{
    public UpdateReviewCommandValidator() => RuleFor(c => c.Content).NotEmpty();
}

internal sealed class UpdateReviewCommandHandler(IAppDbContext db, ICurrentUser user)
    : IRequestHandler<UpdateReviewCommand, Result>
{
    public async Task<Result> Handle(UpdateReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await db.ProductReviews.FirstOrDefaultAsync(r => r.ReviewId == request.ReviewId, cancellationToken);
        if (review is null)
            return ProductReviewErrors.NotFound;

        if (!user.IsStaff() && !review.WasWrittenBy(await FindCallerPhoneAsync(cancellationToken)))
            return ProductReviewErrors.NotYours;

        review.EditContent(request.Content!);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private Task<string?> FindCallerPhoneAsync(CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        return db.Customers
            .Where(c => c.AccountId == accountId)
            .Select(c => c.Phone)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
