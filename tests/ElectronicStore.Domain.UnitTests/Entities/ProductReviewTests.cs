using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Domain.UnitTests.Entities;

public class ProductReviewTests
{
    [Fact]
    public void Submitted_review_is_hidden_until_approved()
    {
        var review = ProductReview.Submit(1, " Lan ", "0911000111", 4, " Tốt ");

        Assert.False(review.IsActive);
        Assert.Equal(("Lan", "Tốt"), (review.FullName, review.Content));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Rating_must_be_between_one_and_five(int rating) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ProductReview.Submit(1, "Lan", "0911000111", rating, "Tốt"));

    [Fact]
    public void Replying_approves_the_review_and_cannot_be_answered_again()
    {
        var review = ProductReview.Submit(1, "Lan", "0911000111", 4, "Tốt");

        var reply = review.Reply("Cảm ơn");

        Assert.True(review.IsActive);
        Assert.True(reply.IsReply);
        Assert.Equal(ProductReview.StaffName, reply.FullName);
        Assert.Null(reply.Phone);
        Assert.Throws<InvalidOperationException>(() => reply.Reply("Again"));
    }

    [Fact]
    public void Author_is_recognised_by_phone_number()
    {
        var review = ProductReview.Submit(1, "Lan", "0911000111", 4, "Tốt");

        Assert.True(review.WasWrittenBy("0911000111"));
        Assert.False(review.WasWrittenBy("0911000222"));
        Assert.False(review.WasWrittenBy(null));
    }
}
