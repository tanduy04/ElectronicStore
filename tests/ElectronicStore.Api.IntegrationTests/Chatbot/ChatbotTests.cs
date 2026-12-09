using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Application.Abstractions.Chat;

namespace ElectronicStore.Api.IntegrationTests.Chatbot;

/// <summary>Both chatbots, with Gemini and Qdrant replaced by fakes.</summary>
public class ChatbotTests(ApiFactory factory) : IntegrationTest(factory)
{
    private FakeChatModel Model => Factory.ChatModel;

    /// <summary>Two active TVs of one brand, plus an inactive one and one of another brand.</summary>
    private async Task<int> SeedTelevisionsAsync()
    {
        var samsung = await Data.BrandAsync("Samsung");
        var sony = await Data.BrandAsync("Sony");
        await Data.ProductAsync("Tivi Samsung 55", sellPrice: 10_000_000, brandId: samsung.BrandId);
        await Data.ProductAsync("Tivi Samsung 65", sellPrice: 20_000_000, brandId: samsung.BrandId);
        await Data.ProductAsync("Tivi Samsung cũ", sellPrice: 5_000_000, brandId: samsung.BrandId, isActive: false);
        await Data.ProductAsync("Tivi Sony 55", sellPrice: 1_000_000, brandId: sony.BrandId);
        return samsung.BrandId;
    }

    private static string ProductIntent(int brandId, string extra = "") =>
        $$"""{"isProductQuery":true,"keywords":["Tivi"],"brandIds":[{{brandId}}]{{extra}}}""";

    private static string[] NamesOf(JsonElement products) =>
        products.EnumerateArray().Select(p => p.GetProperty("name").GetString()!).ToArray();

    [Fact]
    public async Task Ask_finds_active_products_matching_what_the_model_understood()
    {
        var brandId = await SeedTelevisionsAsync();
        Model.Answer(ProductIntent(brandId), "Đây là các mẫu tivi Samsung.");

        var response = await Client.PostAsJsonAsync("api/Chatbot/send", new { message = "Có tivi Samsung không?" });
        var body = await ReadJsonAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(body.GetProperty("isProductQuery").GetBoolean());
        Assert.Equal("Đây là các mẫu tivi Samsung.", body.GetProperty("message").GetString());
        Assert.Equal(["Tivi Samsung 65", "Tivi Samsung 55"], NamesOf(body.GetProperty("products")));
        Assert.StartsWith("http://test/", body.GetProperty("products")[0].GetProperty("imageUrl").GetString());
        Assert.Contains(Model.Prompts, p => p.Contains($"ID: {brandId}, Tên: Samsung"));
    }

    [Fact]
    public async Task Ask_for_the_cheapest_returns_one_product()
    {
        var brandId = await SeedTelevisionsAsync();
        Model.Answer(ProductIntent(brandId, ""","cheapest":true"""));

        var body = await ReadJsonAsync(await Client.PostAsJsonAsync("api/Chatbot/send", new { message = "Tivi Samsung rẻ nhất?" }));

        Assert.Equal(["Tivi Samsung 55"], NamesOf(body.GetProperty("products")));
        Assert.Equal("Mình tìm thấy 1 sản phẩm phù hợp cho bạn.", body.GetProperty("message").GetString());
    }

    [Fact]
    public async Task Ask_a_general_question_answers_from_the_knowledge_base()
    {
        Factory.KnowledgeBase.Add(new KnowledgeEntry("Phí giao hàng?", "Miễn phí trong nội thành."));
        Model.Answer("""{"isProductQuery":false}""", "Cửa hàng giao miễn phí trong nội thành.");

        var body = await ReadJsonAsync(await Client.PostAsJsonAsync("api/Chatbot/send", new { message = "Giao hàng có mất phí không?" }));

        Assert.False(body.GetProperty("isProductQuery").GetBoolean());
        Assert.Equal("Cửa hàng giao miễn phí trong nội thành.", body.GetProperty("message").GetString());
        Assert.Equal("Miễn phí trong nội thành.", body.GetProperty("retrievedContexts")[0].GetProperty("answer").GetString());
        Assert.Contains(Model.Prompts, p => p.Contains("A: Miễn phí trong nội thành."));
    }

    [Fact]
    public async Task Ask_apologises_when_the_model_cannot_answer()
    {
        var body = await ReadJsonAsync(await Client.PostAsJsonAsync("api/Chatbot/send", new { message = "Xin chào" }));

        Assert.Equal("Xin lỗi, tôi không thể phân tích câu hỏi của bạn.", body.GetProperty("message").GetString());
    }

    [Theory]
    [InlineData("api/Chatbot/send")]
    [InlineData("api/ChatbotBase/send")]
    public async Task An_empty_message_is_rejected_before_reaching_the_model(string url)
    {
        await AssertValidationErrorAsync(await Client.PostAsJsonAsync(url, new { message = "" }), "Message");

        Assert.Empty(Model.Prompts);
    }

    [Fact]
    public async Task Conversation_remembers_earlier_messages_and_suggested_products()
    {
        var brandId = await SeedTelevisionsAsync();
        Model.Answer(ProductIntent(brandId, ""","mostExpensive":true"""), "Mẫu 65 inch là cao cấp nhất.");

        var first = await ReadJsonAsync(await Client.PostAsJsonAsync("api/ChatbotBase/send", new { message = "Tivi Samsung đắt nhất?" }));
        Model.Answer("""{"isProductQuery":false,"message":"Không có gì!"}""");
        var second = await ReadJsonAsync(await Client.PostAsJsonAsync("api/ChatbotBase/send", new { message = "Cảm ơn" }));
        var history = await ReadJsonAsync(await Client.GetAsync("api/ChatbotBase/historyy"));

        Assert.Equal(["Tivi Samsung 65"], NamesOf(first.GetProperty("products")));
        Assert.Equal("Không có gì!", second.GetProperty("message").GetString());
        Assert.False(second.TryGetProperty("products", out _));
        Assert.Contains(Model.Prompts, p => p.Contains("user: Tivi Samsung đắt nhất?") && p.Contains("Cảm ơn"));

        Assert.Equal(4, history.GetArrayLength());
        Assert.Equal(["user", "model", "user", "model"], history.EnumerateArray().Select(m => m.GetProperty("role").GetString()));
        Assert.Equal(["Tivi Samsung 65"], NamesOf(history[1].GetProperty("products")));
        Assert.False(history[0].TryGetProperty("products", out _));
    }

    [Fact]
    public async Task Conversation_returns_503_and_forgets_the_question_when_the_model_is_down()
    {
        var response = await Client.PostAsJsonAsync("api/ChatbotBase/send", new { message = "Xin chào" });

        await AssertProblemAsync(response, HttpStatusCode.ServiceUnavailable, "Chatbot.Unavailable");
        Assert.Equal(0, (await ReadJsonAsync(await Client.GetAsync("api/ChatbotBase/historyy"))).GetArrayLength());
    }
}
