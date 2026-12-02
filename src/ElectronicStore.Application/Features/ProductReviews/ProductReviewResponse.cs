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
