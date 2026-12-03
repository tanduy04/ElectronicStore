using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.ProductReviews.Commands.CreateReview;

internal sealed class CreateReviewCommandHandler(IAppDbContext db) : IRequestHandler<CreateReviewCommand, Result>
{
    public async Task<Result> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        if (!await db.Products.AnyAsync(p => p.ProductId == request.ProductId, cancellationToken))
            return ProductReviewErrors.ProductNotFound;

        db.ProductReviews.Add(ProductReview.Submit(
            request.ProductId, request.FullName!, request.Phone!, request.Rating, request.Content!));
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
