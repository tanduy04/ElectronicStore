using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Application.Abstractions.Chat;

namespace ElectronicStore.Api.IntegrationTests.Chatbot;

/// <summary>Admin maintenance of the chatbot's knowledge base (api/Admin).</summary>
public class KnowledgeBaseTests(ApiFactory factory) : IntegrationTest(factory)
{
    private async Task<HttpClient> AdminAsync() => await LoginAsync((await Data.AdminAsync()).Account);

    private static HttpRequestMessage Request(string method, string url) => new(new HttpMethod(method), url)
    {
        Content = method == "POST" ? JsonContent.Create(new { message = "Phí giao hàng?" }) : null
    };

    [Theory]
    [InlineData("POST", "api/Admin/index")]
    [InlineData("DELETE", "api/Admin/clear")]
    [InlineData("POST", "api/Admin/search")]
    public async Task Knowledge_base_endpoints_are_for_admins_only(string method, string url)
    {
        var (customer, _) = await Data.CustomerAsync();
        var (employee, _) = await Data.EmployeeAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, (await Client.SendAsync(Request(method, url))).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await (await LoginAsync(customer)).SendAsync(Request(method, url))).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await (await LoginAsync(employee)).SendAsync(Request(method, url))).StatusCode);
    }

    [Fact]
    public async Task Index_loads_the_qa_file_into_the_knowledge_base()
    {
        await File.WriteAllLinesAsync(Path.Combine(Factory.WebRoot, "qa.txt"),
        [
            "Q: Phí giao hàng?",
            "A: Miễn phí trong nội thành.",
            "",
            "Q: Bảo hành bao lâu?",
            "A: 12 tháng.",
            "A: Câu trả lời thừa bị bỏ qua."
        ]);
        var admin = await AdminAsync();

        var body = await ReadJsonAsync(await admin.PostAsync("api/Admin/index", null));

        Assert.True(body.GetProperty("success").GetBoolean());
        Assert.Equal(2, body.GetProperty("totalDocuments").GetInt32());
        Assert.Equal(2, body.GetProperty("indexedDocuments").GetInt32());
        Assert.Contains(new KnowledgeEntry("Bảo hành bao lâu?", "12 tháng."), Factory.KnowledgeBase.Entries);
    }

    [Fact]
    public async Task Index_without_a_qa_file_returns_404()
    {
        var admin = await AdminAsync();

        await AssertProblemAsync(await admin.PostAsync("api/Admin/index", null),
            HttpStatusCode.NotFound, "Chatbot.KnowledgeSourceNotFound");
    }

    [Fact]
    public async Task Search_and_clear_work_on_the_knowledge_base()
    {
        Factory.KnowledgeBase.Add(new KnowledgeEntry("Phí giao hàng?", "Miễn phí trong nội thành."));
        var admin = await AdminAsync();

        var found = await ReadJsonAsync(await admin.SendAsync(Request("POST", "api/Admin/search")));
        var cleared = await admin.DeleteAsync("api/Admin/clear");

        Assert.Equal("Phí giao hàng?", found.GetProperty("query").GetString());
        Assert.Equal(1, found.GetProperty("foundContexts").GetInt32());
        Assert.Equal("Miễn phí trong nội thành.", found.GetProperty("contexts")[0].GetProperty("answer").GetString());
        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.Empty(Factory.KnowledgeBase.Entries);
    }
}
