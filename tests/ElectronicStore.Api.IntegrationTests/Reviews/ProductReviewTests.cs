using System.Net;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Reviews;

public class ProductReviewTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task New_review_waits_for_approval()
    {
        var product = await Data.ProductAsync();

        var response = await Client.PostAsync("api/ProductReview/create", Forms.Multipart(
            ("ProductId", product.ProductId.ToString()), ("FullName", "Lan"), ("Phone", "0911000111"),
            ("Rating", "4"), ("Content", "Tốt")));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Review created successfully.", await response.Content.ReadAsStringAsync());
        var review = await WithDbAsync(db => db.ProductReviews.SingleAsync());
        Assert.False(review.IsActive);
    }

    [Fact]
    public async Task Review_with_out_of_range_rating_or_bad_phone_is_rejected()
    {
        var product = await Data.ProductAsync();

        var response = await Client.PostAsync("api/ProductReview/create", Forms.Multipart(
            ("ProductId", product.ProductId.ToString()), ("FullName", "Lan"), ("Phone", "12"),
            ("Rating", "9"), ("Content", "Tốt")));

        await AssertValidationErrorAsync(response, "Rating", "Phone");
    }

    [Fact]
    public async Task Review_of_missing_product_returns_404()
    {
        var response = await Client.PostAsync("api/ProductReview/create", Forms.Multipart(
            ("ProductId", "999"), ("FullName", "Lan"), ("Phone", "0911000111"), ("Rating", "4"), ("Content", "Tốt")));

        await AssertProblemAsync(response, HttpStatusCode.NotFound, "ProductReview.ProductNotFound");
    }

    [Fact]
    public async Task Public_reviews_hide_the_middle_of_the_phone_number_but_staff_see_it()
    {
        var product = await Data.ProductAsync();
        await Data.ReviewAsync(product.ProductId, rating: 5, phone: "0911222333");
        var (staff, _) = await Data.EmployeeAsync();
        var staffClient = await LoginAsync(staff);

        var publicList = await ReadJsonAsync(await Client.GetAsync($"api/ProductReview/ByProduct/{product.ProductId}"));
        var publicDetail = await ReadJsonAsync(await Client.GetAsync($"api/Products/{product.ProductId}"));
        var staffList = await ReadJsonAsync(await staffClient.GetAsync($"api/ProductReview/ByProduct/{product.ProductId}"));

        Assert.Equal("091****333", publicList[0].GetProperty("phone").GetString());
        Assert.Equal("091****333", publicDetail.GetProperty("productReview")[0].GetProperty("phone").GetString());
        Assert.Equal("0911222333", staffList[0].GetProperty("phone").GetString());
    }

    [Fact]
    public async Task Product_without_approved_reviews_returns_404()
    {
        var product = await Data.ProductAsync();
        await Data.ReviewAsync(product.ProductId, rating: 3, isActive: false);

        var response = await Client.GetAsync($"api/ProductReview/ByProduct/{product.ProductId}");

        await AssertProblemAsync(response, HttpStatusCode.NotFound, "ProductReview.NoneFound");
    }

    [Fact]
    public async Task Staff_reply_approves_the_review_and_shows_with_its_date()
    {
        var product = await Data.ProductAsync();
        var review = await Data.ReviewAsync(product.ProductId, rating: 4, isActive: false);
        var (staff, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staff);

        var response = await client.PostAsync("api/ProductReview/replyReview", Forms.Multipart(
            ("ParentID", review.ReviewId.ToString()), ("Content", "Cảm ơn bạn")));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var list = await ReadJsonAsync(await Client.GetAsync($"api/ProductReview/ByProduct/{product.ProductId}"));
        var reply = list[0].GetProperty("replyReview");
        Assert.Equal(ProductReview.StaffName, reply.GetProperty("name").GetString());
        Assert.True(reply.GetProperty("createAt").GetDateTime().Year > 2000);
    }

    [Fact]
    public async Task Replying_to_a_reply_returns_400()
    {
        var product = await Data.ProductAsync();
        var review = await Data.ReviewAsync(product.ProductId, rating: 4);
        var reply = await Data.ReplyAsync(review.ReviewId);
        var (staff, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staff);

        var response = await client.PostAsync("api/ProductReview/replyReview", Forms.Multipart(
            ("ParentID", reply.ReviewId.ToString()), ("Content", "Again")));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "ProductReview.ReplyToReply");
    }

    [Fact]
    public async Task Staff_list_reviews_waiting_for_approval()
    {
        var product = await Data.ProductAsync();
        var waiting = await Data.ReviewAsync(product.ProductId, rating: 2, isActive: false);
        await Data.ReviewAsync(product.ProductId, rating: 5);
        var (staff, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staff);

        var list = await ReadJsonAsync(await client.GetAsync("api/ProductReview?isactive=false"));

        Assert.Equal(waiting.ReviewId, Assert.Single(list.EnumerateArray()).GetProperty("reviewId").GetInt32());
    }

    [Fact]
    public async Task Customer_edits_only_reviews_left_with_their_phone()
    {
        var product = await Data.ProductAsync();
        var (account, customer) = await Data.CustomerAsync(phone: "0911555666");
        var own = await Data.ReviewAsync(product.ProductId, rating: 4, phone: customer.Phone);
        var other = await Data.ReviewAsync(product.ProductId, rating: 4, phone: "0911777888");
        var client = await LoginAsync(account);

        var ownResponse = await client.PutAsync($"api/ProductReview/{own.ReviewId}", Forms.Multipart(("content", "Sửa")));
        var otherResponse = await client.PutAsync($"api/ProductReview/{other.ReviewId}", Forms.Multipart(("content", "Sửa")));

        Assert.Equal(HttpStatusCode.OK, ownResponse.StatusCode);
        Assert.Equal("Update Success!", await ownResponse.Content.ReadAsStringAsync());
        await AssertProblemAsync(otherResponse, HttpStatusCode.Forbidden, "ProductReview.Forbidden");
    }

    [Fact]
    public async Task Deleting_a_review_moves_it_to_the_recycle_bin()
    {
        var product = await Data.ProductAsync();
        var review = await Data.ReviewAsync(product.ProductId, rating: 4);
        var (staff, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staff);

        var response = await client.DeleteAsync($"api/ProductReview?reviewId={review.ReviewId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(await WithDbAsync(db => db.ProductReviews.AnyAsync()));
        Assert.True(await WithDbAsync(db => db.ProductReviews.IgnoreQueryFilters().AnyAsync(r => r.IsDeleted)));
    }
}
