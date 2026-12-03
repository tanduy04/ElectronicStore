using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

/// <summary>
/// A customer review, hidden until staff approve or answer it. A staff reply is stored as a review
/// whose <see cref="ParentId"/> points at the review it answers.
/// </summary>
public class ProductReview : SoftDeletableEntity
{
    public const string StaffName = "Nhân viên Điện máy xanh";

    public const int MinRating = 1;

    public const int MaxRating = 5;

    private ProductReview()
    {
    }

    public int ReviewId { get; private set; }

    public int ProductId { get; private set; }

    public string FullName { get; private set; } = null!;

    public string? Phone { get; private set; }

    public int Rating { get; private set; }

    public int? ParentId { get; private set; }

    public string? Content { get; private set; }

    public bool IsActive { get; private set; }

    public virtual Product Product { get; private set; } = null!;

    public bool IsReply => ParentId is not null;

    /// <summary>A new customer review, waiting for approval.</summary>
    public static ProductReview Submit(int productId, string fullName, string phone, int rating, string content)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rating, MinRating);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rating, MaxRating);

        return new ProductReview
        {
            ProductId = productId,
            FullName = Guard.NotBlank(fullName, nameof(fullName)),
            Phone = Guard.NotBlank(phone, nameof(phone)),
            Rating = rating,
            Content = Guard.NotBlank(content, nameof(content)),
            IsActive = false
        };
    }

    /// <summary>Answers this review as staff; answering also approves it.</summary>
    public ProductReview Reply(string content)
    {
        if (IsReply)
            throw new InvalidOperationException("A reply cannot be answered.");

        Approve();

        // The reply copies the rating only because the column is required; ratings ignore replies.
        return new ProductReview
        {
            ProductId = ProductId,
            FullName = StaffName,
            ParentId = ReviewId,
            Rating = Rating,
            Content = Guard.NotBlank(content, nameof(content)),
            IsActive = true
        };
    }

    /// <summary>Shows the review on the product page without answering it.</summary>
    public void Approve() => IsActive = true;

    public void EditContent(string content) => Content = Guard.NotBlank(content, nameof(content));

    /// <summary>Reviews are not linked to accounts; the phone number left with it identifies the author.</summary>
    public bool WasWrittenBy(string? phone) =>
        !string.IsNullOrWhiteSpace(phone) && string.Equals(Phone?.Trim(), phone.Trim(), StringComparison.Ordinal);
}
