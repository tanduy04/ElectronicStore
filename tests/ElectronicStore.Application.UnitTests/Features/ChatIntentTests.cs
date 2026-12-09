using ElectronicStore.Application.Features.Chatbot;

namespace ElectronicStore.Application.UnitTests.Features;

public class ChatIntentTests
{
    [Fact]
    public void Parse_reads_the_json_object_inside_the_reply()
    {
        var intent = ChatIntent.Parse("""
            Đây là kết quả:
            ```json
            {"isProductQuery":true,"keywords":["tivi"],"maxPrice":"15000000","Cheapest":false,"brandIds":[2],"limit":4}
            ```
            """);

        Assert.NotNull(intent);
        Assert.True(intent.IsProductQuery);
        Assert.Equal(["tivi"], intent.Keywords);
        Assert.Equal(15_000_000m, intent.MaxPrice);
        Assert.Equal([2], intent.BrandIds);
        Assert.Equal(4, intent.ProductLimit);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Xin lỗi, tôi không hiểu.")]
    [InlineData("{ not json }")]
    [InlineData("""{"isProductQuery":"maybe"}""")]
    public void Parse_returns_null_when_there_is_no_valid_intent(string? reply) =>
        Assert.Null(ChatIntent.Parse(reply));

    [Theory]
    [InlineData(null, false, 3)]
    [InlineData(50, false, 10)]
    [InlineData(0, false, 1)]
    [InlineData(5, true, 1)]
    public void Product_limit_defaults_to_three_and_stays_within_one_to_ten(int? limit, bool cheapest, int expected)
    {
        var intent = new ChatIntent(true, null, null, null, cheapest, false, null, null, limit, null);

        Assert.Equal(expected, intent.ProductLimit);
    }
}
