using System.Linq.Expressions;
using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Application.Features.ProductReviews;

/// <summary>A customer review with the latest staff reply to it.</summary>
public sealed record ProductReviewResponse(
    int ReviewId,
    string ProductName,
    string FullName,
    string? Phone,
    int Rating,
    int? ParentId,
    string? Content,
    ReviewReplyResponse? ReplyReview,
    DateTime CreatedAt,
    bool IsActive);

public sealed record ReviewReplyResponse(int ReviewID, int ParentID, string Name, string? Content, DateTime CreateAt);

internal static class ProductReviewMappings
{
    private const int VisibleDigits = 3;

    /// <summary>
    /// Builds the response inside the query. <paramref name="allReviews"/> is where replies are
    /// looked up, so the reply comes in the same query instead of one query per review.
    /// </summary>
    public static Expression<Func<ProductReview, ProductReviewResponse>> ToResponse(IQueryable<ProductReview> allReviews) =>
        r => new ProductReviewResponse(
            r.ReviewId,
            r.Product.ProductName,
            r.FullName,
            r.Phone,
            r.Rating,
            r.ParentId,
            r.Content,
            allReviews
                .Where(reply => reply.ParentId == r.ReviewId)
                .OrderByDescending(reply => reply.CreatedAt)
                .Select(reply => new ReviewReplyResponse(
                    reply.ReviewId, r.ReviewId, reply.FullName, reply.Content, reply.CreatedAt))
                .FirstOrDefault(),
            r.CreatedAt,
            r.IsActive);

    /// <summary>Staff see the reviewer's phone number; everyone else only its first and last digits.</summary>
    public static ProductReviewResponse ForViewer(this ProductReviewResponse review, bool isStaff) =>
        isStaff ? review : review with { Phone = MaskPhone(review.Phone) };

    private static string? MaskPhone(string? phone)
    {
        var digits = phone?.Trim();
        if (string.IsNullOrEmpty(digits) || digits.Length <= VisibleDigits * 2)
            return digits;

        return string.Concat(
            digits.AsSpan(0, VisibleDigits),
            new string('*', digits.Length - VisibleDigits * 2),
            digits.AsSpan(digits.Length - VisibleDigits));
    }
}
